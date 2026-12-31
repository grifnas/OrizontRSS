using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CititorRSS.Jaws.Services.Statistics;

/// <summary>Cele șase acțiuni numărate de statisticile Pontes.</summary>
public enum PontesAction
{
    FirstRun,
    FeedRefresh,
    ArticleOpen,
    FullText,
    AiConfigured,
    AiAction
}

/// <summary>
/// Trimite contoare anonime către pontes.ro. Fiecare cerere conține doar numele acțiunii și un UUID.
/// Evenimentele se salvează local înainte de trimitere, se reîncearcă în fundal și se pierd după 30 de zile.
/// Aplicația funcționează normal fără rețea sau dacă serverul nu răspunde.
/// </summary>
internal static class PontesStatistics
{
    private const string TestEndpoint = "https://pontes.ro/wp-json/pontes/v1/orizont-rss/test";
    private const string ProductionEndpoint = "https://pontes.ro/wp-json/pontes/v1/orizont-rss/events";

    // Compilările de dezvoltare (Debug) folosesc doar adresa de test, care nu modifică contoarele publice.
    // Versiunea distribuită (Release) trimite evenimente reale.
#if DEBUG
    private const string Endpoint = TestEndpoint;
#else
    private const string Endpoint = ProductionEndpoint;
#endif

    private const int MaxQueuedEvents = 500;
    private const int MaxAttempts = 3;
    private static readonly TimeSpan MaxEventAge = TimeSpan.FromDays(30);
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(8) };
    private static readonly SemaphoreSlim FlushGate = new(1, 1);
    private static readonly object StateLock = new();
    private static readonly string StatePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CititorRSS-JAWS",
        "pontes-statistics.json");

    private static State? _state;

    /// <summary>Înregistrează o acțiune și pornește trimiterea în fundal. Nu blochează și nu aruncă excepții.</summary>
    internal static void Record(PontesAction action) => Enqueue(action, once: false);

    /// <summary>Înregistrează o acțiune o singură dată pe profil (prima pornire, prima cheie AI).</summary>
    internal static void RecordOnce(PontesAction action) => Enqueue(action, once: true);

    private static void Enqueue(PontesAction action, bool once)
    {
        try
        {
            var name = WireName(action);
            lock (StateLock)
            {
                var state = GetState();
                if (once && (state.Completed.Contains(name) || state.Queue.Exists(item => item.Action == name && item.Once)))
                {
                    // Acțiunea a fost deja numărată sau este în coadă cu același identificator.
                }
                else
                {
                    var eventId = Guid.NewGuid().ToString("D");
#if DEBUG
                    // Doar în compilarea de dezvoltare: ce eveniment s-a produs și unde se trimite (adresa de test).
                    CititorRSS.Jaws.Services.RuntimeLog.Write($"Pontes (test): {name}, {eventId}.");
#endif
                    state.Queue.Add(new QueuedEvent
                    {
                        Action = name,
                        EventId = eventId,
                        Once = once,
                        CreatedUtc = DateTime.UtcNow
                    });
                    if (state.Queue.Count > MaxQueuedEvents)
                        state.Queue.RemoveRange(0, state.Queue.Count - MaxQueuedEvents);
                    Save(state);
                }
            }
        }
        catch
        {
            return;
        }
        _ = FlushAsync();
    }

    /// <summary>Numără un răspuns AI reușit. Erorile, anulările și răspunsurile lipsă nu sunt numărate.</summary>
    internal static async Task<string> CountAiResponseAsync(Func<Task<string>> request)
    {
        var response = await request().ConfigureAwait(false);
        Record(PontesAction.AiAction);
        return response;
    }

    /// <summary>Trimite evenimentele din coadă, în ordine. Oprește la prima eroare temporară și reia la următorul apel.</summary>
    internal static async Task FlushAsync()
    {
        try
        {
            await FlushGate.WaitAsync().ConfigureAwait(false);
            try
            {
                while (true)
                {
                    QueuedEvent? next;
                    lock (StateLock)
                    {
                        var state = GetState();
                        var cutoff = DateTime.UtcNow - MaxEventAge;
                        if (state.Queue.RemoveAll(item => item.CreatedUtc < cutoff) > 0) Save(state);
                        next = state.Queue.Count > 0 ? state.Queue[0] : null;
                    }
                    if (next is null) return;

                    var outcome = await SendWithRetriesAsync(next).ConfigureAwait(false);
                    if (outcome == SendOutcome.Retry) return;

                    lock (StateLock)
                    {
                        var state = GetState();
                        state.Queue.RemoveAll(item => item.EventId == next.EventId);
                        if (next.Once && !state.Completed.Contains(next.Action)) state.Completed.Add(next.Action);
                        Save(state);
                    }
                }
            }
            finally
            {
                FlushGate.Release();
            }
        }
        catch
        {
            // Statisticile nu trebuie să afecteze aplicația.
        }
    }

    private enum SendOutcome { Accepted, Rejected, Retry }

    private static async Task<SendOutcome> SendWithRetriesAsync(QueuedEvent item)
    {
        var body = new WireEvent { Event = item.Action, EventId = item.EventId };
        for (int attempt = 0; attempt < MaxAttempts; attempt++)
        {
            try
            {
                using var response = await Client.PostAsJsonAsync(Endpoint, body).ConfigureAwait(false);
                if (response.IsSuccessStatusCode) return SendOutcome.Accepted;
                if (response.StatusCode == HttpStatusCode.BadRequest) return SendOutcome.Rejected;
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }

            if (attempt < MaxAttempts - 1)
                await Task.Delay(TimeSpan.FromSeconds(2 << attempt)).ConfigureAwait(false);
        }
        return SendOutcome.Retry;
    }

    private static string WireName(PontesAction action) => action switch
    {
        PontesAction.FirstRun => "first_run",
        PontesAction.FeedRefresh => "feed_refresh",
        PontesAction.ArticleOpen => "article_open",
        PontesAction.FullText => "full_text",
        PontesAction.AiConfigured => "ai_configured",
        PontesAction.AiAction => "ai_action",
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };

    private static State GetState()
    {
        if (_state is not null) return _state;
        try
        {
            if (File.Exists(StatePath))
            {
                var loaded = JsonSerializer.Deserialize<State>(File.ReadAllText(StatePath));
                if (loaded is not null)
                {
                    loaded.Queue ??= [];
                    loaded.Completed ??= [];
                    _state = loaded;
                    return _state;
                }
            }
        }
        catch
        {
            // Fișier corupt: pornim cu o coadă goală. Un eveniment pierdut nu afectează aplicația.
        }
        _state = new State();
        return _state;
    }

    private static void Save(State state)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StatePath)!);
            var temp = StatePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(state));
            File.Move(temp, StatePath, overwrite: true);
        }
        catch
        {
            // Nu afișăm erori pentru statistici.
        }
    }

    private sealed class WireEvent
    {
        [JsonPropertyName("event")] public string Event { get; set; } = "";
        [JsonPropertyName("event_id")] public string EventId { get; set; } = "";
    }

    private sealed class QueuedEvent
    {
        [JsonPropertyName("action")] public string Action { get; set; } = "";
        [JsonPropertyName("eventId")] public string EventId { get; set; } = "";
        [JsonPropertyName("once")] public bool Once { get; set; }
        [JsonPropertyName("createdUtc")] public DateTime CreatedUtc { get; set; }
    }

    private sealed class State
    {
        [JsonPropertyName("queue")] public List<QueuedEvent> Queue { get; set; } = [];
        [JsonPropertyName("completed")] public List<string> Completed { get; set; } = [];
    }
}
