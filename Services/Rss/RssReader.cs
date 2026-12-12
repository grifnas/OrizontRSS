using System.Net;
using System.Net.Http;
using System.Xml.Linq;
using CititorRSS.Jaws.Localization;

namespace CititorRSS.Jaws;

public sealed class RssReader
{
    // Etichetele de pagină se elimină numai când stau singure pe linie; în frazele articolului sunt cuvinte obișnuite.
    private static readonly System.Text.RegularExpressions.Regex AdLabelLines = new(
        @"(?im)^[ \t]*(?:publicitate|publicidade|advertisement|advertising|werbung|publicidad|publicité|hirdetés|pubblicità)[ \t]*[:.]?[ \t\r]*$",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    // Marcajele de reclamă scrise integral cu majuscule apar și în interiorul rândului.
    private static readonly System.Text.RegularExpressions.Regex UppercaseAdLabels = new(
        @"\b(?:PUBLICITATE|PUBLICIDADE|ADVERTISEMENT|WERBUNG|PUBLICIDAD|PUBLICITÉ|HIRDETÉS|PUBBLICITÀ)\b",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex CommentLabels = new(
        @"(?im)^[ \t]*(?:Postați comentariul(?: dvs\.)?|Post a comment|Post your commen\w*|Leave a comment|Kommentar schreiben|Kommentieren|Kommentar|Kommentare|Publicar un comentario|Dejar un comentario|Comentario|Comentarios|Publier un commentaire|Laisser un commentaire|Commentaire|Commentaires|Publicar um comentário|Deixe um comentário|Comentário|Comentários|Hozzászólás írása|Megjegyzés|Megjegyzések|Pubblica un commento|Lascia un commento|Commento|Commenti)[ \t]*[:.]?[ \t\r]*$",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex CommentCounts = new(
        @"(?i)\b(?:Comentarii|Comments|Kommentare|Comentarios|Commentaires|Comentários|Megjegyzések|Commenti)\s*\(\s*\d+\s*\)",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex AffiliateBlocks = new(
        @"(?is)\b(?:Acestea sunt cele mai bune oferte de la partenerii noștri afiliați|These are the best offers from our affiliate partners|Dies sind die besten Angebote unserer Affiliate-Partner|Estas son las mejores ofertas de nuestros socios afiliados|Voici les meilleures offres de nos partenaires affiliés|Estas são as melhores ofertas dos nossos parceiros afiliados|Ezek a legjobb ajánlatok affiliate partnereinktől|Queste sono le migliori offerte dei nostri partner affiliati)\b.*$",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex PreferredSourceBlocks = new(
        @"(?is)\b(?:(?:Adaugă|Adăugați) ca sursă preferată pe Google|Add\s+as\s+(?:a\s+)?preferred\s+source\s+on\s+Google|Als bevorzugte Quelle bei Google hinzufügen|Añadir como fuente preferida en Google|Ajouter comme source préférée sur Google|Adicionar como fonte preferida no Google|Hozzáadás preferált forrásként a Google-ben|Aggiungi come fonte preferita su Google)\b.*$",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    // Tăierea până la final pornește numai de la un titlu de secțiune aflat singur pe linie.
    private static readonly System.Text.RegularExpressions.Regex RelatedArticleBlocks = new(
        @"(?im)^[ \t]*(?:Total[ \t]+)?(?:Articole înrudite|Related articles|Verwandte Artikel|Artículos relacionados|Articles connexes|Artigos relacionados|Kapcsolódó cikkek|Articoli correlati|Comentariile cititorilor|Reader comments|Leserkommentare|Comentarios de los lectores|Commentaires des lecteurs|Comentários dos leitores|Olvasói hozzászólások|Commenti dei lettori)[ \t]*(?::[ \t]*\d*)?[ \t\r]*$(?s:.*)",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex HomeNavigationBlocks = new(
        @"(?is)\b(?:Anunțuri de acasă|Home\s+News\s+Reviews|Advertisements?\s+from\s+home|Werbung von der Startseite|Anuncios de inicio|Publicités de la page d’accueil|Anúncios da página inicial|Kezdőlap hirdetések|Pubblicità dalla home)\b.*$",
        System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    /// <summary>Dimensiunea maximă acceptată pentru un flux sau o pagină descărcată (32 MiB).</summary>
    internal const long MaximumDownloadBytes = 32L * 1024 * 1024;

    private readonly HttpClient _client;
    public RssReader()
        : this(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All, AllowAutoRedirect = true, CheckCertificateRevocationList = true })
    {
    }

    /// <summary>Allows tests to supply a simulated server.</summary>
    public RssReader(HttpMessageHandler handler)
    {
        // Un flux sau o pagină neobișnuit de mare nu trebuie să umple memoria aplicației: peste această limită descărcarea se oprește cu eroare.
        _client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30), MaxResponseContentBufferSize = MaximumDownloadBytes };
        _client.DefaultRequestHeaders.UserAgent.ParseAdd("CititorRSS-JAWS/1.0");
        _client.DefaultRequestHeaders.Accept.ParseAdd("application/rss+xml, application/atom+xml, application/xml, text/xml, */*");
    }

    public async Task<List<Article>> LoadAsync(string url, CancellationToken cancellationToken = default) =>
        (await LoadIfChangedAsync(url, null, null, cancellationToken).ConfigureAwait(false)).Articles;

    /// <summary>
    /// Articolele paginii N a unui feed paginat (WordPress: adresa cu <c>paged=N</c>). Pagina 1 este feedul obișnuit.
    /// </summary>
    public Task<List<Article>> LoadPageAsync(string url, int page, CancellationToken cancellationToken = default)
    {
        if (page <= 1) return LoadAsync(url, cancellationToken);
        var separator = url.Contains('?', StringComparison.Ordinal) ? "&" : "?";
        return LoadAsync($"{url}{separator}paged={page}", cancellationToken);
    }

    /// <summary>
    /// Descarcă fluxul numai dacă s-a schimbat: trimite versiunea reținută (ETag / Last-Modified);
    /// la răspunsul 304 nu se descarcă și nu se citește nimic. Citirea XML-ului se face în afara
    /// firului interfeței.
    /// </summary>
    public async Task<RssLoadResult> LoadIfChangedAsync(string url, string? etag, DateTimeOffset? lastModified, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (!string.IsNullOrWhiteSpace(etag) && System.Net.Http.Headers.EntityTagHeaderValue.TryParse(etag, out var entityTag))
            request.Headers.IfNoneMatch.Add(entityTag);
        if (lastModified is not null) request.Headers.IfModifiedSince = lastModified;
        using var response = await _client.SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotModified)
            return new RssLoadResult(true, [], etag, lastModified);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var feed = await ParseFeedAsync(stream, cancellationToken).ConfigureAwait(false);
        return new RssLoadResult(false, feed.Articles, response.Headers.ETag?.ToString(), response.Content.Headers.LastModified);
    }

    /// <summary>Titlul și articolele unui flux, pentru verificarea feedurilor găsite.</summary>
    public async Task<RssFeedPreview> LoadPreviewAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await _client.GetAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var feed = await ParseFeedAsync(stream, cancellationToken).ConfigureAwait(false);
        return new RssFeedPreview(response.RequestMessage?.RequestUri?.ToString() ?? url, feed.Title, feed.Articles);
    }

    internal static async Task<(string Title, List<Article> Articles)> ParseFeedAsync(System.IO.Stream stream, CancellationToken cancellationToken)
    {
        using var xmlReader = System.Xml.XmlReader.Create(stream, new System.Xml.XmlReaderSettings
        {
            CheckCharacters = false,
            DtdProcessing = System.Xml.DtdProcessing.Ignore,
            Async = true
        });
        var xml = await XDocument.LoadAsync(xmlReader, LoadOptions.None, cancellationToken).ConfigureAwait(false);
        var records = xml.Descendants().Where(element => element.Name.LocalName is "item" or "entry").ToList();
        if (records.Count == 0) throw new InvalidOperationException(UiText.Translate("Adresa nu conține un flux RSS sau Atom cu articole."));
        var channel = xml.Root?.Elements().FirstOrDefault(element => element.Name.LocalName == "channel") ?? xml.Root;
        var feedTitle = WebUtility.HtmlDecode(channel?.Elements().FirstOrDefault(element => element.Name.LocalName == "title")?.Value ?? string.Empty).Trim();
        return (feedTitle, records.Select(record =>
        {
            string Field(string localName) => record.Elements().FirstOrDefault(element => element.Name.LocalName == localName)?.Value ?? string.Empty;
            var html = Field("encoded");
            if (string.IsNullOrWhiteSpace(html)) html = Field("content");
            if (string.IsNullOrWhiteSpace(html)) html = Field("description");
            if (string.IsNullOrWhiteSpace(html)) html = Field("summary");
            // Feedurile YouTube pun descrierea în media:group/media:description, text simplu cu rânduri noi.
            if (string.IsNullOrWhiteSpace(html))
            {
                var mediaDescription = record.Elements().FirstOrDefault(element => element.Name.LocalName == "group")?
                    .Elements().FirstOrDefault(element => element.Name.LocalName == "description")?.Value;
                if (!string.IsNullOrWhiteSpace(mediaDescription))
                    html = WebUtility.HtmlEncode(mediaDescription.Trim()).Replace("\n", "<br>");
            }

            var altLink = record.Elements()
                .FirstOrDefault(element => element.Name.LocalName == "link" && (element.Attribute("rel") == null || element.Attribute("rel")?.Value == "alternate"))
                ?.Attribute("href")?.Value;
            var link = !string.IsNullOrWhiteSpace(altLink)
                ? altLink
                : (record.Elements().FirstOrDefault(element => element.Name.LocalName == "link")?.Attribute("href")?.Value ?? Field("link"));

            var date = Field("pubDate");
            if (string.IsNullOrWhiteSpace(date)) date = Field("published");
            if (string.IsNullOrWhiteSpace(date)) date = Field("updated");
            var title = WebUtility.HtmlDecode(Field("title")).Trim();
            var id = Field("guid");
            if (string.IsNullOrWhiteSpace(id)) id = Field("id");
            if (string.IsNullOrWhiteSpace(id)) id = link;
            if (string.IsNullOrWhiteSpace(id)) id = $"{title}\n{date}";
            var text = ArticleTextNormalizer.ToReadableText(html);
            return new Article { Id = id, Title = title, Content = text, Link = link, Published = ParseRssDate(date), AudioUrl = AudioEnclosure(record) };
        }).OrderByDescending(item => item.Published).ToList());
    }

    /// <summary>Primul fișier audio http(s) din elementele enclosure ale unui episod de podcast.</summary>
    private static string? AudioEnclosure(XElement record)
    {
        foreach (var enclosure in record.Elements().Where(element => element.Name.LocalName == "enclosure"))
        {
            var url = enclosure.Attribute("url")?.Value?.Trim();
            if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri)) continue;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) continue;
            var type = enclosure.Attribute("type")?.Value ?? string.Empty;
            if (type.StartsWith("audio/", StringComparison.OrdinalIgnoreCase)
                || System.Text.RegularExpressions.Regex.IsMatch(uri.AbsolutePath, @"\.(mp3|m4a|aac|ogg|opus|wav)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                return uri.AbsoluteUri;
        }
        return null;
    }

    public static DateTimeOffset ParseRssDate(string? dateString)
    {
        if (string.IsNullOrWhiteSpace(dateString)) return DateTimeOffset.Now;
        var trimmed = dateString.Trim();
        if (DateTimeOffset.TryParse(trimmed, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var parsed))
            return parsed;
        if (DateTimeOffset.TryParse(trimmed, System.Globalization.CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out parsed))
            return parsed;

        var normalized = System.Text.RegularExpressions.Regex.Replace(trimmed, @"(?i)\b(UT|GMT|UTC)\b", "+0000");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bEST\b", "-0500");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bEDT\b", "-0400");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bCST\b", "-0600");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bCDT\b", "-0500");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bMST\b", "-0700");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bMDT\b", "-0600");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bPST\b", "-0800");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bPDT\b", "-0700");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bCET\b", "+0100");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bCEST\b", "+0200");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bEET\b", "+0200");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bEEST\b", "+0300");
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"(?i)\bBST\b", "+0100");

        if (DateTimeOffset.TryParse(normalized, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsed))
            return parsed;

        return DateTimeOffset.Now;
    }

    /// <summary>Paginile de videoclipuri (YouTube) nu se descarcă pentru citire: pagina de vizionare cere consimțământ.</summary>
    public static bool IsVideoPlatformUrl(string? url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
        var host = uri.Host.ToLowerInvariant();
        return host is "youtube.com" or "youtu.be" || host.EndsWith(".youtube.com", StringComparison.Ordinal);
    }

    public async Task<string> LoadReadableContentAsync(string articleUrl)
    {
        if (IsVideoPlatformUrl(articleUrl)) throw new InvalidOperationException("Pagina video nu se descarcă pentru citire.");
        using var response = await _client.GetAsync(articleUrl);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();
        var pageUrl = response.RequestMessage?.RequestUri?.ToString() ?? articleUrl;
        return await Task.Run(() => ExtractReadableArticle(pageUrl, html));
    }

    /// <summary>Articolul ales de SmartReader, cu structura păstrată, pentru WebReader; null dacă pagina nu este recunoscută.</summary>
    public async Task<string?> LoadReadableHtmlAsync(string articleUrl)
    {
        using var response = await _client.GetAsync(articleUrl);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();
        var pageUrl = response.RequestMessage?.RequestUri?.ToString() ?? articleUrl;
        return await Task.Run(() => ExtractReadableHtml(pageUrl, html));
    }

    public static string? ExtractReadableHtml(string pageUrl, string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return null;
        try
        {
            var article = new SmartReader.Reader(pageUrl, html).GetArticle();
            if (!article.IsReadable || string.IsNullOrWhiteSpace(article.Content)) return null;
            if ((article.TextContent?.Trim().Length ?? 0) < MinimumReadableArticleCharacters) return null;
            var structured = ReaderHtmlSanitizer.Sanitize(article.Content, pageUrl);
            return string.IsNullOrWhiteSpace(structured) ? null : structured;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Minimum length for a SmartReader result; shorter results fall back to the existing extractor.</summary>
    public const int MinimumReadableArticleCharacters = 300;

    /// <summary>
    /// Text lizibil dintr-o pagină HTML: întâi SmartReader (algoritmul Readability), care alege
    /// conținutul articolului fără meniuri și liste laterale; dacă pagina nu este recunoscută ca articol
    /// sau rezultatul este prea scurt, extractorul existent. Ambele trec prin aceeași curățare.
    /// </summary>
    public static string ExtractReadableArticle(string pageUrl, string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;
        var readable = TryExtractWithReadability(pageUrl, html);
        return readable is not null ? CleanReadableContent(readable) : CleanReadableContent(html);
    }

    private static string? TryExtractWithReadability(string pageUrl, string html)
    {
        try
        {
            var article = new SmartReader.Reader(pageUrl, html).GetArticle();
            if (!article.IsReadable || string.IsNullOrWhiteSpace(article.TextContent)) return null;
            // Un paragraf pe linie; liniile goale multiple se reduc la una.
            var text = System.Text.RegularExpressions.Regex.Replace(article.TextContent, @"[ \t ]+", " ");
            text = System.Text.RegularExpressions.Regex.Replace(text, @" ?\r?\n ?", "\n");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\n{3,}", "\n\n").Trim();
            if (text.Length < MinimumReadableArticleCharacters) return null;
            // Rezultatul este text simplu; entitățile sunt păstrate ca text de curățarea ulterioară.
            return WebUtility.HtmlEncode(text).Replace("\n", "<br>");
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Applies the same readable-content cleanup to cached HTML or text.</summary>
    public static string CleanReadableContent(string? content) =>
        string.IsNullOrWhiteSpace(content) ? string.Empty : ExtractReadableText(content);

    /// <summary>Also removes a title duplicated in the article body and standalone source metadata.</summary>
    public static string CleanReadableContent(string? content, string? articleTitle)
    {
        var text = CleanReadableContent(content);
        if (string.IsNullOrWhiteSpace(text)) return text;

        var title = ArticleTextNormalizer.ToReadableText(articleTitle);
        if (!string.IsNullOrWhiteSpace(title) && text.StartsWith(title, StringComparison.CurrentCultureIgnoreCase))
        {
            var remainder = text[title.Length..];
            if (remainder.Length == 0 || char.IsWhiteSpace(remainder[0]))
                text = remainder.TrimStart();
        }

        text = System.Text.RegularExpressions.Regex.Replace(text, @"(?im)^\s*(?:Source|Sursă)(?:\s*\([^\r\n)]*\))?\s*$", " ");
        text = System.Text.RegularExpressions.Regex.Replace(text, "(\\r?\\n\\s*){2,}", Environment.NewLine + Environment.NewLine);
        return text.Trim();
    }

    private static string ExtractHtmlElement(string html, string name) => System.Text.RegularExpressions.Regex.Match(html, $"<{name}\\b[^>]*>([\\s\\S]*?)</{name}>", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Groups[1].Value;
    private static string ExtractReadableText(string html)
    {
        var article = ExtractHtmlElement(html, "article");
        if (string.IsNullOrWhiteSpace(article)) article = ExtractHtmlElement(html, "main");
        if (string.IsNullOrWhiteSpace(article)) article = html;
        article = System.Text.RegularExpressions.Regex.Replace(article, @"<(script|style|noscript|svg|nav|header|footer|aside)\b[^>]*>[\s\S]*?</\1\s*>", " ", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        article = System.Text.RegularExpressions.Regex.Replace(article, @"<text\b[\s\S]*?</svg>", " ", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        article = System.Text.RegularExpressions.Regex.Replace(article, "background-(?:position|repeat|image|size|color)\\s*:[^;]+;?", " ", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        article = System.Text.RegularExpressions.Regex.Replace(article, @"\+(?=[<>])", string.Empty);
        article = System.Text.RegularExpressions.Regex.Replace(article, "<!--[\\s\\S]*?-->", " ");
        // Titlurile încep pe linie nouă, ca etichetele de secțiune să fie recunoscute și după un element inline.
        article = System.Text.RegularExpressions.Regex.Replace(article, @"<(?=h[1-6]\b)", Environment.NewLine + "<", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        article = System.Text.RegularExpressions.Regex.Replace(article, "<(br|/p|/div|/li|/h[1-6])[^>]*>", Environment.NewLine, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        var text = WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(article, "<[^>]+>", " "));
        text = WebUtility.HtmlDecode(text);
        // Reclamele livrate ca JavaScript escapate pot rămâne text după eliminarea tagurilor.
        text = System.Text.RegularExpressions.Regex.Replace(text, @"(?is)googletag\.cmd\.push\(function\(\).*?(?:\}\);|$)", " ");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"(?is)<text\b.*?</svg>", " ");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\s*""\);\s*""\s*>\s*", " ");
        text = AdLabelLines.Replace(text, string.Empty);
        text = UppercaseAdLabels.Replace(text, " ");
        text = CommentLabels.Replace(text, string.Empty);
        text = CommentCounts.Replace(text, " ");
        text = HomeNavigationBlocks.Replace(text, " ");
        text = AffiliateBlocks.Replace(text, " ");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"(?is)\b(?:Source\s*\([^)]*\)|Sursă\s*\([^)]*\))", " ");
        text = PreferredSourceBlocks.Replace(text, " ");
        text = RelatedArticleBlocks.Replace(text, " ");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"(?im)^\s*\d+\s*/\s*\d+\s*$", " ");
        // Subsolurile editoriale și meniurile de politică nu fac parte din articol.
        text = System.Text.RegularExpressions.Regex.Replace(text, @"(?m)^[ \t]*O campanie editorială\b(?s:.*)", " ");
        text = System.Text.RegularExpressions.Regex.Replace(text, "[ \\t]+", " ");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"[ \t]*\r?\n[ \t]*", Environment.NewLine);
        text = System.Text.RegularExpressions.Regex.Replace(text, "(\\r?\\n\\s*){2,}", Environment.NewLine + Environment.NewLine);
        return text.Trim();
    }
}

/// <summary>Rezultatul unei descărcări condiționate: NotModified înseamnă că serverul a confirmat că fluxul nu s-a schimbat.</summary>
public sealed record RssLoadResult(bool NotModified, List<Article> Articles, string? ETag, DateTimeOffset? LastModified);

/// <summary>Un flux verificat: adresa finală, titlul declarat și articolele citite.</summary>
public sealed record RssFeedPreview(string Url, string Title, List<Article> Articles);
