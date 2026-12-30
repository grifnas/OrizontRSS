using CititorRSS.Jaws.Services.Statistics;
using System.IO;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CititorRSS.Jaws.Localization;
using CititorRSS.Jaws.Services.Content;
using CititorRSS.Jaws.Services.Rss;
using Microsoft.Win32;

namespace CititorRSS.Jaws;

public partial class YouTubeTranscriptWindow : Window
{
    private readonly YouTubeVideoSearchService.YouTubeVideoCandidate _video;
    private CancellationTokenSource? _loadCancellation;
    private CancellationTokenSource? _translationCancellation;
    private bool _transcriptLoadedFromSelectedTrack;
    // Listele conțin doar textul afișat, ca lista „Tip căutare” din căutarea YouTube, pe care JAWS o citește la săgeți.
    // Obiectele din spatele fiecărui rând sunt păstrate aici, în aceeași ordine.
    private List<YouTubeTranscriptService.TranscriptTrack> _tracks = [];
    private readonly List<string> _translationTargetCodes = [];

    public YouTubeTranscriptWindow(YouTubeVideoSearchService.YouTubeVideoCandidate video)
    {
        _video = video;
        InitializeComponent();
        PopulateTranslationTargets();
        ComboBoxSelectionAnnouncer.Attach(TranscriptLanguage);
        ComboBoxSelectionAnnouncer.Attach(TranslationTarget);
        WindowStatusAnnouncer.Attach(this, () =>
            UiText.Translate("Transcript YouTube") + " " +
            UiText.Translate("Folosește Tab pentru a parcurge comenzile."));
        Loaded += OnLoaded;
        Closed += (_, _) =>
        {
            _loadCancellation?.Cancel();
            _translationCancellation?.Cancel();
        };
    }

    // ───────────────────────────────────────────────
    // Inițializare
    // ───────────────────────────────────────────────

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        VideoTitleLabel.Text = _video.Title;
        // Limba țintă pornește de la preferința DeepL din Setări; utilizatorul o poate schimba pentru acest transcript.
        try { SelectTranslationTarget((await new FeedStore().LoadSettingsAsync()).DeepLTargetLanguage); }
        catch (Exception) { SelectTranslationTarget("ui"); }
        StatusText.Text = T("Se încarcă limbile disponibile...");

        if (_loadCancellation is not null) return;
        var cancellation = new CancellationTokenSource();
        _loadCancellation = cancellation;

        try
        {
            var tracks = await YouTubeTranscriptService.GetAvailableTracksAsync(_video.VideoId, cancellation.Token);
            _tracks = tracks;
            TranscriptLanguage.Items.Clear();
            foreach (var track in tracks)
                TranscriptLanguage.Items.Add(track.DisplayName);
            TranscriptLanguage.SelectedIndex = 0;
            TranscriptLanguage.IsEnabled = true;
            IncludeTimestamps.IsEnabled = true;
            LoadTranscriptButton.IsEnabled = true;
            StatusText.Text = F("{0} limbi de subtitrare disponibile. Selectează limba și apasă Importă transcript.", tracks.Count);
            TranscriptLanguage.Focus();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception)
        {
            StatusText.Text = T("Preluarea automată a transcriptului nu a reușit. Deschide videoclipul în browser, copiază transcriptul din YouTube și importă-l din clipboard.");
            LoadTranscriptButton.IsEnabled = false;
            TranscriptLanguage.IsEnabled = false;
            IncludeTimestamps.IsEnabled = false;
            OpenVideoButton.Focus();
        }
        finally
        {
            _loadCancellation = null;
            cancellation.Dispose();
        }
    }

    // ───────────────────────────────────────────────
    // Handlers controale
    // ───────────────────────────────────────────────

    private void TranscriptLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Dacă s-a schimbat limba și există deja un transcript, îl ștergem pentru a evita confuziile.
        if (_transcriptLoadedFromSelectedTrack && TranscriptText.Text.Length > 0)
        {
            TranscriptText.Clear();
            CopyButton.IsEnabled = false;
            SaveButton.IsEnabled = false;
            _transcriptLoadedFromSelectedTrack = false;
            StatusText.Text = T("Limbă schimbată. Apasă Importă transcript pentru a importa din nou.");
        }
    }

    private async void LoadTranscript_Click(object sender, RoutedEventArgs e)
    {
        var trackIndex = TranscriptLanguage.SelectedIndex;
        if (trackIndex < 0 || trackIndex >= _tracks.Count)
        {
            StatusText.Text = T("Selectează o limbă din lista de subtitrări.");
            TranscriptLanguage.Focus();
            return;
        }

        if (_loadCancellation is not null) return;
        var cancellation = new CancellationTokenSource();
        _loadCancellation = cancellation;
        SetControlsBusy(true);
        StatusText.Text = T("Se importă transcriptul...");

        try
        {
            var includeTimestamps = IncludeTimestamps.IsChecked == true;
            var text = await YouTubeTranscriptService.GetTranscriptAsync(_tracks[trackIndex].BaseUrl, includeTimestamps, cancellation.Token);
            TranscriptText.Text = text;
            _transcriptLoadedFromSelectedTrack = true;
            CopyButton.IsEnabled = text.Length > 0;
            SaveButton.IsEnabled = text.Length > 0;
            TranslateButton.IsEnabled = text.Length > 0;
            var lineCount = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
            StatusText.Text = F("Transcript importat: {0} rânduri de text. Folosește Ctrl+A și Ctrl+C pentru a copia.", lineCount);
            TranscriptText.Focus();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception)
        {
            StatusText.Text = T("Preluarea automată a transcriptului nu a reușit. Deschide videoclipul în browser, copiază transcriptul din YouTube și importă-l din clipboard.");
            PasteTranscriptButton.Focus();
        }
        finally
        {
            _loadCancellation = null;
            cancellation.Dispose();
            SetControlsBusy(false);
        }
    }

    private void OpenVideo_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(_video.Url) { UseShellExecute = true });
            StatusText.Text = T("Videoclipul se deschide în browserul implicit.");
        }
        catch (Exception exception)
        {
            StatusText.Text = F("Nu s-a putut deschide videoclipul în browser: {0}", exception.Message);
        }
    }

    private void PasteTranscript_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var text = Clipboard.GetText(TextDataFormat.UnicodeText);
            if (string.IsNullOrWhiteSpace(text))
            {
                StatusText.Text = T("Clipboardul nu conține text. Copiază transcriptul din YouTube și încearcă din nou.");
                PasteTranscriptButton.Focus();
                return;
            }

            TranscriptText.Text = text;
            _transcriptLoadedFromSelectedTrack = false;
            TranscriptLanguage.SelectedIndex = -1;
            TranscriptLanguage.IsEnabled = false;
            LoadTranscriptButton.IsEnabled = false;
            IncludeTimestamps.IsEnabled = false;
            CopyButton.IsEnabled = true;
            SaveButton.IsEnabled = true;
            TranslateButton.IsEnabled = true;
            var lineCount = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Length;
            StatusText.Text = F("Transcript importat din clipboard: {0} rânduri.", lineCount);
            TranscriptText.Focus();
        }
        catch (Exception exception)
        {
            StatusText.Text = F("Nu s-a putut citi clipboardul: {0}", exception.Message);
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        var text = TranscriptText.Text;
        if (string.IsNullOrEmpty(text))
        {
            StatusText.Text = T("Nu există transcript de copiat.");
            return;
        }
        try
        {
            Clipboard.SetText(text);
            StatusText.Text = T("Transcriptul a fost copiat în clipboard.");
        }
        catch (Exception exception)
        {
            StatusText.Text = F("Copierea în clipboard nu a reușit: {0}", exception.Message);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var text = TranscriptText.Text;
        if (string.IsNullOrEmpty(text))
        {
            StatusText.Text = T("Nu există transcript de salvat.");
            return;
        }

        // Transcriptul se salvează în folderul Transcripturi, la fel ca articolele în folderul Articole.
        try
        {
            var folder = AppSettings.DefaultTranscriptFolder;
            Directory.CreateDirectory(folder);
            var path = ArticleExportService.GetUniquePath(folder, _video.Title, "txt");
            File.WriteAllText(path, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            StatusText.Text = F("Transcriptul a fost salvat în {0}.", path);
        }
        catch (Exception exception)
        {
            StatusText.Text = F("Salvarea transcriptului nu a reușit: {0}", exception.Message);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        Close();
        e.Handled = true;
    }

    // ───────────────────────────────────────────────
    // Utilitare
    // ───────────────────────────────────────────────

    private void SetControlsBusy(bool busy)
    {
        LoadTranscriptButton.IsEnabled = !busy && TranscriptLanguage.Items.Count > 0;
        TranscriptLanguage.IsEnabled = !busy && TranscriptLanguage.Items.Count > 0;
        IncludeTimestamps.IsEnabled = !busy && TranscriptLanguage.Items.Count > 0;
        OpenVideoButton.IsEnabled = !busy;
        PasteTranscriptButton.IsEnabled = !busy;
        CopyButton.IsEnabled = !busy && TranscriptText.Text.Length > 0;
        SaveButton.IsEnabled = !busy && TranscriptText.Text.Length > 0;
        TranslateButton.IsEnabled = !busy && TranscriptText.Text.Length > 0 && _translationCancellation is null;
    }

    // ───────────────────────────────────────────────
    // Traducere
    // ───────────────────────────────────────────────

    // Aceeași listă ca la limba țintă DeepL din Setări: limba interfeței, apoi limbile acceptate de DeepL.
    // Furnizorul AI primește numele limbii alese, deci folosește aceeași listă.
    private void PopulateTranslationTargets()
    {
        TranslationTarget.Items.Clear();
        _translationTargetCodes.Clear();
        TranslationTarget.Items.Add(T("Limba interfeței aplicației"));
        _translationTargetCodes.Add("ui");
        foreach (var language in DeepLConnection.SupportedTargetLanguages)
        {
            TranslationTarget.Items.Add(DeepLConnection.TargetDisplayName(language));
            _translationTargetCodes.Add(language.Code);
        }
        TranslationTarget.SelectedIndex = 0;
    }


    private void SelectTranslationTarget(string? preference)
    {
        var code = DeepLConnection.NormalizeTargetPreference(preference);
        var index = _translationTargetCodes.FindIndex(item => string.Equals(item, code, StringComparison.OrdinalIgnoreCase));
        TranslationTarget.SelectedIndex = index >= 0 ? index : 0;
    }

    private void Translate_Click(object sender, RoutedEventArgs e)
    {
        TranslateMenu.PlacementTarget = TranslateButton;
        TranslateMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
        TranslateMenu.IsOpen = true;
    }

    private async void TranslateDeepL_Click(object sender, RoutedEventArgs e) => await TranslateTranscriptAsync(useDeepL: true);

    private async void TranslateAi_Click(object sender, RoutedEventArgs e) => await TranslateTranscriptAsync(useDeepL: false);

    private async Task TranslateTranscriptAsync(bool useDeepL)
    {
        if (_translationCancellation is not null) return;
        var source = TranscriptText.Text;
        if (string.IsNullOrWhiteSpace(source))
        {
            StatusText.Text = T("Nu există transcript de tradus.");
            return;
        }

        var settings = await new FeedStore().LoadSettingsAsync();
        var targetIndex = TranslationTarget.SelectedIndex;
        var targetCode = DeepLConnection.NormalizeTargetPreference(
            targetIndex >= 0 && targetIndex < _translationTargetCodes.Count ? _translationTargetCodes[targetIndex] : "ui");
        var targetName = targetCode == "ui"
            ? System.Globalization.CultureInfo.CurrentUICulture.NativeName
            : TranslationTarget.SelectedItem as string ?? targetCode;
        string providerName;
        Func<CancellationToken, Task<string>> translate;

        if (useDeepL)
        {
            providerName = "DeepL";
            if (!settings.DeepLEnabled)
            {
                StatusText.Text = T("DeepL nu este activat. Deschide Setări, Setări Inteligență artificială, testează cheia DeepL și apasă Salvează.");
                return;
            }
            string deepLKey;
            try { deepLKey = SecretProtector.Unprotect(settings.EncryptedDeepLKey); }
            catch
            {
                StatusText.Text = T("Cheia DeepL salvată nu poate fi citită pentru acest cont Windows. Introdu cheia din nou în Setări Inteligență artificială.");
                return;
            }
            if (string.IsNullOrWhiteSpace(deepLKey))
            {
                StatusText.Text = T("Nu există o cheie DeepL salvată. Deschide Setări Inteligență artificială.");
                return;
            }
            var targetLanguage = DeepLConnection.ResolveTargetLanguage(targetCode);
            translate = cancellation => new DeepLConnection().TranslateAsync(deepLKey, source, targetLanguage, cancellation);
        }
        else
        {
            var provider = AiProviderIds.Normalize(settings.AiDefaultProvider);
            providerName = AiProviderIds.DisplayName(provider);
            var enabled = provider switch
            {
                AiProviderIds.OpenAI => settings.OpenAiEnabled,
                AiProviderIds.Mistral => settings.MistralEnabled,
                AiProviderIds.DeepSeek => settings.DeepSeekEnabled,
                _ => settings.GeminiEnabled
            };
            if (!enabled)
            {
                StatusText.Text = F("Furnizorul AI implicit nu este activat. Deschide Setări Inteligență artificială și verifică cheia API pentru {0}.", providerName);
                return;
            }
            var encryptedKey = provider switch
            {
                AiProviderIds.OpenAI => settings.EncryptedOpenAiKey,
                AiProviderIds.Mistral => settings.EncryptedMistralKey,
                AiProviderIds.DeepSeek => settings.EncryptedDeepSeekKey,
                _ => settings.EncryptedGeminiKey
            };
            var model = provider switch
            {
                AiProviderIds.Mistral => settings.MistralModel,
                AiProviderIds.DeepSeek => settings.DeepSeekModel,
                _ => settings.OpenAiModel
            };
            string aiKey;
            try { aiKey = SecretProtector.Unprotect(encryptedKey); }
            catch
            {
                StatusText.Text = F("Cheia API pentru {0} nu poate fi citită pentru acest cont Windows. Introdu cheia din nou în Setări Inteligență artificială.", providerName);
                return;
            }
            if (string.IsNullOrWhiteSpace(aiKey))
            {
                StatusText.Text = F("Nu există o cheie API pentru {0}. Deschide Setări Inteligență artificială.", providerName);
                return;
            }
            var prompt = $"{F("Tradu transcriptul de mai jos în limba: {0}. Păstrează rândurile și marcajele de timp, fără comentarii.", targetName)}\n\n{source}";
            var instructions = settings.AiInstructions;
            translate = cancellation => PontesStatistics.CountAiResponseAsync(() => new AiProviderService().GenerateAsync(provider, aiKey, model, instructions, prompt, cancellation));
        }

        var cancellation = new CancellationTokenSource();
        _translationCancellation = cancellation;
        TranslateButton.IsEnabled = false;
        StatusText.Text = F("Se traduce transcriptul cu {0}. Așteaptă.", providerName);

        try
        {
            var translated = await translate(cancellation.Token);
            TranscriptText.Text = translated;
            _transcriptLoadedFromSelectedTrack = false;
            CopyButton.IsEnabled = translated.Length > 0;
            SaveButton.IsEnabled = translated.Length > 0;
            StatusText.Text = F("Transcriptul a fost tradus cu {0}.", providerName);
            TranscriptText.Focus();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception exception)
        {
            StatusText.Text = F("Traducerea transcriptului nu a reușit: {0}", exception.Message);
        }
        finally
        {
            _translationCancellation = null;
            cancellation.Dispose();
            TranslateButton.IsEnabled = TranscriptText.Text.Length > 0;
        }
    }

    private static string T(string source) => UiText.Translate(source);
    private static string F(string source, params object?[] arguments) => UiText.Format(source, arguments);
}
