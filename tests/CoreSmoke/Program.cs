using System.Globalization;
using System.Buffers.Binary;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CititorRSS.Jaws.Services.Content;
using CititorRSS.Jaws.Services.Rss;
using CititorRSS.Jaws.Services.Update;
using CititorRSS.Jaws.Localization;
using CititorRSS.Jaws;

var checks = 0;
void Check(bool condition, string description)
{
    checks++;
    if (!condition) throw new InvalidOperationException($"Eșec: {description}");
}

var now = DateTimeOffset.UtcNow;
var ruleFeed = new Feed { Name = "Reguli test" };
var autoRule = new ArticleRule { Name = "Android", Enabled = true, Terms = ["android"], Tags = ["Tehnologie"], MarkReadLater = true };
var tagged = new Article { Id = "rule-1", Title = "ANDROID nou", Tags = ["personal"], IsRead = true, IsFavorite = true };
Check(ArticleRules.ApplyIncoming([autoRule], ruleFeed, tagged), "regula aplicată articolului nou");
Check(tagged.ReadLater && tagged.Tags.SequenceEqual(new[] { "personal", "Tehnologie" }) && tagged.IsRead && tagged.IsFavorite, "reguli strict aditive");
tagged.ReadLater = false; tagged.Tags.Remove("Tehnologie");
Check(!ArticleRules.ApplyIncoming([autoRule], ruleFeed, tagged) && !tagged.ReadLater, "excluderea manuală nu este anulată la actualizare");
var persistedFeed = JsonSerializer.Deserialize<Feed>(JsonSerializer.Serialize(ruleFeed))!;
Check(!ArticleRules.ApplyIncoming([autoRule], persistedFeed, tagged), "evidența procesării supraviețuiește repornirii");
var disabled = autoRule.Copy(); disabled.Enabled = false;
Check(!ArticleRules.Apply([disabled], ruleFeed, new Article { Title = "Android" }), "regulă dezactivată");
var wordRule = autoRule.Copy(); wordRule.Terms = ["AI"];
Check(!ArticleRules.Matches(wordRule, ruleFeed, new Article { Title = "Mai multe știri" }), "AI nu se potrivește în mai");
wordRule.Terms = ["inteligenta artificiala"];
Check(ArticleRules.Matches(wordRule, ruleFeed, new Article { Title = "Inteligență artificială!" }), "expresie cu diacritice");
Check(!ArticleRules.Matches(wordRule, ruleFeed, new Article { Title = "Inteligență nouă artificială" }), "expresie întreagă");
wordRule.Terms = ["android", "telefon"]; wordRule.MatchAll = true;
Check(!ArticleRules.Matches(wordRule, ruleFeed, new Article { Title = "Android" }), "toate expresiile obligatorii");
Check(ArticleRules.Matches(wordRule, ruleFeed, new Article { Title = "Android", Content = "<p>Telefon</p>" }), "potrivire în titlu și conținut");
wordRule.IncludeContent = false;
Check(!ArticleRules.Matches(wordRule, ruleFeed, new Article { Title = "Android", Content = "telefon" }), "limitare la titlu");
wordRule = autoRule.Copy(); wordRule.AllFeeds = false;
Check(!ArticleRules.Matches(wordRule, ruleFeed, tagged), "selecția goală de feeduri nu înseamnă toate");
wordRule.FeedIds.Add(ruleFeed.Id);
Check(ArticleRules.Matches(wordRule, ruleFeed, tagged), "feed selectat");
var oldArticle = new Article { Id = "existing", Title = "Android" };
ruleFeed.Articles.Add(oldArticle); ArticleRules.SeedExisting(ruleFeed);
Check(!ArticleRules.ApplyIncoming([autoRule], ruleFeed, oldArticle), "articolele existente nu sunt procesate automat");
Check(ArticleRules.Apply([autoRule], ruleFeed, oldArticle), "aplicare explicită la articol existent");
Check(!ArticleRules.Apply([autoRule], ruleFeed, oldArticle), "aplicare repetată fără etichete duplicate");
var stacked = autoRule.Copy(); stacked.Tags = ["tehnologie", "mobil"];
ArticleRules.Apply([autoRule, stacked], ruleFeed, oldArticle);
Check(oldArticle.Tags.Count == 2 && oldArticle.Tags.Contains("mobil"), "reguli cumulate fără duplicate");
Check(ArticleRetention.ShouldKeep(oldArticle, now.AddDays(1)), "Mai târziu protejează retenția");
var baseline = new Article { Title = "Android", NewsBlurLastLocalTags = ["remote"], Tags = ["remote"], NewsBlurLastLocalSaved = false };
ArticleRules.Apply([autoRule], ruleFeed, baseline);
Check(baseline.NewsBlurLastLocalTags.SequenceEqual(new[] { "remote" }) && baseline.NewsBlurLastLocalSaved == false, "regulile nu alterează baza sincronizării");
var ruleBackup = BackupPolicy.SanitizeSettings(new AppSettings { ArticleRules = [autoRule] });
autoRule.Tags.Add("test copie");
Check(ruleBackup.ArticleRules.Count == 1 && !ruleBackup.ArticleRules[0].Tags.Contains("test copie"), "reguli păstrate și copiate în backup");
autoRule.Tags.Remove("test copie");
Check(!ArticleRules.Matches(autoRule, ruleFeed, new Article { Content = "<script>android</script><p>altceva</p>" }), "nu caută în scripturi HTML");
Check(ArticleRules.Matches(autoRule, ruleFeed, new Article { Content = "<p>Android &amp; telefoane</p>" }), "căutare în text HTML vizibil");
var emptyRule = autoRule.Copy(); emptyRule.Terms = [" ", ""];
Check(!ArticleRules.Matches(emptyRule, ruleFeed, tagged), "regula fără expresii nu se potrivește tuturor");
var onlyTag = autoRule.Copy(); onlyTag.MarkReadLater = false;
var onlyTagged = new Article { Title = "Android" };
ArticleRules.Apply([onlyTag], ruleFeed, onlyTagged);
Check(!onlyTagged.ReadLater && onlyTagged.Tags.Count == 1, "regulă numai pentru etichetă");
var onlyLater = autoRule.Copy(); onlyLater.Tags = [];
var laterArticle = new Article { Title = "Android", NewsBlurLastLocalTags = [] };
ArticleRules.Apply([onlyLater], ruleFeed, laterArticle);
Check(laterArticle.ReadLater && laterArticle.Tags.Count == 0 && laterArticle.AutomationPendingNewsBlurBaseline, "Mai târziu fără etichete și asociere NewsBlur încă absentă");
var changedId = new Article { Id = "another", Link = "https://example.test/same", Title = "Android" };
var firstId = new Article { Id = "first", Link = changedId.Link, Title = "Android" };
ArticleRules.ApplyIncoming([autoRule], ruleFeed, firstId);
Check(!ArticleRules.ApplyIncoming([autoRule], ruleFeed, changedId), "identificator schimbat dar aceeași adresă nu reprocesează");
var seenWhileDisabled = new Article { Id = "disabled-first", Title = "Android" };
ArticleRules.ApplyIncoming([], ruleFeed, seenWhileDisabled);
Check(!ArticleRules.ApplyIncoming([autoRule], ruleFeed, seenWhileDisabled), "activarea ulterioară nu aplică retroactiv");
var mergeA = new Feed { Url = "https://example.test/rules", AutomationSeen = ["A"] };
var mergeB = new Feed { Url = mergeA.Url, AutomationSeen = ["B"] };
var mergeList = new List<Feed> { mergeA, mergeB };
DuplicateCleaner.Clean(mergeList);
Check(mergeList.Count == 1 && mergeList[0].AutomationSeen.SetEquals(new[] { "A", "B" }), "comasarea păstrează istoricul regulilor");
Check(ShortcutSearch.Matches("Cititor Orizont. Ctrl+Shift+F8. Schimbă modul", "ctrl + shift + f8"), "căutare scurtături cu spații în combinație");
Check(ShortcutSearch.Matches("Citire vocală. F9. Citește articolul", "articolul vocala"), "căutare scurtături cu termeni multipli și fără diacritice");
Check(ArticleOpenModeIds.Normalize("BrowserReader") == ArticleOpenModeIds.BrowserReader && ArticleOpenModeIds.Normalize("orizont") == ArticleOpenModeIds.Orizont && ArticleOpenModeIds.Normalize("necunoscut") == ArticleOpenModeIds.Default, "modul Citire al browserului se păstrează la feed, fără a afecta modurile existente");
Check(ShortcutSearch.Matches("Citire vocală. F9", "  "), "căutarea goală păstrează scurtăturile");
Check(!ShortcutSearch.Matches("Citire vocală. F9", "vocală export"), "toți termenii căutării trebuie să corespundă");
var feeds = Enumerable.Range(1, 5).Select(feedNumber => new Feed
{
    Name = $"Feed {feedNumber}",
    Url = $"https://example{feedNumber}.test/rss",
    Folder = feedNumber % 2 == 0 ? "Tehnologie" : "Actualitate",
    Articles = Enumerable.Range(1, 240).Select(articleNumber => new Article
    {
        Id = $"feed-{feedNumber}-article-{articleNumber}",
        Title = articleNumber == 17 ? "Călin Georgescu despre tehnologie" : $"Știre {articleNumber}",
        Content = articleNumber == 17 ? "Analiză despre tehnologie și actualitate" : "Conținut de test",
        Link = $"https://example{feedNumber}.test/{articleNumber}",
        Published = now.AddMinutes(-articleNumber)
    }).ToList()
}).ToList();

Check(feeds.SelectMany(feed => feed.Articles).Count() == 1200, "setul de stres conține 1.200 de articole");
Check(ArticleSearch.Matches(feeds[0].Articles[16], "calin georgescu"), "căutarea fără diacritice și cu două cuvinte");
Check(ArticleSearch.Matches(feeds[0].Articles[16], "tehnologie actualitate"), "căutarea cu mai multe cuvinte în titlu/conținut");
Check(!ArticleSearch.Matches(feeds[0].Articles[0], "cuvânt inexistent"), "căutarea nu returnează rezultate false");
var exportArticle = new Article { Title = "Titlu: test?", Content = "Conținut exportat", Link = "https://example.test/article" };
Check(ArticleExportService.SanitizeFileName(exportArticle.Title) == "Titlu_ test_", "numele fișierului exportat elimină caracterele interzise de Windows");
var plainExport = ArticleExportService.BuildText(exportArticle, exportArticle.Content, "Feed test");
Check(plainExport.Contains(UiText.Translate("Conținut preluat prin Orizont RSS:")) && plainExport.Contains(ArticleSharing.PresentationUrl) &&
      plainExport.Contains(UiText.Translate("Sursa articolului:")) && plainExport.Contains(exportArticle.Link),
    "exportul original păstrează footerul localizat, linkul Orizont RSS și sursa articolului");
var translatedContext = new ArticleDistributionContext(exportArticle.Title, "Original article body", "Translated article body", exportArticle.Link, "DeepL", "română");
var translatedNote = translatedContext.BuildTranslationNote("Traducere automată realizată prin {0} în limba {1}.");
var translatedExport = ArticleExportService.BuildText(exportArticle, translatedContext, "Feed test", "Conținut preluat prin Orizont RSS:", "Sursa articolului:", translatedNote);
Check(translatedExport.Contains("Translated article body") && !translatedExport.Contains("Original article body"), "exportul folosește textul afișat și păstrează separat contextul original");
Check(translatedExport.Contains("Traducere automată realizată prin DeepL în limba română.") && translatedExport.Contains(ArticleSharing.PresentationUrl) && translatedExport.Contains(exportArticle.Link), "exportul tradus păstrează furnizorul, limba și ambele surse");
var restoredContext = translatedContext with { DisplayText = "Original article body", TranslationProvider = null, TranslationLanguage = null };
var restoredNote = restoredContext.BuildTranslationNote("Traducere automată realizată prin {0} în limba {1}.");
var restoredExport = ArticleExportService.BuildText(exportArticle, restoredContext, "Feed test", "Conținut preluat prin Orizont RSS:", "Sursa articolului:", restoredNote);
Check(restoredNote is null && !restoredExport.Contains("Traducere automată realizată"), "exportul original nu păstrează o mențiune învechită de traducere");
var exportTestFolder = Path.Combine(Path.GetTempPath(), "OrizontRSS-CoreSmoke-" + Guid.NewGuid().ToString("N"));
var txtExport = ArticleExportService.Save(exportArticle, exportArticle.Content, exportTestFolder, "Feed test", "txt");
var rtfExport = ArticleExportService.Save(exportArticle, exportArticle.Content, exportTestFolder, "Feed test", "rtf");
var translatedTxtExport = ArticleExportService.Save(exportArticle, translatedContext, exportTestFolder, "Feed test", "txt",
    "Conținut preluat prin Orizont RSS:", "Sursa articolului:", translatedNote);
var translatedRtfExport = ArticleExportService.Save(exportArticle, translatedContext, exportTestFolder, "Feed test", "rtf",
    "Conținut preluat prin Orizont RSS:", "Sursa articolului:", translatedNote);
Check(File.Exists(txtExport) && Path.GetExtension(txtExport) == ".txt", "exportul TXT creează fișierul în folderul configurat");
Check(File.Exists(rtfExport) && Path.GetExtension(rtfExport) == ".rtf", "exportul RTF creează fișierul în folderul configurat");
Check(File.ReadAllText(translatedTxtExport).Contains("Traducere automată realizată prin DeepL în limba română.") && File.ReadAllText(translatedTxtExport).Contains(exportArticle.Link), "TXT tradus păstrează nota și sursa");
Check(File.ReadAllText(translatedRtfExport).Contains("DeepL") && File.ReadAllText(translatedRtfExport).Contains(exportArticle.Link), "RTF tradus păstrează furnizorul și sursa");
Directory.Delete(exportTestFolder, true);
Check(DuplicateCleaner.DistinctForDisplay(feeds.SelectMany(feed => feed.Articles)).Count() == 1200, "vederea globală nu limitează lista la 10 articole");
Check(NewsBlurMetadataConflictPolicy.IsConflict(true, true, "Nume local", "Nume NewsBlur", StringComparison.Ordinal), "modificările concurente cu valori diferite cer alegere explicită");
Check(!NewsBlurMetadataConflictPolicy.IsConflict(true, true, "Același nume", "Același nume", StringComparison.Ordinal), "modificările concurente convergente nu sunt conflict");
Check(!NewsBlurMetadataConflictPolicy.IsConflict(true, true, "Tehnologie", "tehnologie", StringComparison.CurrentCultureIgnoreCase), "diferențele de majuscule din folder nu creează conflict");
Check(!NewsBlurMetadataConflictPolicy.IsConflict(true, false, "Nume local", "Nume vechi", StringComparison.Ordinal), "schimbarea într-o singură parte se sincronizează fără dialog de conflict");
Check(NewsBlurBootstrapPolicy.RequiresInitialImport("grifnas", null), "profilul nou începe cu import unidirecțional din NewsBlur");
Check(!NewsBlurBootstrapPolicy.RequiresInitialImport("Grifnas", "grifnas"), "inițializarea completă este păstrată pentru același cont indiferent de majuscule");
Check(NewsBlurBootstrapPolicy.RequiresInitialImport("alt-cont", "grifnas"), "schimbarea contului NewsBlur cere inițializare separată");
Check(NewsBlurBootstrapPolicy.HasExistingRemoteLink([new Feed { NewsBlurFeedId = "42" }], [new NewsBlurFeedInfo("42", "Exemplu", "https://example.test/rss", "Tehnologie")]), "instalarea deja asociată este recunoscută și trece la flux bidirecțional");
Check(!NewsBlurBootstrapPolicy.HasExistingRemoteLink([new Feed { NewsBlurFeedId = "42" }], [new NewsBlurFeedInfo("84", "Exemplu", "https://example.test/rss", "Tehnologie")]), "un profil curat nu este confundat cu o instalare sincronizată anterior");
Check(!NewsBlurBootstrapPolicy.HasExistingRemoteLink([new Feed { IsDemo = true, NewsBlurFeedId = "42" }], [new NewsBlurFeedInfo("42", "Exemplu", "https://example.test/rss", "Tehnologie")]), "un feed demonstrativ nu marchează profilul drept sincronizat anterior");
var matchedNewsBlurSubscriptions = new NewsBlurSubscription[]
{
    new("Exemplu", "https://EXAMPLE.test:443/rss/", "Tehnologie"),
    new("Știri", "https://news.example.test/feed?format=rss", "Neorganizate")
};
var matchedNewsBlurIndex = new NewsBlurFeedInfo[]
{
    new("42", "Exemplu", "https://example.test/rss", "Tehnologie"),
    new("84", "Știri", "https://news.example.test/feed?format=rss", "Neorganizate")
};
Check(NewsBlurFeedSnapshotPolicy.IsComplete(matchedNewsBlurSubscriptions, matchedNewsBlurIndex, out _), "snapshoturile complete OPML și feed-index sunt validate cu URL-uri normalizate");
Check(NewsBlurFeedSnapshotPolicy.IsComplete([], [], out _), "un cont NewsBlur gol este o stare validă numai când ambele liste sunt goale");
Check(!NewsBlurFeedSnapshotPolicy.IsComplete(matchedNewsBlurSubscriptions, matchedNewsBlurIndex[..1], out _), "un index NewsBlur incomplet blochează sincronizarea și ștergerile");
Check(!NewsBlurFeedSnapshotPolicy.IsComplete(matchedNewsBlurSubscriptions, [.. matchedNewsBlurIndex, matchedNewsBlurIndex[0] with { FeedId = "99" }], out _), "adresele repetate în index blochează oglindirea");
var mediafaxLocalOnly = new Feed { Name = "Mediafax -", Url = "http://www.mediafax.ro/rss/economic/" };
var mediafaxRemoteAlias = new NewsBlurSubscription("Mediafax -", "http://feeds.feedburner.com/MediafaxEconomic", "Știri generale");
var mediafaxNameAddressMismatch = NewsBlurFeedSnapshotPolicy.FindNameAddressMismatches([mediafaxLocalOnly], [mediafaxRemoteAlias]);
Check(mediafaxNameAddressMismatch.Count == 1 && ReferenceEquals(mediafaxNameAddressMismatch[0].LocalFeed, mediafaxLocalOnly), "numele identic și URL-ul diferit opresc preventiv oglindirea înaintea importului aliasului");
Check(NewsBlurFeedSnapshotPolicy.FindNameAddressMismatches(
    [mediafaxLocalOnly, new Feed { Name = "Mediafax", Url = "https://other.example.test/rss" }], [mediafaxRemoteAlias]).Count == 0,
    "potrivirea ambiguă a numelui nu atribuie automat un alias");
Check(NewsBlurFeedSnapshotPolicy.FindNameAddressMismatches(
    [new Feed { Name = "Același feed", Url = "https://example.test/rss" }], [new NewsBlurSubscription("Același-feed", "https://www.example.test/rss", "Actualitate")]).Count == 0,
    "numele egal nu avertizează când URL-urile sunt echivalente prin aliasul www acceptat");
var addBefore = new NewsBlurFeedInfo[] { new("7", "Alt feed", "https://other.example.test/rss", "Actualitate") };
var newlyAddedWrongAlias = new NewsBlurFeedInfo("8", "Mediafax -", "http://feeds.feedburner.com/MediafaxEconomic", "Știri generale");
Check(ReferenceEquals(NewsBlurFeedSnapshotPolicy.FindUniqueNewMismatchedFeed(addBefore, [.. addBefore, newlyAddedWrongAlias], mediafaxLocalOnly.Url, mediafaxLocalOnly.Name), newlyAddedWrongAlias),
    "după un POST, aliasul nou cu nume unic poate fi identificat precis pentru revenire");
Check(NewsBlurFeedSnapshotPolicy.FindUniqueNewMismatchedFeed([.. addBefore, newlyAddedWrongAlias], [.. addBefore, newlyAddedWrongAlias], mediafaxLocalOnly.Url, mediafaxLocalOnly.Name) is null,
    "un alias existent înainte de POST nu este declarat nou și nu poate fi șters automat");
Check(NewsBlurFeedSnapshotPolicy.FindUniqueNewMismatchedFeed(addBefore, [.. addBefore, newlyAddedWrongAlias, new NewsBlurFeedInfo("9", "Mediafax -", "https://another.example.test/feed", "Știri")], mediafaxLocalOnly.Url, mediafaxLocalOnly.Name) is null,
    "mai multe abonamente noi cu același nume blochează ștergerea automată ambiguă");
Check(NewsBlurFeedSnapshotPolicy.FindUniqueNewMismatchedFeed(addBefore, [.. addBefore, newlyAddedWrongAlias with { Name = "Mediafax Economic" }], mediafaxLocalOnly.Url, mediafaxLocalOnly.Name) is null,
    "un nume doar asemănător nu este suficient pentru a elimina un feed remote");
Check(NewsBlurFeedSnapshotPolicy.FindUniqueNewMismatchedFeed(addBefore, [.. addBefore, newlyAddedWrongAlias, new NewsBlurFeedInfo("10", "Mediafax -", mediafaxLocalOnly.Url, "Știri")], mediafaxLocalOnly.Url, mediafaxLocalOnly.Name) is null,
    "confirmarea URL-ului exact prevalează și nu șterge niciun feed în plus");
var localDuplicateGroups = NewsBlurFeedSnapshotPolicy.FindDuplicateLocalFeeds(
[
    new Feed { Name = "Feed original", Folder = "Știri", Url = "https://example.test/rss/" },
    new Feed { Name = "Copie", Folder = "Arhivă", Url = "https://EXAMPLE.test/rss" },
    new Feed { Name = "Feed unic", Url = "https://other.example.test/rss" }
]);
Check(localDuplicateGroups.Count == 1 && localDuplicateGroups[0].Count == 2, "duplicatele locale normalizate sunt grupate pentru afișarea avertizării NewsBlur");
var cleanupFeedDeletions = NewsBlurFeedSnapshotPolicy.CreateCleanupDeletions(
[
    new Feed { Name = "Feed suprapus eliminat", Url = "https://overlap.example.test/rss", NewsBlurFeedId = "91" },
    new Feed { Name = "Copie cu aceeași adresă", Url = "https://EXAMPLE.test:443/rss", NewsBlurFeedId = "92" }
],
[
    new Feed { Name = "Feed păstrat", Url = "https://example.test/rss/", NewsBlurFeedId = "42" }
]);
Check(cleanupFeedDeletions.Count == 1 && cleanupFeedDeletions[0].FeedId == "91", "curățarea programează dezabonarea NewsBlur doar pentru feedul suprapus eliminat cu adresă distinctă");
Check(NewsBlurFeedSnapshotPolicy.IsValidPendingDeletion(new NewsBlurPendingFeedDeletion { Url = "https://overlap.example.test/rss" }), "dezabonarea confirmată prin curățare poate fi rezolvată după adresă când lipsește ID-ul NewsBlur local");
Check(!NewsBlurFeedSnapshotPolicy.IsValidPendingDeletion(new NewsBlurPendingFeedDeletion()), "o cerere de dezabonare fără ID și fără adresă validă este respinsă");
Check(NewsBlurFeedSnapshotPolicy.IsRemoteDeletion(new Feed { NewsBlurFeedId = "42", Url = "https://example.test/rss" }, []), "lipsa unui feed asociat din snapshotul complet reprezintă o ștergere remote");
Check(!NewsBlurFeedSnapshotPolicy.IsRemoteDeletion(new Feed { NewsBlurFeedId = "42", Url = "https://example.test/rss" }, [new NewsBlurFeedInfo("99", "Reabonat", "https://example.test/rss", "Neorganizate")]), "reabonarea aceleiași adrese remote nu se confundă cu ștergerea");
Check(!NewsBlurFeedSnapshotPolicy.IsRemoteDeletion(new Feed { Url = "https://example.test/rss" }, []), "un feed local neasociat nu este șters doar pentru că lipsește remote");
Check(!NewsBlurBootstrapPolicy.IsSyncEligible(new Feed { IsDemo = true }), "feedurile demonstrative nu se trimit sau sincronizează ca date reale");
Check(NewsBlurBootstrapPolicy.IsSyncEligible(new Feed { Url = "https://example.test/rss" }), "feedurile reale rămân eligibile pentru sincronizarea bidirecțională");
Check(NewsBlurReadStatePolicy.Decide(true, false, false, false) == NewsBlurReadSyncAction.SendRead, "marcarea locală ca citit trimite citit către NewsBlur");
Check(NewsBlurReadStatePolicy.Decide(false, true, true, true) == NewsBlurReadSyncAction.SendUnread, "marcarea locală ca necitit trimite necitit către NewsBlur");
Check(NewsBlurReadStatePolicy.Decide(false, false, true, false) == NewsBlurReadSyncAction.ApplyRemote, "schimbarea remote se preia când localul nu s-a schimbat");
Check(NewsBlurReadStatePolicy.Decide(true, false, true, false) == NewsBlurReadSyncAction.AlreadyAligned, "aceeași schimbare pe ambele părți nu este conflict");
Check(NewsBlurReadStatePolicy.Decide(true, false, false, true) == NewsBlurReadSyncAction.Conflict, "schimbările simultane cu valori diferite rămân conflict");
Check(NewsBlurReadStatePolicy.Decide(false, false, false, false) == NewsBlurReadSyncAction.None, "starea neschimbată nu trimite comenzi");
Check(NewsBlurFolderMapping.IsUnorganized(" neorganizate ") && !NewsBlurFolderMapping.IsNamedFolder("Neorganizate"), "Neorganizate este o categorie specială, nu folder NewsBlur propriu-zis");
Check(NewsBlurFolderMapping.ToNewsBlurFolder("Neorganizate") == string.Empty && NewsBlurFolderMapping.FromNewsBlurFolder(null) == "Neorganizate", "feedurile fără folder NewsBlur se mapează la Neorganizate");
var moveToRoot = NewsBlurFolderMapping.CreateMoveFeedParameters("42", "Știri", "Neorganizate");
Check(moveToRoot.Single(item => item.Key == "in_folder").Value == "Știri" && moveToRoot.Single(item => item.Key == "to_folder").Value == string.Empty, "ștergerea folderului mută feedurile la nivelul superior NewsBlur, nu le dezabonează");
var moveFromRoot = NewsBlurFolderMapping.CreateMoveFeedParameters("42", "Neorganizate", "Știri");
Check(moveFromRoot.Single(item => item.Key == "in_folder").Value == string.Empty && moveFromRoot.Single(item => item.Key == "to_folder").Value == "Știri", "mutarea unui feed neorganizat într-un folder folosește nivelul superior ca sursă");

var topicCatalog = CititorRSS.Jaws.Services.Rss.TopicFeedSearchService.GetCatalog();
Check(topicCatalog.Categories.Count > 0, "catalogul de feeduri pe categorii conține categorii definite");
var techResults = CititorRSS.Jaws.Services.Rss.TopicFeedSearchService.SearchCatalog("tehnologie", null);
Check(techResults.Count > 0, "căutarea în catalogul local returnează feeduri pentru 'tehnologie'");
var newsCategoryResults = CititorRSS.Jaws.Services.Rss.TopicFeedSearchService.SearchCatalog(null, "Știri & Actualitate");
Check(newsCategoryResults.Count > 0, "filtrul pe categorie returnează feedurile din Știri & Actualitate");

var cutoff = now.AddDays(-90);
var old = new Article { Id = "old", Published = now.AddDays(-100) };
var favoriteOld = new Article { Id = "favorite", Published = now.AddDays(-100), IsFavorite = true };
var laterOld = new Article { Id = "later", Published = now.AddDays(-100), ReadLater = true };
var retentionFeed = new Feed { Articles = [old, favoriteOld, laterOld] };
Check(ArticleRetention.CountExpired([retentionFeed], cutoff) == 1, "retenția numără numai articolul obișnuit expirat");
Check(ArticleRetention.RemoveExpired([retentionFeed], cutoff) == 1 && retentionFeed.Articles.Count == 2, "retenția păstrează favoritele și articolele pentru mai târziu");
Check(!ArticleRetention.ShouldKeep(now.AddDays(-100), false, false, cutoff), "articolele NewsBlur obișnuite expirate nu se reimportă în Orizont");
Check(ArticleRetention.ShouldKeep(now.AddDays(-100), true, false, cutoff) && ArticleRetention.ShouldKeep(now.AddDays(-100), false, true, cutoff), "articolele NewsBlur salvate ca favorite sau Mai târziu rămân protejate de retenție");

var attentionByErrors = new Feed { ConsecutiveFailures = 3, AddedOn = now };
var attentionBySilence = new Feed { AddedOn = now.AddDays(-100), LastArticleReceivedOn = now.AddDays(-91) };
Check(attentionByErrors.NeedsAttention && attentionByErrors.AttentionReason.Length > 0, "feedul cu trei erori necesită atenție");
Check(attentionBySilence.NeedsAttention && attentionBySilence.HasThreeMonthSilence, "feedul fără articole timp de trei luni necesită atenție");

var duplicateArticleA = new Article { Id = "same", Title = "A", Link = "https://example.test/a", Published = now, IsFavorite = true, Tags = ["important"] };
var duplicateArticleB = new Article { Id = "same", Title = "A", Link = "https://example.test/a", Published = now.AddMinutes(-1), ReadLater = true, Tags = ["de verificat"] };
var duplicateFeeds = new List<Feed>
{
    new() { Name = "Principal", Url = "https://example.test/rss/", Articles = [duplicateArticleA] },
    new() { Name = "Copie", Url = "https://EXAMPLE.test:443/rss", Articles = [duplicateArticleB] }
};
var analysis = DuplicateCleaner.Analyze(duplicateFeeds);
Check(analysis.FeedGroups == 1 && analysis.ExtraFeedCopies == 1, "duplicatele de feed sunt detectate");
var cleanup = DuplicateCleaner.Clean(duplicateFeeds);
Check(cleanup.RemovedFeedCopies == 1 && duplicateFeeds.Count == 1, "duplicatele de feed sunt comasate");
Check(duplicateFeeds[0].Articles.Count == 1 && duplicateFeeds[0].Articles[0].IsFavorite && duplicateFeeds[0].Articles[0].ReadLater, "comasarea păstrează marcajele articolului");
Check(duplicateFeeds[0].Articles[0].Tags.Count == 2, "comasarea păstrează etichetele articolului");

var settings = new AppSettings
{
    GeminiEnabled = true,
    EncryptedGeminiKey = "ENCRYPTED-SECRET",
    ReaderWindowWidth = 1234,
    ReaderWindowHeight = 777,
    ReaderFontSize = 22,
    ReaderWideSpacing = true,
    SpeechEngine = SpeechEngineIds.EspeakNg,
    EspeakVoiceName = "ro",
    EspeakVariant = "max",
    EspeakInflection = 75,
    NewsBlurPendingFeedDeletions =
    [
        new NewsBlurPendingFeedDeletion { FeedId = "42", Url = "https://example.test/rss", Name = "Exemplu", Folder = "Tehnologie" }
    ],
    NewsBlurBootstrapCompletedUsername = "grifnas"
};
var sanitized = BackupPolicy.SanitizeSettings(settings);
var backupJson = JsonSerializer.Serialize(new BackupDocument { Feeds = feeds, Settings = sanitized });
Check(!sanitized.GeminiEnabled && sanitized.EncryptedGeminiKey is null, "backupul dezactivează și elimină cheia Gemini");
Check(!backupJson.Contains("ENCRYPTED-SECRET", StringComparison.Ordinal), "cheia Gemini nu apare în JSON-ul backupului");
Check(sanitized.ReaderWindowWidth == 1234 && sanitized.ReaderWideSpacing, "backupul păstrează setările de afișare");
Check(sanitized.EspeakVoiceName == "ro" && sanitized.EspeakVariant == "max" && sanitized.EspeakInflection == 75, "backupul păstrează limba, varianta și intonația eSpeak");
Check(sanitized.NewsBlurPendingFeedDeletions.Count == 1 && sanitized.NewsBlurPendingFeedDeletions[0].FeedId == "42", "backupul păstrează coada de dezabonări confirmate fără sesiunea NewsBlur");
Check(sanitized.NewsBlurBootstrapCompletedUsername is null, "backupul nu transferă marcajul de inițializare între calculatoare");

var localDemo = DemoFeedCatalog.CreateLocalFeed("ro-RO");
Check(DemoFeedCatalog.IsLocal(localDemo) && DemoFeedCatalog.IsDemo(localDemo), "catalogul creează feedul demonstrativ local");
Check(localDemo.Articles.Count == 3 && localDemo.Articles[1].IsFavorite && localDemo.Articles[2].ReadLater, "feedul local include articole pentru testarea marcajelor");
foreach (var language in new[] { "ro-RO", "en-US", "es-ES", "fr-FR", "de-DE", "pt-BR", "hu-HU", "it-IT" })
{
    var online = DemoFeedCatalog.OnlineForLanguage(language);
    Check(online is not null && Uri.TryCreate(online.Url, UriKind.Absolute, out var onlineUri) && onlineUri.Scheme is "http" or "https", $"catalogul RSS include un feed online valid pentru {language}");
}
Check(DemoFeedCatalog.OnlineForLanguage("ro-RO")?.Url == "https://hotnews.ro/feed", "exemplul RSS românesc folosește endpointul HotNews care răspunde ca RSS");

var testFooter = ArticleSharing.BuildFooter("Conținut preluat prin Orizont RSS:", "Sursa articolului:", "https://example.com/stire", "Traducere automată realizată prin Google Translate.");
Check(testFooter.Contains("https://grifnas.github.io/OrizontRSS/"), "footerul de partajare conține linkul Orizont RSS");
Check(testFooter.Contains("Google Translate"), "footerul de partajare menționează serviciul de traducere");
Check(testFooter.Contains("https://example.com/stire"), "footerul de partajare include sursa articolului");
var attributedResponse = ArticleSharing.AppendFooter("Răspunsul AI despre articol", testFooter);
Check(attributedResponse.EndsWith(testFooter, StringComparison.Ordinal), "documentele AI distribuite păstrează footerul complet de atribuire");
Check(attributedResponse.Contains($"{Environment.NewLine}{Environment.NewLine}{Environment.NewLine}Conținut preluat prin Orizont RSS:"), "footerul de atribuire este separat vizibil de răspunsul AI");
Check(ArticleSharing.LimitForUri(attributedResponse, testFooter.Length + 30, testFooter).EndsWith(testFooter, StringComparison.Ordinal), "trunchierea răspunsului AI păstrează footerul complet");
var deepSeekFooter = ArticleSharing.BuildFooter("Conținut preluat prin Orizont RSS:", "Sursa articolului:", "https://example.com/stire", "Traducere automată realizată prin DeepSeek.");
var translatedAiResponse = ArticleSharing.AppendFooter("Traducerea articolului", deepSeekFooter);
Check(translatedAiResponse.Contains("Traducere automată realizată prin DeepSeek.") && translatedAiResponse.Contains("https://example.com/stire"), "distribuirea unei traduceri AI păstrează furnizorul și sursa originală");

var fullShared = ArticleSharing.BuildShareText("Titlu Test", "Textul articolului lung pentru verificare", "https://example.com/stire", "Traducere automată realizată prin Google Translate.", "Conținut preluat prin Orizont RSS:", "Sursa articolului:");
Check(fullShared.StartsWith("Titlu Test") && fullShared.Contains("Textul articolului lung") && fullShared.Contains("https://grifnas.github.io/OrizontRSS/"), "textul complet partajat conține titlul, corpul și footerul cu link");
var contextShared = ArticleSharing.BuildShareText(translatedContext, translatedNote, "Conținut preluat prin Orizont RSS:", "Sursa articolului:");
Check(contextShared.Contains("Translated article body") && contextShared.Contains("Traducere automată realizată prin DeepL în limba română.") && contextShared.Contains(exportArticle.Link), "copierea/partajarea pe baza contextului păstrează traducerea și proveniența");
var translatedFooter = ArticleSharing.BuildFooter(translatedContext, translatedNote, "Conținut preluat prin Orizont RSS:", "Sursa articolului:");
Check(ArticleSharing.LimitForUri(contextShared, translatedFooter.Length + 30, translatedFooter).EndsWith(translatedFooter, StringComparison.Ordinal), "trunchierea distribuției păstrează footerul complet cu furnizor și limbă");

var limitedShared = ArticleSharing.LimitForUri(fullShared, testFooter.Length + 30, testFooter);
Check(limitedShared.EndsWith(testFooter), "limitarea pentru URI protejează întotdeauna footerul");
const string shareBodyWithLineBreaks = "Linia unu\r\nLinia doi\nștire & link=ok";
var mailtoShare = ArticleSharing.CreateMailto("Titlu & știre", shareBodyWithLineBreaks);
var mailtoParts = mailtoShare.Split("&body=", 2, StringSplitOptions.None);
Check(mailtoParts.Length == 2 && mailtoParts[0].StartsWith("mailto:?subject=", StringComparison.Ordinal) &&
      !mailtoParts[0].Contains("Titlu & știre", StringComparison.Ordinal),
    "linkul de e-mail encodează separat subiectul cu diacritice și caractere rezervate URI");
Check(mailtoParts.Length == 2 && Uri.UnescapeDataString(mailtoParts[1]) == "Linia unu\r\nLinia doi\r\nștire & link=ok",
    "corpul mailto poate fi recuperat integral, cu rânduri și diacritice normalizate");
var whatsappShare = ArticleSharing.CreateWhatsApp(shareBodyWithLineBreaks);
var whatsappTextStart = whatsappShare.IndexOf("?text=", StringComparison.Ordinal);
Check(whatsappTextStart >= 0 && Uri.UnescapeDataString(whatsappShare[(whatsappTextStart + 6)..]) == "Linia unu\nLinia doi\nștire & link=ok",
    "linkul WhatsApp păstrează rândurile, diacriticele și ampersandul după decodare");
var longShared = ArticleSharing.BuildShareText("Titlu lung", new string('ș', 6000), "https://example.com/stire",
    "Traducere automată realizată prin DeepL în limba română.", "Conținut preluat prin Orizont RSS:", "Sursa articolului:");
var longFooter = ArticleSharing.BuildFooter("Conținut preluat prin Orizont RSS:", "Sursa articolului:",
    "https://example.com/stire", "Traducere automată realizată prin DeepL în limba română.");
var limitedEmailBody = ArticleSharing.LimitForUri(longShared, ArticleSharing.EmailBodyLimit, longFooter);
Check(limitedEmailBody.Length <= ArticleSharing.EmailBodyLimit && limitedEmailBody.EndsWith(longFooter, StringComparison.Ordinal),
    "corpul e-mailului pentru articol lung respectă limita și păstrează integral furnizorul și sursa");
var limitedWhatsAppBody = ArticleSharing.LimitForUri(longShared, ArticleSharing.WhatsAppBodyLimit, longFooter);
Check(limitedWhatsAppBody.Length <= ArticleSharing.WhatsAppBodyLimit && limitedWhatsAppBody.EndsWith(longFooter, StringComparison.Ordinal),
    "corpul WhatsApp pentru articol lung respectă limita și păstrează integral furnizorul și sursa");

RunRefreshMergeSmoke();
RunNewsBlurConvergenceSmoke();
RunReadableCleanupSmoke();
RunNativePathSmoke();
RunReadabilitySmoke();
await RunParallelRefreshSmokeAsync();
await RunFeedDiscoverySmokeAsync();
await RunUpdaterSmokeAsync();
await RunDeepSeekBalanceSmokeAsync();
CheckAiInstructionsFollowInterfaceLanguage();
CheckDeepLTargetLanguages();
CheckSoundThemes();
CheckPodcastSearchParsing();
await CheckYouTubeChannelSearchAsync();
await CheckYouTubePlaylistSearchAsync();
await CheckYouTubeVideoSearchAsync();
await CheckYouTubeDirectLinkAsync();
CheckYouTubeTranscriptParsing();
CheckYouTubePlaylistCandidate();
Check(FeedDiscoveryService.NormalizeYouTubePlaylistAddress("https://www.youtube.com/playlist?list=PLabc123&si=x") == "https://www.youtube.com/feeds/videos.xml?playlist_id=PLabc123"
    && FeedDiscoveryService.NormalizeYouTubePlaylistAddress("https://example.test/feed.xml") == "https://example.test/feed.xml",
    "adresa paginii de playlist devine feedul oficial, iar celelalte adrese rămân neschimbate");
Check(RssReader.IsVideoPlatformUrl("https://www.youtube.com/watch?v=abc") && RssReader.IsVideoPlatformUrl("https://youtu.be/abc") && !RssReader.IsVideoPlatformUrl("https://pod.example.test/youtube.com/a"),
    "paginile YouTube nu se descarcă pentru citire, iar alte pagini se descarcă normal");
await CheckYouTubeMediaDescription();
await RunPodcastEnclosureSmokeAsync();
await RunDownloadLimitSmokeAsync();
await RunAtomicSaveSmokeAsync();
await RunFeedRecoverySmokeAsync();
RunSensitiveTextSmoke();
CheckYouTubeVideoLinks();
RunFolderLocalizationSmoke();
Console.WriteLine($"Core smoke test passed: {checks} verificări, inclusiv actualizări sigure, articole, retenție, duplicate, backup și căutare.");

// Actualizarea RSS: articolele ieșite din flux rămân local; ștergerea după vechime aparține regulii de păstrare.
void RunRefreshMergeSmoke()
{
    var day = DateTimeOffset.Now;
    Article Item(string id, int ageDays, bool favorite = false, bool later = false, string? hash = null) =>
        new() { Id = id, Title = id, Content = "vechi", Published = day.AddDays(-ageDays), IsFavorite = favorite, ReadLater = later, NewsBlurStoryHash = hash };

    var favorite = Item("favorit-iesit", 1, favorite: true);
    favorite.Tags = ["important"];
    favorite.AiNotes = [new AiNote { Title = "Rezumat", Content = "notă" }];
    var plain = Item("obisnuit-iesit", 2);
    var stillThere = Item("inca-in-flux", 1);
    stillThere.IsRead = true;
    var fresh = Item("inca-in-flux", 1);
    fresh.Content = "conținut nou";
    var brandNew = Item("nou", 0);

    var merged = ArticleRefreshMerge.Merge([favorite, plain, stillThere], [fresh, brandNew], retentionCutoff: null);
    var byId = merged.Articles.ToDictionary(article => article.Id);
    Check(byId.ContainsKey("favorit-iesit"), "fără regulă de păstrare, favoritul ieșit din fluxul RSS rămâne local");
    Check(byId["favorit-iesit"].Tags.SequenceEqual(["important"]) && byId["favorit-iesit"].AiNotes.Count == 1, "favoritul păstrat își păstrează etichetele și notițele AI");
    Check(byId.ContainsKey("obisnuit-iesit"), "fără regulă de păstrare, articolul obișnuit ieșit din flux rămâne local");
    Check(merged.Articles.Count(article => article.Id == "inca-in-flux") == 1 && ReferenceEquals(byId["inca-in-flux"], fresh), "articolul încă în flux apare o singură dată, cu versiunea descărcată");
    Check(fresh.IsRead && fresh.Content == "conținut nou", "versiunea descărcată preia starea locală și păstrează conținutul nou");
    Check(merged.NewlyReceived == 1 && merged.IgnoredByRetention == 0 && merged.Articles.Count == 4, "numărătoarea articolelor noi nu include articolele păstrate");

    var cutoff = day.AddDays(-30);
    var recentFavorite = Item("favorit-recent", 3, favorite: true);
    var recentPlain = Item("obisnuit-recent", 5);
    var expiredPlain = Item("obisnuit-expirat", 60);
    var expiredLater = Item("mai-tarziu-expirat", 60, later: true);
    var expiredNewsBlur = Item("newsblur-expirat", 60, hash: "hash-1");
    var expiredStillListed = Item("expirat-in-flux", 60);
    var expiredDownloaded = Item("expirat-in-flux", 60);
    var withRetention = ArticleRefreshMerge.Merge(
        [recentFavorite, recentPlain, expiredPlain, expiredLater, expiredNewsBlur, expiredStillListed],
        [expiredDownloaded],
        cutoff);
    var keptIds = withRetention.Articles.Select(article => article.Id).ToHashSet();
    Check(keptIds.Contains("favorit-recent"), "cu regulă de păstrare, favoritul recent ieșit din flux rămâne local");
    Check(keptIds.Contains("obisnuit-recent"), "cu regulă de păstrare, articolul obișnuit din perioada de păstrare rămâne local");
    Check(!keptIds.Contains("obisnuit-expirat"), "articolul obișnuit expirat și ieșit din flux nu este readus");
    Check(keptIds.Contains("mai-tarziu-expirat"), "articolul Mai târziu expirat rămâne protejat");
    Check(keptIds.Contains("newsblur-expirat"), "articolul NewsBlur rămâne pentru sincronizarea pe mai multe calculatoare");
    Check(!keptIds.Contains("expirat-in-flux") && withRetention.IgnoredByRetention == 1, "articolul expirat încă publicat în flux este ignorat și numărat ca atare");
}

// Sincronizarea NewsBlur: aceeași schimbare pe ambele părți actualizează bazele, fără conflict și fără comenzi.
void RunNewsBlurConvergenceSmoke()
{
    static Article Synced(bool read = false, bool favorite = false, List<string>? tags = null) => new()
    {
        Id = "nb", IsRead = read, IsFavorite = favorite, Tags = tags ?? [],
        NewsBlurStoryHash = "hash", NewsBlurLastRead = read, NewsBlurLastLocalRead = read,
        NewsBlurLastStarred = favorite, NewsBlurLastLocalStarred = favorite, NewsBlurLastLocalSaved = favorite,
        NewsBlurLastTags = (tags ?? []).ToList(), NewsBlurLastLocalTags = (tags ?? []).ToList()
    };
    static NewsBlurStory Story(bool read, bool starred = false, List<string>? tags = null) =>
        new("hash", "Titlu", "https://example.test/a", null, read, starred, tags ?? [], string.Empty);
    static bool Saved(Article article) => article.IsFavorite;
    static void ApplySaved(Article article, bool saved) => article.IsFavorite = saved;

    // Citit pe telefon și pe calculator.
    var article = Synced();
    article.IsRead = true;
    var result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: true), Saved, ApplySaved);
    Check(result.ReadAction == NewsBlurReadSyncAction.AlreadyAligned && result.Conflicts == 0, "citit pe ambele părți nu raportează conflict");
    Check(article.NewsBlurLastRead == true && article.NewsBlurLastLocalRead == true, "citit pe ambele părți actualizează ambele baze");
    // Apoi necitit pe telefon: se preia, nu se retrimite citit.
    result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: false), Saved, ApplySaved);
    Check(result.ReadAction == NewsBlurReadSyncAction.ApplyRemote && !article.IsRead, "necititul ulterior de pe telefon este preluat local, nu anulat");

    // Favorit pe ambele părți.
    article = Synced();
    article.IsFavorite = true;
    result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: false, starred: true), Saved, ApplySaved);
    Check(result.Conflicts == 0 && !result.SendStar && !result.SendUnstar, "favoritul pe ambele părți nu raportează conflict și nu trimite comenzi");
    Check(article.NewsBlurLastStarred == true && article.NewsBlurLastLocalSaved == true, "favoritul pe ambele părți actualizează bazele");

    // Aceleași etichete pe ambele părți, cu diferență de majuscule.
    article = Synced(favorite: true);
    article.Tags = ["Tehnologie"];
    result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: false, starred: true, tags: ["tehnologie"]), Saved, ApplySaved);
    Check(result.Conflicts == 0 && !result.SendStarForTags, "aceleași etichete pe ambele părți nu raportează conflict");
    Check(NewsBlurArticleStateReconciler.SameTags(article.NewsBlurLastLocalTags, ["Tehnologie"]) && NewsBlurArticleStateReconciler.SameTags(article.NewsBlurLastTags, ["tehnologie"]), "etichetele convergente actualizează bazele");

    // Conflictele reale rămân neschimbate.
    article = Synced(favorite: true);
    article.Tags = ["local"];
    result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: false, starred: true, tags: ["remote"]), Saved, ApplySaved);
    Check(result.Conflicts == 1 && article.NewsBlurLastLocalTags!.Count == 0, "etichetele diferite pe ambele părți rămân conflict, cu bazele neschimbate");

    // Comportamente existente păstrate.
    article = Synced();
    article.IsRead = true;
    result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: false), Saved, ApplySaved);
    Check(result.ReadAction == NewsBlurReadSyncAction.SendRead && article.NewsBlurLastLocalRead == false, "citirea locală se trimite, iar baza se actualizează abia după confirmarea NewsBlur");
    article = Synced();
    result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: false, starred: true), Saved, ApplySaved);
    Check(article.IsFavorite && result.AppliedRemote == 1, "favoritul adăugat în NewsBlur este preluat local");
    article = Synced();
    article.Tags = ["nou"];
    result = NewsBlurArticleStateReconciler.Reconcile(article, Story(read: false), Saved, ApplySaved);
    Check(result.SkippedTags && !result.SendStarForTags, "etichetele unui articol nesalvat rămân amânate");
}

// Găsirea feedurilor: numai feeduri verificate, reguli pentru platforme, pagini-listă, adrese uzuale ca rezervă.
async Task RunFeedDiscoverySmokeAsync()
{
    static string Rss(string title, string firstId) =>
        $"<rss><channel><title>{title}</title><item><guid>{firstId}</guid><title>Articol</title><link>https://x.test/{firstId}</link><pubDate>Mon, 13 Oct 2026 08:00:00 GMT</pubDate></item><item><guid>{firstId}-2</guid><title>Al doilea</title></item></channel></rss>";
    static string Html(string head, string body = "") => $"<html><head>{head}</head><body>{body}</body></html>";
    var pages = new Dictionary<string, (string Type, string Body)>(StringComparer.OrdinalIgnoreCase)
    {
        ["https://stiri.test/"] = ("text/html", Html("<link rel=\"alternate\" type=\"application/rss+xml\" href=\"/feed\"><link rel=\"alternate\" type=\"application/rss+xml\" href=\"/comments/feed\">", "<a href=\"/feed/\">RSS</a><a href=\"/rss-mort\">rss</a>")),
        ["https://stiri.test/feed"] = ("application/rss+xml", Rss("Știri Test", "s1")),
        ["https://stiri.test/feed/"] = ("application/rss+xml", Rss("Știri Test", "s1")),
        ["https://stiri.test/comments/feed"] = ("application/rss+xml", Rss("Comentarii la Știri Test", "c1")),
        ["https://stiri.test/2026/10/articol"] = ("text/html", Html("<title>Articol</title>")),
        ["https://www.youtube.com/@canal"] = ("text/html", Html("", "<script>var d = {\"channelId\":\"UC1234567890123456789012\"};</script>")),
        ["https://www.youtube.com/feeds/videos.xml?channel_id=UC1234567890123456789012"] = ("application/atom+xml", "<feed xmlns=\"http://www.w3.org/2005/Atom\"><title>Canal</title><entry><id>v1</id><title>Video</title></entry></feed>"),
        ["https://www.reddit.com/r/Romania/"] = ("text/html", Html("<title>r/Romania</title>")),
        ["https://www.reddit.com/r/Romania/.rss"] = ("application/atom+xml", "<feed xmlns=\"http://www.w3.org/2005/Atom\"><title>r/Romania</title><entry><id>t1</id><title>Post</title></entry></feed>"),
        ["https://revista.test/"] = ("text/html", Html("", "<footer><a href=\"/despre-rss\">Fluxuri RSS</a></footer>")),
        ["https://revista.test/despre-rss"] = ("text/html", Html("", "<a href=\"https://revista.test/export/rss-stiri.xml\">Știri</a>")),
        ["https://revista.test/export/rss-stiri.xml"] = ("application/xml", Rss("Revista", "r1")),
        ["https://simplu.test/"] = ("text/html", Html("<title>Simplu</title>")),
        ["https://simplu.test/rss.xml"] = ("application/rss+xml", Rss("Simplu", "p1")),
        [$"{FeedDiscoveryService.TopicSearchEndpoint}?query=jazz%20live&count=20&locale=ro"] = ("application/json",
            "{\"results\":[{\"feedId\":\"feed/https://jazz.test/rss\",\"title\":\"Jazz Live\"},{\"feedId\":\"feed/https://mort.test/rss\",\"title\":\"Mort\"},{\"feedId\":\"feed/https://jazz2.test/feed\",\"title\":\"Jazz Doi\"},{\"feedId\":\"topic/jazz\"}]}"),
        ["https://jazz.test/rss"] = ("application/rss+xml", Rss("Titlu tehnic", "j1")),
        ["https://jazz2.test/feed"] = ("application/rss+xml", Rss("Jazz 2", "j2")),
        [$"{FeedDiscoveryService.TopicSearchEndpoint}?query=stiri.test&count=20&locale=ro"] = ("application/json",
            "{\"results\":[{\"feedId\":\"feed/https://stiri.test/feed\",\"title\":\"Știri Test din Feedly\"},{\"feedId\":\"feed/https://alt.test/rss\",\"title\":\"Alt site\"}]}"),
        ["https://alt.test/rss"] = ("application/rss+xml", Rss("Alt", "a1")),
    };
    var requested = new List<string>();
    var handler = new UpdateSmokeHttpHandler(request =>
    {
        var url = request.RequestUri!.AbsoluteUri;
        if (url.Contains("query=limitat", StringComparison.Ordinal)) return new HttpResponseMessage((HttpStatusCode)429) { RequestMessage = request };
        lock (requested) requested.Add(url);
        if (!pages.TryGetValue(url, out var page)) return new HttpResponseMessage(HttpStatusCode.NotFound) { RequestMessage = request };
        return new HttpResponseMessage(HttpStatusCode.OK) { RequestMessage = request, Content = new StringContent(page.Body, Encoding.UTF8, page.Type) };
    });
    var discovery = new FeedDiscoveryService(handler);

    var site = await discovery.DiscoverAsync("stiri.test");
    Check(site.Count == 2 && site[0].Url == "https://stiri.test/feed" && site[0].Name == "Știri Test" && site[0].ArticleCount == 2 && site[0].LatestArticle is not null, "feedul declarat apare primul, verificat, cu titlu, număr de articole și data ultimului articol");
    Check(site.All(feed => feed.IsVerified) && !site.Any(feed => feed.Url.Contains("rss-mort", StringComparison.Ordinal)), "în rezultat apar numai feedurile care funcționează");
    Check(site[1].IsComments && site[1].Url.EndsWith("/comments/feed", StringComparison.Ordinal), "feedul de comentarii este marcat și pus la final");
    Check(!site.Any(feed => feed.Url == "https://stiri.test/feed/"), "aceeași adresă cu bară finală nu apare de două ori");
    Check((await discovery.DiscoverAsync("https://stiri.test/feed")).Single().Url == "https://stiri.test/feed", "o adresă care este deja feed este recunoscută direct");
    Check((await discovery.DiscoverAsync("https://stiri.test/2026/10/articol")).Any(feed => feed.Url == "https://stiri.test/feed"), "adresa unui articol duce la feedul declarat pe pagina principală");
    Check((await discovery.DiscoverAsync("https://www.youtube.com/@canal")).Single().Url.EndsWith("channel_id=UC1234567890123456789012", StringComparison.Ordinal), "canalul YouTube produce feedul canalului");
    Check((await discovery.DiscoverAsync("https://www.reddit.com/r/Romania/")).Single().Url == "https://www.reddit.com/r/Romania/.rss", "subredditul produce feedul lui");
    Check((await discovery.DiscoverAsync("revista.test")).Single().Url == "https://revista.test/export/rss-stiri.xml", "pagina-listă de feeduri a site-ului este citită");
    Check((await discovery.DiscoverAsync("simplu.test")).Single().Url == "https://simplu.test/rss.xml", "adresele uzuale sunt încercate ca rezervă; numai cea funcțională apare în rezultat");
    Check(requested.Contains("https://simplu.test/feed"), "adresele uzuale nefuncționale au fost încercate, dar nu sunt afișate");
    var invalid = false;
    try { await discovery.DiscoverAsync("nu este adresa"); } catch (InvalidOperationException) { invalid = true; }
    Check(invalid, "o adresă nevalidă este respinsă cu un mesaj clar");

    var topic = await discovery.SearchTopicAsync("jazz live", "ro");
    Check(topic.Select(feed => feed.Name).SequenceEqual(["Jazz Live", "Jazz Doi"]), "căutarea după subiect întoarce feedurile verificate, în ordinea relevanței, cu titlurile din Feedly");
    Check(topic.All(feed => feed.IsVerified && feed.ArticleCount > 0) && !topic.Any(feed => feed.Url.Contains("mort.test", StringComparison.Ordinal)), "rezultatele nefuncționale ale căutării nu sunt afișate");
    var domain = await discovery.SearchTopicAsync("stiri.test", "ro");
    Check(domain.Count(feed => feed.Url == "https://stiri.test/feed") == 1 && domain.Any(feed => feed.Url == "https://alt.test/rss") && domain[0].Url == "https://stiri.test/feed", "un domeniu este căutat pe site și în Feedly, fără dubluri, cu feedul site-ului primul");
    var limited = string.Empty;
    try { await discovery.SearchTopicAsync("limitat", "ro"); } catch (InvalidOperationException exception) { limited = exception.Message; }
    Check(limited == UiText.Translate("Serviciul de căutare a limitat temporar cererile. Încearcă din nou mai târziu."), "limitarea cererilor de către serviciu este explicată");
    var empty = false;
    try { await discovery.SearchTopicAsync("  ", "ro"); } catch (InvalidOperationException) { empty = true; }
    Check(empty, "căutarea fără cuvinte-cheie cere un cuvânt");

    var allCategories = CititorRSS.Jaws.Services.Rss.TopicFeedSearchService.SearchCatalog(null, null).Count;
    var technology = CititorRSS.Jaws.Services.Rss.TopicFeedSearchService.SearchCatalog(null, "Tehnologie & IT");
    Check(allCategories > 0 && technology.Count > 0 && technology.Count < allCategories && technology.All(feed => feed.Category == "Tehnologie & IT"), "filtrul de categorii folosește cheia categoriei, independent de limba interfeței");
}

// Actualizare rapidă: descărcări paralele limitate și răspunsul „nimic nou” (HTTP 304).
async Task RunParallelRefreshSmokeAsync()
{
    var empty = new RssLoadResult(false, [], null, null);
    var feeds = Enumerable.Range(0, 12).Select(i => new Feed { Name = $"F{i}", Url = $"https://site{i % 3}.example.test/rss{i}" }).ToList();
    int running = 0, maxRunning = 0;
    var perHost = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
    var maxPerHost = 0;
    var watch = System.Diagnostics.Stopwatch.StartNew();
    var downloads = FeedDownloadScheduler.Start(feeds, async (feed, token) =>
    {
        var host = new Uri(feed.Url).Host;
        var now = Interlocked.Increment(ref running);
        var hostNow = perHost.AddOrUpdate(host, 1, (_, value) => value + 1);
        lock (perHost) { maxRunning = Math.Max(maxRunning, now); maxPerHost = Math.Max(maxPerHost, hostNow); }
        await Task.Delay(150, token);
        perHost.AddOrUpdate(host, 0, (_, value) => value - 1);
        Interlocked.Decrement(ref running);
        return empty;
    }, CancellationToken.None);
    var results = await Task.WhenAll(downloads);
    watch.Stop();
    Check(results.All(result => result.Error is null && result.Result is not null), "toate descărcările paralele se termină");
    Check(maxPerHost <= FeedDownloadScheduler.MaximumPerHost && maxRunning <= FeedDownloadScheduler.MaximumParallel, "descărcările respectă limita generală și limita pe site");
    Check(watch.ElapsedMilliseconds < 12 * 150, "descărcările paralele sunt mai rapide decât cele succesive");

    var order = new List<string>();
    var mixed = new List<Feed> { new() { Name = "lent", Url = "https://lent.example.test/rss" }, new() { Name = "rapid1", Url = "https://a.example.test/rss" }, new() { Name = "rapid2", Url = "https://b.example.test/rss" } };
    var mixedDownloads = FeedDownloadScheduler.Start(mixed, async (feed, token) =>
    {
        await Task.Delay(feed.Name == "lent" ? 600 : 30, token);
        if (feed.Name == "rapid2") throw new HttpRequestException("server indisponibil");
        return empty;
    }, CancellationToken.None);
    while (mixedDownloads.Count > 0)
    {
        var done = await Task.WhenAny(mixedDownloads);
        mixedDownloads.Remove(done);
        order.Add((await done).Feed.Name);
    }
    Check(order.Last() == "lent", "un feed lent nu blochează prelucrarea celorlalte");
    var failedDownload = (await FeedDownloadScheduler.Start([mixed[2]], async (_, _) => { await Task.Yield(); throw new HttpRequestException("x"); }, CancellationToken.None)[0]);
    Check(failedDownload.Error?.SourceException is HttpRequestException, "eroarea unei descărcări este păstrată pentru tratarea obișnuită");
    using var cancelled = new CancellationTokenSource();
    cancelled.Cancel();
    var cancelledDownload = await FeedDownloadScheduler.Start([mixed[1]], (_, _) => Task.FromResult(empty), cancelled.Token)[0];
    Check(cancelledDownload.Error?.SourceException is OperationCanceledException, "anularea oprește descărcările care nu au început");

    const string feedXml = "<rss><channel><item><guid>a1</guid><title>Primul</title><link>https://n.example.test/a1</link><description>Text</description></item></channel></rss>";
    var conditionalHeaders = new List<string>();
    var reader = new RssReader(new UpdateSmokeHttpHandler(request =>
    {
        conditionalHeaders.Add($"{request.Headers.IfNoneMatch}|{request.Headers.IfModifiedSince?.ToString("R")}");
        if (request.Headers.IfNoneMatch.Count > 0) return new HttpResponseMessage(HttpStatusCode.NotModified);
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(feedXml, Encoding.UTF8, "application/rss+xml") };
        response.Headers.ETag = new System.Net.Http.Headers.EntityTagHeaderValue("\"v1\"");
        response.Content.Headers.LastModified = new DateTimeOffset(2026, 10, 13, 8, 0, 0, TimeSpan.Zero);
        return response;
    }));
    var first = await reader.LoadIfChangedAsync("https://n.example.test/rss", null, null);
    Check(!first.NotModified && first.Articles.Count == 1 && first.ETag == "\"v1\"" && first.LastModified is not null, "prima descărcare citește articolele și reține versiunea serverului");
    Check(conditionalHeaders[0] == "|", "fără versiune reținută nu se trimit antete condiționate");
    var second = await reader.LoadIfChangedAsync("https://n.example.test/rss", first.ETag, first.LastModified);
    Check(second.NotModified && second.Articles.Count == 0 && second.ETag == first.ETag, "la „nimic nou” (304) fluxul nu este descărcat din nou");
    Check(conditionalHeaders[1].StartsWith("\"v1\"|", StringComparison.Ordinal) && conditionalHeaders[1].EndsWith("GMT", StringComparison.Ordinal), "versiunea reținută este trimisă serverului");
    Check((await reader.LoadAsync("https://n.example.test/rss")).Count == 1, "descărcarea obișnuită rămâne neschimbată");
}

// Textul integral: SmartReader alege articolul; paginile nerecunoscute folosesc extractorul existent.
void RunReadabilitySmoke()
{
    string[] paragraphs =
    [
        "Primăria a anunțat marți că lucrările de reabilitare a podului vor începe în noiembrie, după finalizarea licitației, iar traficul va fi deviat pe străzile paralele timp de trei luni.",
        "Potrivit proiectului, structura metalică va fi consolidată, iar trotuarele vor fi lărgite pentru a permite accesul persoanelor cu dizabilități, inclusiv al celor care folosesc fotolii rulante.",
        "Constructorul trebuie să respecte un calendar strict, cu penalități pentru fiecare zi de întârziere, a explicat directorul tehnic, care a adăugat că inspecțiile vor fi săptămânale.",
        "Locuitorii din zonă au cerut informații clare despre rutele ocolitoare și despre programul transportului public; formula afișată în stații va fi: timp < 30 de minute & frecvență mare."
    ];
    var page = "<html><head><title>Podul va fi reabilitat</title></head><body>" +
        "<nav><a href=\"/\">Acasă</a> <a href=\"/sport\">Sport</a> <a href=\"/meteo\">Meteo</a></nav>" +
        "<article><h1>Podul va fi reabilitat</h1>" + string.Concat(paragraphs.Select(p => $"<p>{System.Net.WebUtility.HtmlEncode(p)}</p>")) + "</article>" +
        "<aside><h3>Cele mai citite</h3><ul><li><a href=\"/a\">Alt titlu</a></li><li><a href=\"/b\">Încă un titlu</a></li></ul></aside>" +
        "<footer>Toate drepturile rezervate. Politica de cookie-uri.</footer></body></html>";
    var text = RssReader.ExtractReadableArticle("https://stiri.example.test/pod", page);
    Check(paragraphs.All(p => text.Contains(p, StringComparison.Ordinal)), "articolul extras conține toate paragrafele, inclusiv caracterele < și &");
    Check(!text.Contains("Meteo", StringComparison.Ordinal) && !text.Contains("Cele mai citite", StringComparison.Ordinal) && !text.Contains("drepturile rezervate", StringComparison.Ordinal), "meniul, lista laterală și subsolul nu intră în textul articolului");
    Check(text.Split('\n').Count(line => line.Trim().Length > 0) >= paragraphs.Length, "paragrafele rămân pe linii separate pentru navigarea cu cititorul de ecran");

    var linkList = "<html><body><ul>" + string.Concat(Enumerable.Range(1, 8).Select(i => $"<li><a href=\"/s{i}\">Știre {i}</a></li>")) + "</ul></body></html>";
    Check(RssReader.ExtractReadableArticle("https://stiri.example.test/", linkList) == RssReader.CleanReadableContent(linkList), "o pagină care nu este articol folosește extractorul existent");
    Check(RssReader.ExtractReadableArticle("https://stiri.example.test/", string.Empty) == string.Empty, "pagina goală produce text gol");

    // WebReader: articolul structurat de SmartReader, filtrat pentru afișare sigură.
    var structured = RssReader.ExtractReadableHtml("https://stiri.example.test/pod", page);
    Check(structured is not null && paragraphs.All(p => structured.Contains(System.Net.WebUtility.HtmlEncode(p), StringComparison.Ordinal)) && structured.Contains("<p>", StringComparison.Ordinal),
        "WebReader primește articolul structurat, cu toate paragrafele codificate corect");
    Check(structured is not null && !structured.Contains("Meteo", StringComparison.Ordinal) && !structured.Contains("Cele mai citite", StringComparison.Ordinal) && !structured.Contains("drepturile rezervate", StringComparison.Ordinal),
        "articolul structurat nu conține meniul, lista laterală sau subsolul paginii");
    Check(RssReader.ExtractReadableHtml("https://stiri.example.test/", linkList) is null && RssReader.ExtractReadableHtml("https://stiri.example.test/", string.Empty) is null,
        "o pagină care nu este articol nu produce variantă structurată, deci WebReader rămâne la paragrafe");

    var unsafeHtml = "<div><h1>Titlu</h1><h3>Subtitlu</h3><p onclick=\"x()\">Text <a href=\"/detalii\">detalii</a> și <a href=\"javascript:alert(1)\">rău</a></p>" +
        "<script>alert(1)</script><style>p{}</style><img src=\"x\" onerror=\"alert(1)\"><iframe src=\"https://ads.test\"></iframe>" +
        "<ul><li>Unu</li><li>Doi</li></ul><blockquote>Citat</blockquote></div>";
    var safe = ReaderHtmlSanitizer.Sanitize(unsafeHtml, "https://stiri.example.test/pod");
    Check(safe.Contains("<h2>Titlu</h2>", StringComparison.Ordinal) && safe.Contains("<h3>Subtitlu</h3>", StringComparison.Ordinal),
        "subtitlurile articolului rămân titluri, sub titlul paginii");
    Check(safe.Contains("<a href=\"https://stiri.example.test/detalii\">detalii</a>", StringComparison.Ordinal) && safe.Contains("rău", StringComparison.Ordinal) && !safe.Contains("javascript", StringComparison.OrdinalIgnoreCase),
        "linkurile relative devin adrese web complete, iar linkurile javascript rămân doar text");
    Check(!safe.Contains("script", StringComparison.OrdinalIgnoreCase) && !safe.Contains("onclick", StringComparison.OrdinalIgnoreCase) && !safe.Contains("onerror", StringComparison.OrdinalIgnoreCase)
        && !safe.Contains("<img", StringComparison.OrdinalIgnoreCase) && !safe.Contains("iframe", StringComparison.OrdinalIgnoreCase) && !safe.Contains("<style", StringComparison.OrdinalIgnoreCase),
        "filtrul elimină scripturile, stilurile, imaginile, cadrele și atributele de evenimente");
    Check(safe.Contains("<ul>", StringComparison.Ordinal) && safe.Contains("<li>Unu</li>", StringComparison.Ordinal) && safe.Contains("<blockquote>Citat</blockquote>", StringComparison.Ordinal),
        "listele și citatele rămân structurate pentru navigarea JAWS");
}

// eSpeak NG primește calea ca șir de 8 biți: rezolvarea nu întoarce niciodată o cale cu diacritice.
void RunNativePathSmoke()
{
    Check(EspeakVolume.FromSetting(100) == 200 && EspeakVolume.FromSetting(50) == 100 && EspeakVolume.FromSetting(0) == 0, "volumul aplicației acoperă întreaga gamă eSpeak NG (0–200)");
    Check(EspeakVolume.FromSetting(150) == 200 && EspeakVolume.FromSetting(-5) == 0, "volumul eSpeak NG rămâne în limitele motorului");
    Check(NativePath.ForAnsiNativeApi(@"C:\Program Files\Orizont RSS\SpeechEngines\eSpeakNG") == @"C:\Program Files\Orizont RSS\SpeechEngines\eSpeakNG", "calea ASCII este transmisă neschimbată");
    Check(NativePath.ForAnsiNativeApi(Path.Combine(Path.GetTempPath(), $"lipsește-{Guid.NewGuid():N}-ș")) is null, "o cale inexistentă cu diacritice nu este transmisă motorului");
    var folder = Path.Combine(Path.GetTempPath(), $"Orizont-test-Frișan-ț-{Guid.NewGuid():N}");
    Directory.CreateDirectory(folder);
    try
    {
        var resolved = NativePath.ForAnsiNativeApi(folder);
        Check(resolved is null || (NativePath.IsAscii(resolved) && Directory.Exists(resolved)), "calea cu ș/ț devine nume scurt ASCII existent sau este refuzată");
    }
    finally
    {
        Directory.Delete(folder);
    }
}

// Localizarea poziției și a folderului implicit; exportul OPML pune feedurile neorganizate la rădăcină.
// Rulează ultima, deoarece schimbă limba interfeței.
void RunFolderLocalizationSmoke()
{
    foreach (var culture in new[] { "en-US", "es-ES", "fr-FR", "de-DE", "pt-BR", "hu-HU", "it-IT" })
    {
        UiCulture.Apply(culture);
        Check(UiText.Translate("Toate folderele").Length > 3 && UiText.Translate("Neorganizate") != "Neorganizate", $"„Toate folderele” și „Neorganizate” sunt traduse complet în {culture}");
    }

    UiCulture.Apply("en-US");
    var positioned = new Article { Title = "Test", DisplayIndex = 3, DisplayTotal = 50 };
    Check(positioned.DisplayName.Contains("3 of 50", StringComparison.Ordinal) && !positioned.DisplayName.Contains(" din ", StringComparison.Ordinal), "poziția articolului se citește în limba interfeței");
    var unorganized = new Feed { Name = "Demo" };
    Check(unorganized.DisplayName.Contains("folder: Unorganized", StringComparison.Ordinal) && unorganized.VisualDetails.Contains("Unorganized", StringComparison.Ordinal), "folderul implicit este afișat tradus");
    Check(NewsBlurFolderMapping.DisplayName("Neorganizate") == "Unorganized" && NewsBlurFolderMapping.DisplayName(null) == "Unorganized" && NewsBlurFolderMapping.DisplayName("Tehnologie") == "Tehnologie", "numai folderul implicit este tradus la afișare");
    Check(unorganized.Folder == "Neorganizate" && NewsBlurFolderMapping.IsUnorganized(unorganized.Folder), "cheia internă a folderului implicit rămâne neschimbată");
    UiCulture.Apply("ro-RO");
    Check(new Feed { Name = "Demo" }.DisplayName.Contains("folder: Neorganizate", StringComparison.Ordinal), "în română folderul implicit rămâne Neorganizate");

    var body = OpmlExport.CreateBody([
        new Feed { Name = "B", Url = "https://b.example.test/rss", Folder = "Tehnologie" },
        new Feed { Name = "A", Url = "https://a.example.test/rss", Folder = "Neorganizate" },
        new Feed { Name = "C", Url = "https://c.example.test/rss", Folder = "tehnologie" }]);
    var groups = body.Elements("outline").Where(outline => outline.Attribute("xmlUrl") is null).ToList();
    var rootFeeds = body.Elements("outline").Where(outline => outline.Attribute("xmlUrl") is not null).ToList();
    Check(groups.Count == 1 && groups[0].Elements("outline").Count() == 2, "exportul OPML grupează feedurile pe foldere numite");
    Check(rootFeeds.Count == 1 && rootFeeds[0].Attribute("xmlUrl")!.Value == "https://a.example.test/rss", "feedurile neorganizate sunt exportate la rădăcina OPML");
    Check(!body.Descendants("outline").Any(outline => (string?)outline.Attribute("text") == "Neorganizate"), "exportul OPML nu mai creează folderul „Neorganizate”");
}

// Curățarea textului lizibil: elimină marcajele paginii, dar nu cuvintele obișnuite din articol.
void RunReadableCleanupSmoke()
{
    static string Clean(string html) => RssReader.CleanReadableContent($"<html><body><article>{html}</article></body></html>");
    static string Words(string text) => System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();

    // Marcaje de pagină care trebuie eliminate în continuare.
    foreach (var label in new[] { "Publicitate", "Advertisement", "Werbung", "Publicidad", "Publicité", "Publicidade", "Hirdetés", "Pubblicità" })
        Check(Words(Clean($"<p>Paragraf unu.</p><div class=\"ad\">{label}</div><p>Paragraf doi.</p>")) == "Paragraf unu. Paragraf doi.", $"eticheta de reclamă „{label}” pe linie proprie este eliminată");
    Check(Words(Clean("<p>Text înainte <span>PUBLICITATE</span> text după.</p>")) == "Text înainte text după.", "marcajul de reclamă cu majuscule din interiorul rândului este eliminat");
    foreach (var label in new[] { "Postați comentariul dvs.", "Leave a comment", "Kommentare", "Commentaires", "Hozzászólás írása" })
        Check(Words(Clean($"<p>Corp.</p><div>{label}</div><p>Final.</p>")) == "Corp. Final.", $"eticheta de comentarii „{label}” pe linie proprie este eliminată");
    Check(Words(Clean("<p>Corp.</p><a>Comments (12)</a>")) == "Corp.", "numărul de comentarii este eliminat");
    Check(Words(Clean("<p>Corp articol.</p><h2>Related articles</h2><ul><li>Alt articol</li></ul>")) == "Corp articol.", "blocul de articole înrudite de la final este tăiat");
    Check(Words(Clean("<p>Corp articol.</p><span>x</span><h2>Reader comments</h2><p>Primul comentariu</p>")) == "Corp articol. x", "comentariile cititorilor sunt tăiate și după un element inline");
    Check(Words(Clean("<p>Corp articol.</p><div id=\"opinions-total\">Total reader comments: <b>2</b></div><p>Recommended</p>")) == "Corp articol.", "antetul GSMArena „Total reader comments: N” taie comentariile și recomandările");
    Check(Words(Clean("<p>Corp articol.</p><p>These are the best offers from our affiliate partners</p><p>Ofertă</p>")) == "Corp articol.", "oferta afiliată de la final este tăiată");
    Check(Words(Clean("<p>Corp articol.</p><p>Add as a preferred source on Google</p><p>Meniu</p>")) == "Corp articol.", "îndemnul de sursă preferată Google este tăiat");
    Check(Words(Clean("<p>Corp articol.</p><div>O campanie editorială Exemplu</div><p>Politici</p>")) == "Corp articol.", "subsolul „O campanie editorială” este tăiat");
    Check(Words(Clean("<p>Corp articol.</p><div>1 / 5</div><p>Final.</p>")) == "Corp articol. Final.", "contorul de galerie este eliminat");
    Check(!Clean("<p>Corp.</p><p>googletag.cmd.push(function() { googletag.display('ad'); });</p>").Contains("googletag", StringComparison.Ordinal), "codul de reclamă rămas ca text este eliminat");

    // Fraze obișnuite care trebuie păstrate întocmai.
    foreach (var sentence in new[]
    {
        "La industria de la publicidad creció un 5% este año.",
        "Il ministro ha rifiutato ogni commento sulla vicenda.",
        "Der Kommentar des Ministers war deutlich.",
        "Laissez votre commentaire sur le site officiel.",
        "O comentário do presidente foi longo.",
        "A megjegyzés fontos volt.",
        "The advertising market grew this year.",
        "Primul paragraf. Articole înrudite cu tema au mai apărut. Al doilea paragraf important.",
        "Comentariile cititorilor au fost moderate ieri, iar discuția continuă.",
        "A fost doar o campanie editorială reușită, spune autorul, și urmează alta."
    })
        Check(Words(Clean($"<p>{sentence}</p>")) == sentence, $"fraza obișnuită rămâne intactă: {sentence}");
}

async Task RunUpdaterSmokeAsync()
{
    const string apiUrl = "https://api.github.test/repos/grifnas/OrizontRSS/releases/latest";
    const string version = "2.0.0";
    var installerName = $"OrizontSetup-{version}.exe";
    var installerUrl = $"https://github.com/grifnas/OrizontRSS/releases/download/v{version}/{installerName}";
    var checksumUrl = installerUrl + ".sha256";
    var releaseJson = BuildReleaseJson(version,
        ($"{installerName}.sha256", checksumUrl),
        ($"Orizont-RSS-{version}-win-x64.zip", $"https://github.com/grifnas/OrizontRSS/releases/download/v{version}/portable.zip"),
        (installerName, installerUrl));

    using (var client = CreateUpdateClient(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(releaseJson) }))
    {
        var update = await UpdateCheckerService.CheckForUpdatesAsync(client, apiUrl, "1.6.0");
        Check(update.Status == UpdateCheckStatus.UpdateAvailable && update.DownloadUrl == installerUrl && update.ChecksumDownloadUrl == checksumUrl,
            "updater selects exact installer and matching checksum when sidecar is listed first");
    }

    var orphanChecksum = BuildReleaseJson(version, ($"{installerName}.sha256", checksumUrl),
        ("portable.zip", "https://github.com/grifnas/OrizontRSS/releases/download/v2.0.0/portable.zip"));
    using (var client = CreateUpdateClient(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(orphanChecksum) }))
    {
        var update = await UpdateCheckerService.CheckForUpdatesAsync(client, apiUrl, "1.6.0");
        Check(update.Status == UpdateCheckStatus.Error && !update.HasUpdate, "missing installer is an explicit error, never an HTML download");
    }

    using (var client = CreateUpdateClient(_ => new HttpResponseMessage(HttpStatusCode.Forbidden) { ReasonPhrase = "Forbidden" }))
    {
        var update = await UpdateCheckerService.CheckForUpdatesAsync(client, apiUrl, "1.6.0");
        Check(update.Status == UpdateCheckStatus.Error && update.ErrorMessage.Contains("403", StringComparison.Ordinal),
            "HTTP check error is distinct from up to date");
    }

    using (var client = CreateUpdateClient(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(BuildReleaseJson("1.6.0")) }))
    {
        var update = await UpdateCheckerService.CheckForUpdatesAsync(client, apiUrl, "1.6.0");
        Check(update.Status == UpdateCheckStatus.UpToDate && !update.HasUpdate, "successful version comparison can report up to date");
    }

    var missingTagRelease = JsonSerializer.Serialize(new { tag_name = "", html_url = "https://github.com/grifnas/OrizontRSS/releases/tag/unknown" });
    using (var client = CreateUpdateClient(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(missingTagRelease) }))
    {
        var update = await UpdateCheckerService.CheckForUpdatesAsync(client, apiUrl, "1.6.0");
        Check(update.Status == UpdateCheckStatus.Error && !update.HasUpdate, "missing release version tag is not treated as up to date");
    }

    var peBytes = MakeSyntheticPe();
    var expectedHash = Convert.ToHexString(SHA256.HashData(peBytes));
    var updateInfo = new AppUpdateInfo { Status = UpdateCheckStatus.UpdateAvailable, DownloadUrl = installerUrl, ChecksumDownloadUrl = checksumUrl };
    var tempRoot = Path.Combine(Path.GetTempPath(), $"OrizontUpdateSmoke-{Guid.NewGuid():N}");
    Directory.CreateDirectory(tempRoot);
    try
    {
        using (var client = CreateUpdateClient(request => request.RequestUri!.AbsolutePath.EndsWith(".sha256", StringComparison.OrdinalIgnoreCase)
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent($"{expectedHash}  {installerName}\n") }
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(peBytes) }))
        {
            var prepared = await UpdateCheckerService.DownloadAndVerifyAsync(updateInfo, client, tempRoot);
            var preparedDirectory = Path.GetDirectoryName(prepared.InstallerPath)!;
            Check(File.Exists(prepared.InstallerPath) && (await File.ReadAllBytesAsync(prepared.InstallerPath)).SequenceEqual(peBytes),
                "synthetic installer passes SHA-256 and PE header checks");
            prepared.Dispose();
            Check(!Directory.Exists(preparedDirectory), "verified installer temp files are cleaned on disposal");
        }

        using (var client = CreateUpdateClient(request => request.RequestUri!.AbsolutePath.EndsWith(".sha256", StringComparison.OrdinalIgnoreCase)
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(new string('0', 64)) }
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(peBytes) }))
        {
            var rejected = await ThrowsUpdateAsync<InvalidDataException>(() => UpdateCheckerService.DownloadAndVerifyAsync(updateInfo, client, tempRoot));
            Check(rejected && !Directory.EnumerateDirectories(tempRoot).Any(), "checksum mismatch is rejected and cleaned up");
        }

        using (var client = CreateUpdateClient(request => request.RequestUri!.AbsolutePath.EndsWith(".sha256", StringComparison.OrdinalIgnoreCase)
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(expectedHash) }
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = CreateIncompleteContent(peBytes) }))
        {
            var rejected = await ThrowsUpdateAsync<InvalidDataException>(() => UpdateCheckerService.DownloadAndVerifyAsync(updateInfo, client, tempRoot));
            Check(rejected && !Directory.EnumerateDirectories(tempRoot).Any(), "incomplete installer download is rejected and cleaned up");
        }

        using (var client = CreateUpdateClient(request => request.RequestUri!.AbsolutePath.EndsWith(".sha256", StringComparison.OrdinalIgnoreCase)
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(expectedHash) }
            : new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)))
        {
            var rejected = await ThrowsUpdateAsync<HttpRequestException>(() => UpdateCheckerService.DownloadAndVerifyAsync(updateInfo, client, tempRoot));
            Check(rejected && !Directory.EnumerateDirectories(tempRoot).Any(), "installer HTTP error prevents staging");
        }
    }
    finally
    {
        if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
    }

    var order = new List<string>();
    var didClose = await SafeUpdateExitFlow.SaveThenStartAndCloseAsync(
        () => { order.Add("save"); return Task.CompletedTask; },
        () => { order.Add("start"); return true; },
        () => order.Add("close"));
    Check(didClose && order.SequenceEqual(new[] { "save", "start", "close" }), "updater saves, starts installer, then closes");

    var launchAfterSaveFailure = false;
    var closeAfterSaveFailure = false;
    var saveFailed = await ThrowsUpdateAsync<InvalidOperationException>(() => SafeUpdateExitFlow.SaveThenStartAndCloseAsync(
        () => Task.FromException(new InvalidOperationException("simulated save failure")),
        () => { launchAfterSaveFailure = true; return true; },
        () => closeAfterSaveFailure = true));
    Check(saveFailed && !launchAfterSaveFailure && !closeAfterSaveFailure, "save failure prevents update launch and app close");

    var closedAfterStartFailure = false;
    var started = await SafeUpdateExitFlow.SaveThenStartAndCloseAsync(() => Task.CompletedTask, () => false, () => closedAfterStartFailure = true);
    Check(!started && !closedAfterStartFailure, "failed installer launch keeps app open");
}

static string BuildReleaseJson(string version, params (string Name, string Url)[] assets) => JsonSerializer.Serialize(new
{
    tag_name = $"v{version}",
    html_url = $"https://github.com/grifnas/OrizontRSS/releases/tag/v{version}",
    body = "Synthetic release notes",
    assets = assets.Select(asset => new { name = asset.Name, browser_download_url = asset.Url })
});

static byte[] MakeSyntheticPe()
{
    var bytes = new byte[128];
    bytes[0] = (byte)'M'; bytes[1] = (byte)'Z';
    BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(0x3c, 4), 64);
    bytes[64] = (byte)'P'; bytes[65] = (byte)'E';
    return bytes;
}

static HttpClient CreateUpdateClient(Func<HttpRequestMessage, HttpResponseMessage> responder) => new(new UpdateSmokeHttpHandler(responder));

static HttpContent CreateIncompleteContent(byte[] bytes)
{
    var content = new ByteArrayContent(bytes);
    content.Headers.ContentLength = bytes.Length + 7;
    return content;
}

void CheckAiInstructionsFollowInterfaceLanguage()
{
    var romanian = CultureInfo.CurrentUICulture;
    try
    {
        CultureInfo.CurrentUICulture = new CultureInfo("en-US");
        var shown = AiInstructionsLocalization.ForDisplay(AppSettings.DefaultAiInstructions);
        Check(shown == "Answer in the interface language. Be clear, concise, and flag uncertainties.", "instrucțiunea implicită apare în limba interfeței când interfața este în engleză");
        Check(AiInstructionsLocalization.ForStorage(shown) == AppSettings.DefaultAiInstructions, "instrucțiunea afișată în engleză se salvează ca instrucțiunea implicită");
        Check(AiInstructionsLocalization.ForDisplay(AppSettings.DefaultAiInstructions.Replace("Fii", "Fii  ", StringComparison.Ordinal)) == AppSettings.DefaultAiInstructions.Replace("Fii", "Fii  ", StringComparison.Ordinal), "o instrucțiune personalizată nu este înlocuită");
    }
    finally { CultureInfo.CurrentUICulture = romanian; }
}

async Task RunPodcastEnclosureSmokeAsync()
{
    var rss = "<rss><channel><title>Podcast test</title>" +
        "<item><title>Episod</title><guid>g1</guid><link>https://pod.example.test/e1</link><enclosure url=\"https://pod.example.test/e1.mp3\" type=\"audio/mpeg\" length=\"1\" /></item>" +
        "<item><title>Ftp</title><guid>g2</guid><enclosure url=\"ftp://pod.example.test/e2.mp3\" type=\"audio/mpeg\" /></item>" +
        "<item><title>Fara audio</title><guid>g3</guid><description>Text</description></item>" +
        "</channel></rss>";
    var feed = await RssReader.ParseFeedAsync(new MemoryStream(Encoding.UTF8.GetBytes(rss)), CancellationToken.None);
    var episode = feed.Articles.Single(article => article.Title == "Episod");
    Check(episode.AudioUrl == "https://pod.example.test/e1.mp3", "un episod cu enclosure audio http(s) primește adresa fișierului");
    Check(feed.Articles.Single(article => article.Title == "Ftp").AudioUrl is null, "un enclosure care nu este http(s) este ignorat");
    Check(feed.Articles.Single(article => article.Title == "Fara audio").AudioUrl is null, "un articol fără enclosure nu are podcast");
}

void CheckPodcastSearchParsing()
{
    var json = "{\"resultCount\":3,\"results\":[" +
        "{\"collectionName\":\"Podcast A\",\"feedUrl\":\"https://pod.example.test/a.xml\"}," +
        "{\"collectionName\":\"Fără feed\"}," +
        "{\"collectionName\":\"Podcast A bis\",\"feedUrl\":\"https://pod.example.test/a.xml\"}," +
        "{\"collectionName\":\"Ftp\",\"feedUrl\":\"ftp://pod.example.test/b.xml\"}]}";
    var found = CititorRSS.Jaws.Services.Rss.PodcastSearchService.Parse(json);
    Check(found.Count == 1 && found[0].Name == "Podcast A" && found[0].Url == "https://pod.example.test/a.xml" && found[0].RequiresVerification,
        "căutarea de podcasturi păstrează doar feedurile http(s), fără dubluri, și cere verificare");
}

async Task CheckYouTubeChannelSearchAsync()
{
    const string html = "<script>var ytInitialData = {\"contents\":[{\"itemSectionRenderer\":{\"contents\":["
        + "{\"lockupViewModel\":{\"contentType\":\"LOCKUP_CONTENT_TYPE_CHANNEL\",\"contentId\":\"UC1234567890123456789012\",\"metadata\":{\"lockupMetadataViewModel\":{\"title\":{\"content\":\"Canal NASA\"}}}}},"
        + "{\"channelRenderer\":{\"channelId\":\"UC1234567890123456789012\",\"title\":{\"simpleText\":\"Canal duplicat\"}}},"
        + "{\"channelRenderer\":{\"channelId\":\"invalid\",\"title\":{\"simpleText\":\"Canal invalid\"}}},"
        + "{\"videoRenderer\":{\"title\":{\"simpleText\":\"Nu este un canal\"}}}]}}]};</script>";
    var parsed = CititorRSS.Jaws.Services.Rss.YouTubeChannelSearchService.ParseChannels(html);
    Check(parsed.Count == 1 && parsed[0].Name == "Canal NASA" && parsed[0].ChannelId == "UC1234567890123456789012",
        "căutarea YouTube citește canale din formatul actual și vechi, validează ID-urile și elimină duplicatele");
    Check(CititorRSS.Jaws.Services.Rss.YouTubeChannelSearchService.BuildFeedUrl(parsed[0].ChannelId)
        == "https://www.youtube.com/feeds/videos.xml?channel_id=UC1234567890123456789012"
        && CititorRSS.Jaws.Services.Rss.YouTubeChannelSearchService.BuildChannelUrl(parsed[0].ChannelId)
        == "https://www.youtube.com/channel/UC1234567890123456789012",
        "ID-ul canalului produce adresele RSS și pagina publică YouTube corecte");

    var searchHandler = new UpdateSmokeHttpHandler(request =>
    {
        Check(request.RequestUri!.AbsoluteUri.Contains("search_query=NASA", StringComparison.Ordinal)
            && request.RequestUri.AbsoluteUri.Contains("sp=EgIQAg%3D%3D", StringComparison.Ordinal)
            && request.RequestUri.AbsoluteUri.Contains("hl=en", StringComparison.Ordinal),
            "căutarea publică YouTube folosește termenul, filtrul de canale și limba interfeței");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(html, Encoding.UTF8, "text/html") };
    });
    var feedHandler = new UpdateSmokeHttpHandler(request => request.RequestUri!.AbsoluteUri.Contains("channel_id=UC1234567890123456789012", StringComparison.Ordinal)
        ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<feed xmlns=\"http://www.w3.org/2005/Atom\"><title>Feed tehnic</title><entry><id>video-1</id><title>Video nou</title><published>2026-10-28T12:00:00Z</published></entry></feed>", Encoding.UTF8, "application/atom+xml") }
        : new HttpResponseMessage(HttpStatusCode.NotFound));
    using var searchClient = new HttpClient(searchHandler);
    var reader = new RssReader(feedHandler);
    var found = await CititorRSS.Jaws.Services.Rss.YouTubeChannelSearchService.SearchAsync("NASA", "en", searchClient, reader);
    Check(found.Count == 1 && found[0].Name == "Canal NASA" && found[0].IsVerified && found[0].ArticleCount == 1
        && found[0].Url == "https://www.youtube.com/feeds/videos.xml?channel_id=UC1234567890123456789012"
        && found[0].WebPageUrl == "https://www.youtube.com/channel/UC1234567890123456789012",
        "căutarea afișează doar canale cu flux RSS verificat și păstrează numele canalului");

    var unavailableReader = new RssReader(new UpdateSmokeHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
    var retained = await CititorRSS.Jaws.Services.Rss.YouTubeChannelSearchService.SearchAsync("NASA", "en", searchClient, unavailableReader);
    Check(retained.Count == 1 && retained[0].Name == "Canal NASA" && !retained[0].IsVerified
        && retained[0].Url == "https://www.youtube.com/feeds/videos.xml?channel_id=UC1234567890123456789012"
        && retained[0].WebPageUrl == "https://www.youtube.com/channel/UC1234567890123456789012",
        "canalul găsit rămâne vizibil când RSS-ul este temporar indisponibil, dar este marcat neverificat");
}

async Task CheckYouTubePlaylistSearchAsync()
{
    const string html = "<script>var ytInitialData = {\"contents\":["
        + "{\"lockupViewModel\":{\"contentType\":\"LOCKUP_CONTENT_TYPE_PLAYLIST\",\"contentId\":\"PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU\",\"metadata\":{\"lockupMetadataViewModel\":{\"title\":{\"content\":\"NASA Moon Tunes Playlist\"}}}}},"
        + "{\"lockupViewModel\":{\"contentType\":\"LOCKUP_CONTENT_TYPE_VIDEO\",\"contentId\":\"video-identifier-123\",\"metadata\":{\"lockupMetadataViewModel\":{\"title\":{\"content\":\"Nu este playlist\"}}}}},"
        + "{\"playlistRenderer\":{\"playlistId\":\"PL1234567890abcdefghijk\",\"title\":{\"simpleText\":\"Playlist vechi\"}}},"
        + "{\"playlistRenderer\":{\"playlistId\":\"PL1234567890abcdefghijk\",\"title\":{\"simpleText\":\"Duplicat\"}}}]};</script>";
    var parsed = CititorRSS.Jaws.Services.Rss.YouTubePlaylistSearchService.ParsePlaylists(html);
    Check(parsed.Count == 2 && parsed[0].Name == "NASA Moon Tunes Playlist" && parsed[0].PlaylistId == "PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU"
        && parsed[1].Name == "Playlist vechi",
        "căutarea playlisturilor recunoaște formatul YouTube actual și vechi, ignoră videoclipuri și elimină duplicatele");
    Check(CititorRSS.Jaws.Services.Rss.YouTubePlaylistSearchService.BuildFeedUrl(parsed[0].PlaylistId)
        == "https://www.youtube.com/feeds/videos.xml?playlist_id=PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU"
        && CititorRSS.Jaws.Services.Rss.YouTubePlaylistSearchService.BuildPlaylistUrl(parsed[0].PlaylistId)
        == "https://www.youtube.com/playlist?list=PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU",
        "ID-ul playlistului produce adresele RSS și pagina publică YouTube corecte");

    var searchHandler = new UpdateSmokeHttpHandler(request =>
    {
        Check(request.RequestUri!.AbsoluteUri.Contains("search_query=NASA%20Moon%20Tunes", StringComparison.Ordinal)
            && request.RequestUri.AbsoluteUri.Contains("sp=EgIQAw%3D%3D", StringComparison.Ordinal)
            && request.RequestUri.AbsoluteUri.Contains("hl=en", StringComparison.Ordinal),
            "căutarea publică YouTube folosește termenul, filtrul de playlisturi și limba interfeței");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(html, Encoding.UTF8, "text/html") };
    });
    var feedHandler = new UpdateSmokeHttpHandler(request => request.RequestUri!.AbsoluteUri.Contains("playlist_id=PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU", StringComparison.Ordinal)
        ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<feed xmlns=\"http://www.w3.org/2005/Atom\"><title>Playlist NASA</title><entry><id>video-1</id><title>Melodie nouă</title><published>2026-10-28T12:00:00Z</published></entry></feed>", Encoding.UTF8, "application/atom+xml") }
        : new HttpResponseMessage(HttpStatusCode.NotFound));
    using var searchClient = new HttpClient(searchHandler);
    var reader = new RssReader(feedHandler);
    var found = await CititorRSS.Jaws.Services.Rss.YouTubePlaylistSearchService.SearchAsync("NASA Moon Tunes", "en", searchClient, reader);
    Check(found.Count == 2 && found[0].Name == "NASA Moon Tunes Playlist" && found[0].IsVerified && found[0].ArticleCount == 1
        && found[0].Url == "https://www.youtube.com/feeds/videos.xml?playlist_id=PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU"
        && found[0].WebPageUrl == "https://www.youtube.com/playlist?list=PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU"
        && found[1].Name == "Playlist vechi" && !found[1].IsVerified,
        "căutarea păstrează toate playlisturile găsite și marchează separat fluxurile RSS verificate");

    var unavailableReader = new RssReader(new UpdateSmokeHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound)));
    var retained = await CititorRSS.Jaws.Services.Rss.YouTubePlaylistSearchService.SearchAsync("NASA Moon Tunes", "en", searchClient, unavailableReader);
    Check(retained.Count == 2 && retained.All(playlist => !playlist.IsVerified)
        && retained[0].Name == "NASA Moon Tunes Playlist"
        && retained[0].Url == "https://www.youtube.com/feeds/videos.xml?playlist_id=PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU"
        && retained[0].WebPageUrl == "https://www.youtube.com/playlist?list=PLLF1zKBYTWwliOSsK1Wj5XeiZaH2fYpEU",
        "playlisturile găsite rămân vizibile când RSS-ul nu se verifică și nu sunt prezentate ca feeduri funcționale");
}

async Task CheckYouTubeVideoSearchAsync()
{
    const string html = "<script>var ytInitialData = {\"contents\":["
        + "{\"lockupViewModel\":{\"contentType\":\"LOCKUP_CONTENT_TYPE_VIDEO\",\"contentId\":\"B_7EUmCxcvE\",\"metadata\":{\"lockupMetadataViewModel\":{\"title\":{\"content\":\"NASA launch video\"},\"metadata\":{\"contentMetadataViewModel\":{\"metadataRows\":[{\"metadataParts\":[{\"text\":{\"content\":\"NASA\"}}]}]}}}}}},"
        + "{\"lockupViewModel\":{\"contentType\":\"LOCKUP_CONTENT_TYPE_VIDEO\",\"contentId\":\"B_7EUmCxcvE\",\"metadata\":{\"lockupMetadataViewModel\":{\"title\":{\"content\":\"Duplicate\"}}}}},"
        + "{\"videoRenderer\":{\"videoId\":\"abcDEF12345\",\"title\":{\"runs\":[{\"text\":\"ESA update\"}]},\"ownerText\":{\"runs\":[{\"text\":\"ESA\"}]}}},"
        + "{\"videoRenderer\":{\"videoId\":\"bad-id\",\"title\":{\"simpleText\":\"Invalid ID\"}}},"
        + "{\"playlistRenderer\":{\"playlistId\":\"PL1234567890abcdefghijk\",\"title\":{\"simpleText\":\"Not a video\"}}}]};</script>";
    var parsed = CititorRSS.Jaws.Services.Rss.YouTubeVideoSearchService.ParseVideos(html);
    Check(parsed.Count == 2 && parsed[0].Title == "NASA launch video" && parsed[0].ChannelName == "NASA"
        && parsed[1].Title == "ESA update" && parsed[1].ChannelName == "ESA",
        "căutarea video recunoaște formatele YouTube actual și vechi, validează ID-urile și elimină duplicatele");
    Check(parsed[0].Url == "https://www.youtube.com/watch?v=B_7EUmCxcvE"
        && parsed[0].Name == "NASA launch video"
        && parsed[0].Status.Contains("NASA", StringComparison.Ordinal)
        && parsed[0].DisplayName.Contains("NASA launch video", StringComparison.Ordinal)
        && parsed[0].DisplayName.Contains("NASA", StringComparison.Ordinal),
        "rezultatul video păstrează URL-ul de redare și afișează titlul cu canalul");

    var searchHandler = new UpdateSmokeHttpHandler(request =>
    {
        Check(request.RequestUri!.AbsoluteUri.Contains("search_query=NASA%20launch", StringComparison.Ordinal)
            && request.RequestUri.AbsoluteUri.Contains("sp=EgIQAQ%3D%3D", StringComparison.Ordinal)
            && request.RequestUri.AbsoluteUri.Contains("hl=en", StringComparison.Ordinal),
            "căutarea publică YouTube folosește termenul, filtrul video și limba interfeței");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(html, Encoding.UTF8, "text/html") };
    });
    using var searchClient = new HttpClient(searchHandler);
    var found = await CititorRSS.Jaws.Services.Rss.YouTubeVideoSearchService.SearchAsync("NASA launch", "en", searchClient);
    Check(found.Count == 2 && found[0].VideoId == "B_7EUmCxcvE" && found[1].Url == "https://www.youtube.com/watch?v=abcDEF12345",
        "căutarea returnează rezultate video navigabile, fără a le prezenta drept feeduri RSS");

    var pagedHtml = html.Replace("]};</script>", ",{\"continuationItemRenderer\":{\"continuationEndpoint\":{\"continuationCommand\":{\"token\":\"TOKEN123\"}}}}]};</script>", StringComparison.Ordinal);
    var firstPage = CititorRSS.Jaws.Services.Rss.YouTubeVideoSearchService.ParsePage(pagedHtml);
    Check(firstPage.Videos.Count == 2 && firstPage.ContinuationToken == "TOKEN123"
        && CititorRSS.Jaws.Services.Rss.YouTubeVideoSearchService.ParsePage(html).ContinuationToken.Length == 0,
        "prima pagină de rezultate video păstrează jetonul pentru pagina următoare, iar lipsa lui este recunoscută");

    const string continuationJson = "{\"onResponseReceivedCommands\":[{\"appendContinuationItemsAction\":{\"continuationItems\":["
        + "{\"itemSectionRenderer\":{\"contents\":[{\"videoRenderer\":{\"videoId\":\"zzzzzzzzzzz\",\"title\":{\"simpleText\":\"Next page video\"}}}]}},"
        + "{\"continuationItemRenderer\":{\"continuationEndpoint\":{\"continuationCommand\":{\"token\":\"TOKEN456\"}}}}]}}]}";
    var nextPage = CititorRSS.Jaws.Services.Rss.YouTubeVideoSearchService.ParseContinuationJson(continuationJson);
    Check(nextPage.Videos.Count == 1 && nextPage.Videos[0].VideoId == "zzzzzzzzzzz" && nextPage.ContinuationToken == "TOKEN456",
        "pagina următoare de rezultate video este citită din răspunsul de continuare, cu noul jeton");

    var continuationHandler = new UpdateSmokeHttpHandler(request =>
    {
        Check(request.Method == HttpMethod.Post
            && request.RequestUri!.AbsoluteUri.Contains("/youtubei/v1/search", StringComparison.Ordinal),
            "pagina următoare de rezultate video se cere cu jetonul de continuare, nu cu o nouă căutare");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(continuationJson, Encoding.UTF8, "application/json") };
    });
    using var continuationClient = new HttpClient(continuationHandler);
    var more = await CititorRSS.Jaws.Services.Rss.YouTubeVideoSearchService.SearchPageAsync("NASA launch", "en", "TOKEN123", continuationClient);
    Check(more.Videos.Count == 1 && more.ContinuationToken == "TOKEN456",
        "cererea paginii următoare returnează videoclipurile noi și jetonul următor");

    var titleHandler = new UpdateSmokeHttpHandler(request =>
    {
        Check(request.RequestUri!.AbsoluteUri.Contains("youtube.com/oembed?url=", StringComparison.Ordinal)
            && request.RequestUri.AbsoluteUri.Contains("format=json", StringComparison.Ordinal),
            "titlul unui videoclip introdus prin URL se cere prin metadatele publice YouTube, fără API key");
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"title\":\"NASA &amp; ESA launch\"}", Encoding.UTF8, "application/json")
        };
    });
    using var titleClient = new HttpClient(titleHandler);
    var directVideoTitle = await CititorRSS.Jaws.Services.Rss.YouTubeVideoSearchService.GetVideoTitleAsync("B_7EUmCxcvE", titleClient);
    Check(directVideoTitle == "NASA & ESA launch",
        "URL-ul direct al videoclipului afișează titlul public decodat în locul titlului generic");
}

void CheckYouTubeTranscriptParsing()
{
    const string html = "ytInitialPlayerResponse = {\"captions\":{\"playerCaptionsTracklistRenderer\":{\"captionTracks\":["
        + "{\"languageCode\":\"en\",\"name\":{\"simpleText\":\"English\"},\"baseUrl\":\"https://www.youtube.com/api/timedtext?v=test&lang=en\",\"kind\":\"asr\"},"
        + "{\"languageCode\":\"ro\",\"name\":{\"simpleText\":\"Română\"},\"baseUrl\":\"https://www.youtube.com/api/timedtext?v=test&lang=ro\"}]}}};";
    var tracks = CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ParseTracks(html);
    Check(tracks.Count == 2 && tracks[0].LanguageCode == "ro" && !tracks[0].IsAutoGenerated
        && tracks[1].LanguageCode == "en" && tracks[1].IsAutoGenerated,
        "transcriptul YouTube sortează subtitrările manuale înaintea celor generate automat");

    const string xml = "<transcript><text start=\"0.75\">Salut &amp; bun venit</text><text start=\"61.2\">Al doilea rând</text></transcript>";
    var withTimestamps = CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ParseTranscriptXml(xml, includeTimestamps: true);
    var withoutTimestamps = CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ParseTranscriptXml(xml, includeTimestamps: false);
    Check(withTimestamps.Contains("[00:00] Salut & bun venit", StringComparison.Ordinal)
        && withTimestamps.Contains("[01:01] Al doilea rând", StringComparison.Ordinal)
        && !withoutTimestamps.Contains("[00:", StringComparison.Ordinal)
        && withoutTimestamps.Contains("Salut & bun venit", StringComparison.Ordinal),
        "parserul transcriptului decodifică entitățile și include opțional marcajele temporale");

    var emptyRejected = false;
    try { CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ParseTranscriptXml("<transcript />", includeTimestamps: false); }
    catch (InvalidOperationException) { emptyRejected = true; }
    Check(emptyRejected, "un transcript gol este raportat ca indisponibil, nu este afișat drept rezultat valid");

    const string srv3 = "<timedtext format=\"3\"><body><p t=\"750\" d=\"2000\"><s>Salut </s><s>&amp;amp; bun venit</s></p><p t=\"61200\" d=\"1500\">Al doilea r\u00e2nd</p></body></timedtext>";
    var srv3Text = CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ParseTranscriptXml(srv3, includeTimestamps: true);
    Check(srv3Text.Contains("[00:00] Salut & bun venit", StringComparison.Ordinal)
        && srv3Text.Contains("[01:01] Al doilea r\u00e2nd", StringComparison.Ordinal),
        "parserul transcriptului citește și formatul srv3 (<p t=\"ms\">), cu entități codificate dublu");

    var cleanedName = CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ResolveLanguageName("!!", "Rom\u00e2n\u0103 - ro.abc123= (auto-generated) [x]");
    var derivedName = CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ResolveLanguageName("en", "English - en=1");
    Check(cleanedName == "Rom\u00e2n\u0103" && derivedName.Length > 0 && derivedName.All(char.IsLetter),
        "numele limbii transcriptului păstrează doar numele limbii, fără coduri sau semne tehnice");

    var blankRejected = false;
    try { CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ParseTranscriptXml("", includeTimestamps: false); }
    catch (InvalidOperationException) { blankRejected = true; }
    Check(blankRejected, "un răspuns gol de la YouTube este raportat ca transcript indisponibil");

    var apiTracks = CititorRSS.Jaws.Services.Rss.YouTubeTranscriptService.ParseTracksFromJson(
        "{\"captions\":{\"playerCaptionsTracklistRenderer\":{\"captionTracks\":[{\"languageCode\":\"ro\",\"name\":{\"runs\":[{\"text\":\"Rom\u00e2n\u0103\"}]},\"baseUrl\":\"https://www.youtube.com/api/timedtext?v=test&lang=ro\"}]}}}");
    Check(apiTracks.Count == 1 && apiTracks[0].LanguageCode == "ro" && apiTracks[0].LanguageName.Length > 0 && apiTracks[0].LanguageName.All(char.IsLetter),
        "răspunsul Innertube este citit direct din JSON, inclusiv numele limbii în formatul „runs”, redus la numele limbii");
}

void CheckYouTubePlaylistCandidate()
{
    var discovery = typeof(RssReader).Assembly.GetType("CititorRSS.Jaws.FeedDiscoveryService", true)!;
    var method = discovery.GetMethod("AddPlatformCandidates", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
    var candidateList = Activator.CreateInstance(method.GetParameters()[3].ParameterType)!;
    method.Invoke(null, [new Uri("https://www.youtube.com/playlist?list=PLOU2XLYxmsIJGErt5rrCqaSGTMyyqNt2H"), "", "", candidateList]);
    var list = (System.Collections.IList)candidateList;
    var url = list.Count == 1 ? (string)list[0]!.GetType().GetProperty("Url")!.GetValue(list[0])! : "";
    Check(url == "https://www.youtube.com/feeds/videos.xml?playlist_id=PLOU2XLYxmsIJGErt5rrCqaSGTMyyqNt2H",
        "adresa unui playlist YouTube se transformă în feedul oficial al playlistului");
}

async Task CheckYouTubeMediaDescription()
{
    var atom = "<feed xmlns=\"http://www.w3.org/2005/Atom\" xmlns:media=\"http://search.yahoo.com/mrss/\">" +
        "<title>Canal test</title><entry><id>yt:video:abc</id><title>Video</title>" +
        "<link rel=\"alternate\" href=\"https://www.youtube.com/watch?v=abc\"/>" +
        "<published>2026-10-29T01:00:00+00:00</published><media:group><media:title>Video</media:title>" +
        "<media:description>Prima linie.\nA doua linie cu &amp; semn.</media:description></media:group></entry></feed>";
    var feed = await RssReader.ParseFeedAsync(new MemoryStream(Encoding.UTF8.GetBytes(atom)), CancellationToken.None);
    var content = feed.Articles.Single().Content;
    Check(content.Contains("Prima linie.") && content.Contains("A doua linie cu & semn."),
        "descrierea videoclipului YouTube din media:group ajunge în articol");
}

void CheckSoundThemes()
{
    Check(new AppSettings().SoundTheme == SoundThemeIds.Orizont, "tema sonoră implicită este Orizont; temele existente salvate de utilizator rămân neschimbate");
    Check(SoundThemeIds.Normalize("bells") == SoundThemeIds.Bells && SoundThemeIds.Normalize("necunoscută") == SoundThemeIds.Windows && SoundThemeIds.Normalize(null) == SoundThemeIds.Windows,
        "o temă sonoră necunoscută revine la sunetele Windows");
    Check(SoundAlertService.SoundPath(SoundThemeIds.Windows, SoundEvent.NewArticles) is null, "tema Windows folosește sunetele sistemului, fără fișiere");

    var root = new DirectoryInfo(AppContext.BaseDirectory);
    while (root is not null && !File.Exists(Path.Combine(root.FullName, "CititorRSS.Jaws.csproj"))) root = root.Parent;
    Check(root is not null, "testul găsește folderul sursă al aplicației");
    var problems = new List<string>();
    foreach (var theme in SoundThemeIds.All.Where(theme => theme != SoundThemeIds.Windows))
        foreach (var soundEvent in Enum.GetValues<SoundEvent>())
        {
            var file = Path.Combine(root!.FullName, "Assets", "Sounds", "themes", theme.ToLowerInvariant(), SoundAlertService.FileName(soundEvent) + ".wav");
            if (!File.Exists(file)) { problems.Add($"{theme}/{soundEvent}: lipsește"); continue; }
            var bytes = File.ReadAllBytes(file);
            var valid = bytes.Length > 44 && Encoding.ASCII.GetString(bytes, 0, 4) == "RIFF" && Encoding.ASCII.GetString(bytes, 8, 4) == "WAVE"
                && BitConverter.ToInt16(bytes, 20) == 1 && BitConverter.ToInt16(bytes, 34) == 16;
            var seconds = (bytes.Length - 44) / 2.0 / BitConverter.ToInt32(bytes, 24) / BitConverter.ToInt16(bytes, 22);
            if (!valid) problems.Add($"{theme}/{soundEvent}: nu este WAV PCM 16 biți");
            else if (seconds < 0.01 || seconds > 1.5) problems.Add($"{theme}/{soundEvent}: durată {seconds:F2} s");
        }
    Check(problems.Count == 0, "fiecare temă sonoră are toate cele zece sunete, WAV PCM 16 biți, de cel mult 1,5 secunde" + (problems.Count > 0 ? ": " + string.Join("; ", problems) : string.Empty));
}

void CheckDeepLTargetLanguages()
{
    var romanian = CultureInfo.CurrentUICulture;
    try
    {
        CultureInfo.CurrentUICulture = new CultureInfo("hu-HU");
        Check(DeepLConnection.ResolveTargetLanguage("ui") == "HU", "DeepL folosește limba interfeței maghiare când alegerea este „ui”");
        Check(DeepLConnection.ResolveTargetLanguage(null) == "HU", "lipsa unei alegeri pentru DeepL folosește limba interfeței");
        CultureInfo.CurrentUICulture = new CultureInfo("it-IT");
        Check(DeepLConnection.ResolveTargetLanguage("ui") == "IT", "DeepL folosește limba interfeței italiene când alegerea este „ui”");
        Check(DeepLConnection.ResolveTargetLanguage("de") == "DE" && DeepLConnection.ResolveTargetLanguage("pt-br") == "PT-BR", "o limbă aleasă explicit pentru DeepL are prioritate față de interfață");
        Check(DeepLConnection.NormalizeTargetPreference("fr") == "FR" && DeepLConnection.NormalizeTargetPreference("xx-invalid") == "ui", "o valoare necunoscută pentru DeepL revine la limba interfeței");
    }
    finally { CultureInfo.CurrentUICulture = romanian; }
}

async Task RunDeepSeekBalanceSmokeAsync()
{
    HttpRequestMessage? seen = null;
    var client = new HttpClient(new UpdateSmokeHttpHandler(request =>
    {
        seen = request;
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"is_available\":true,\"balance_infos\":[{\"currency\":\"USD\",\"total_balance\":\"12.50\",\"granted_balance\":\"0.00\",\"topped_up_balance\":\"12.50\"}]}", Encoding.UTF8, "application/json")
        };
    }));
    var balance = await new DeepSeekConnection(client).GetBalanceAsync("synthetic-key");
    Check(balance.IsAvailable && balance.Balances.Count == 1 && balance.Balances[0].Currency == "USD" && balance.Balances[0].TotalBalance == "12.50",
        "soldul DeepSeek păstrează moneda și suma exact cum le returnează API-ul");
    Check(seen?.RequestUri?.AbsoluteUri == "https://api.deepseek.com/user/balance" && seen.Method == HttpMethod.Get && seen.Headers.Authorization?.Parameter == "synthetic-key",
        "soldul DeepSeek folosește GET /user/balance cu cheia în antet");

    var failing = new DeepSeekConnection(new HttpClient(new UpdateSmokeHttpHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent("refused synthetic-key") })));
    var message = "";
    try { await failing.GetBalanceAsync("synthetic-key"); }
    catch (InvalidOperationException exception) { message = exception.Message; }
    Check(message.Length > 0 && !message.Contains("synthetic-key", StringComparison.Ordinal), "eroarea soldului DeepSeek nu afișează cheia API");
}

void CheckYouTubeVideoLinks()
{
    Check(YouTubeCommon.TryGetVideoId("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=42s", out var watchId) && watchId == "dQw4w9WgXcQ", "adresa watch este recunoscută cu parametri suplimentari");
    Check(YouTubeCommon.TryGetVideoId("https://youtu.be/dQw4w9WgXcQ?t=42", out var shortId) && shortId == "dQw4w9WgXcQ", "adresa youtu.be este recunoscută");
    Check(YouTubeCommon.TryGetVideoId("https://www.youtube.com/shorts/dQw4w9WgXcQ", out var shortsId) && shortsId == "dQw4w9WgXcQ", "adresa shorts este recunoscută");
    Check(YouTubeCommon.TryGetVideoId("https://www.youtube.com/embed/dQw4w9WgXcQ", out var embedId) && embedId == "dQw4w9WgXcQ", "adresa embed este recunoscută");
    Check(!YouTubeCommon.TryGetVideoId("https://www.youtube.com/channel/UCuAXFkgsw1L7xaCfnd5JJOw", out _), "adresa de canal nu este tratată ca videoclip");
    Check(!YouTubeCommon.TryGetVideoId("https://example.com/watch?v=dQw4w9WgXcQ", out _), "alt site cu același parametru nu este tratat ca videoclip");
    Check(!YouTubeCommon.TryGetVideoId("https://www.youtube.com/watch?v=scurt", out _), "identificator invalid este respins");
    Check(!YouTubeCommon.TryGetVideoId(null, out _), "adresa lipsă este respinsă");
    Check(YouTubeChannelVideosService.TryGetChannelId("https://www.youtube.com/feeds/videos.xml?channel_id=UCuAXFkgsw1L7xaCfnd5JJOw", out var channelId) && channelId == "UCuAXFkgsw1L7xaCfnd5JJOw", "feedul unui canal YouTube dă identificatorul canalului");
    Check(!YouTubeChannelVideosService.TryGetChannelId("https://www.youtube.com/feeds/videos.xml?playlist_id=PLabcdefghij", out _), "feedul unui playlist nu este tratat ca un canal");
    Check(!YouTubeChannelVideosService.TryGetChannelId("https://example.com/feeds/videos.xml?channel_id=UCuAXFkgsw1L7xaCfnd5JJOw", out _), "alt site nu este tratat ca un canal YouTube");
    Check(AppSettings.DefaultTranscriptFolder.EndsWith(Path.Combine("Orizont RSS", "Transcripts"), StringComparison.OrdinalIgnoreCase), "transcripturile se salvează în Orizont RSS\\Transcripturi");
}

async Task RunAtomicSaveSmokeAsync()
{
    var folder = Path.Combine(Path.GetTempPath(), "orizont-atomic-" + Guid.NewGuid().ToString("N"));
    var path = Path.Combine(folder, "settings.json");
    try
    {
        var save = typeof(FeedStore).GetMethod("SaveJsonAsync", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .MakeGenericMethod(typeof(AppSettings));
        var store = new FeedStore();
        await (Task)save.Invoke(store, new object[] { path, new AppSettings { UiLanguage = "ro-RO" } })!;
        Check(File.Exists(path) && !File.Exists(path + ".bak"), "prima salvare nu creează copie de rezervă");
        await (Task)save.Invoke(store, new object[] { path, new AppSettings { UiLanguage = "en-US" } })!;
        Check(File.ReadAllText(path).Contains("en-US", StringComparison.Ordinal), "a doua salvare scrie noua stare");
        Check(File.ReadAllText(path + ".bak").Contains("ro-RO", StringComparison.Ordinal), "starea anterioară rămâne în copia .bak");
        Check(Directory.GetFiles(folder, "*.tmp").Length == 0, "după salvare nu rămân fișiere temporare");

        var stale = Path.Combine(folder, ".feeds.json.vechi.tmp");
        var recent = Path.Combine(folder, ".settings.json.nou.tmp");
        var unrelated = Path.Combine(folder, "altceva.tmp");
        foreach (var file in new[] { stale, recent, unrelated }) File.WriteAllText(file, "x");
        File.SetLastWriteTimeUtc(stale, DateTime.UtcNow.AddDays(-3));
        File.SetLastWriteTimeUtc(unrelated, DateTime.UtcNow.AddDays(-3));
        Check(FeedStore.DeleteStaleTemporaryFiles(folder, DateTime.UtcNow) == 1 && !File.Exists(stale), "fișierul temporar vechi de salvare este șters la pornire");
        Check(File.Exists(recent), "un fișier temporar recent de salvare nu este atins");
        Check(File.Exists(unrelated) && File.Exists(path) && File.Exists(path + ".bak"), "curățarea nu atinge alte fișiere, datele sau copia .bak");

        Check(ArticleReaderWindow.IsExternalLinkAllowed("https://example.test/a") && ArticleReaderWindow.IsExternalLinkAllowed("mailto:a@example.test"),
            "Cititorul deschide linkurile web și de e-mail");
        Check(!ArticleReaderWindow.IsExternalLinkAllowed("file:///C:/Windows/System32/calc.exe") &&
              !ArticleReaderWindow.IsExternalLinkAllowed(@"\\server\share\x.exe") &&
              !ArticleReaderWindow.IsExternalLinkAllowed("ms-settings:privacy") &&
              !ArticleReaderWindow.IsExternalLinkAllowed("javascript:alert(1)"),
            "Cititorul refuză fișierele locale, căile de rețea și protocoalele de aplicații");

        var logFolder = Path.Combine(folder, "jurnal");
        var logPath = Path.Combine(logFolder, CititorRSS.Jaws.Services.RuntimeLog.FileName);
        CititorRSS.Jaws.Services.RuntimeLog.Write("înainte de pornire");
        Check(!Directory.Exists(logFolder), "jurnalul de funcționare nu scrie nimic înainte de pornire");
        try
        {
            CititorRSS.Jaws.Services.RuntimeLog.Start(logFolder);
            CititorRSS.Jaws.Services.RuntimeLog.Write("prima\r\nlinie");
            Check(File.ReadAllLines(logPath).Length == 1 && File.ReadAllText(logPath).Contains("prima linie", StringComparison.Ordinal),
                "jurnalul de funcționare scrie fiecare mesaj pe un singur rând");
            File.WriteAllBytes(logPath, new byte[CititorRSS.Jaws.Services.RuntimeLog.MaxBytes]);
            CititorRSS.Jaws.Services.RuntimeLog.Write("după limită");
            Check(new FileInfo(logPath).Length < 1024 &&
                  new FileInfo(Path.Combine(logFolder, CititorRSS.Jaws.Services.RuntimeLog.PreviousFileName)).Length == CititorRSS.Jaws.Services.RuntimeLog.MaxBytes,
                "la depășirea limitei, jurnalul vechi este păstrat separat și cel nou pornește gol");
        }
        finally
        {
            CititorRSS.Jaws.Services.RuntimeLog.Stop();
        }
        Check(CititorRSS.Jaws.Services.RuntimeLog.Summarize(new HttpRequestException("https://secret.example.test/?key=abc", null, HttpStatusCode.NotFound)) == "HttpRequestException, HTTP 404",
            "rezumatul erorii din jurnal nu conține mesajul, care poate include adrese");
    }
    finally
    {
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }
}

void RunSensitiveTextSmoke()
{
    var redactedUrl = CititorRSS.Jaws.Services.SensitiveText.Redact("GET https://feed.example.test/api?key=AIzaSyA1234567890abcdefghijklmnopqrstu&page=2 failed");
    Check(!redactedUrl.Contains("AIzaSy", StringComparison.Ordinal) && redactedUrl.Contains("&page=2", StringComparison.Ordinal),
        "un parametru key din adresă este ascuns, iar parametrii obișnuiți rămân");
    var redactedToken = CititorRSS.Jaws.Services.SensitiveText.Redact("https://pod.example.test/a?access_token=abc123&x=1");
    Check(redactedToken == "https://pod.example.test/a?access_token=[ascuns]&x=1",
        "parametrul access_token este ascuns, iar cel următor rămâne");
    var redactedHeader = CititorRSS.Jaws.Services.SensitiveText.Redact("Authorization: Bearer eyJhbGciOi.payload_part-2+x/==\r\nnext line");
    Check(redactedHeader.Contains("Bearer [ascuns]", StringComparison.Ordinal) && !redactedHeader.Contains("eyJ", StringComparison.Ordinal) && redactedHeader.Contains("next line", StringComparison.Ordinal),
        "tokenul Bearer este ascuns, fără să înghită rândul următor");
    var redactedCookie = CititorRSS.Jaws.Services.SensitiveText.Redact("Cookie: sessionid=xyz; csrftoken=abc\r\nHost: example.test");
    Check(redactedCookie.Contains("Cookie: [ascuns]", StringComparison.Ordinal) && !redactedCookie.Contains("xyz", StringComparison.Ordinal) && redactedCookie.Contains("Host: example.test", StringComparison.Ordinal),
        "antetul Cookie este ascuns până la sfârșitul rândului");
    var redactedOpenAi = CititorRSS.Jaws.Services.SensitiveText.Redact("cheia sk-proj-AbCdEf1234567890XyZ a fost respinsă");
    Check(redactedOpenAi == "cheia [ascuns] a fost respinsă", "o cheie în stil OpenAI este ascunsă");
    var plain = "System.InvalidOperationException: Nu s-a putut deschide feedul 'Știri' (HTTP 404). Verifică adresa; basic settings rămân.";
    Check(CititorRSS.Jaws.Services.SensitiveText.Redact(plain) == plain && CititorRSS.Jaws.Services.SensitiveText.Redact(null) == string.Empty,
        "textul obișnuit al erorilor rămâne neschimbat, iar valoarea lipsă devine șir gol");
}

async Task RunFeedRecoverySmokeAsync()
{
    var folder = Path.Combine(Path.GetTempPath(), "orizont-feeds-" + Guid.NewGuid().ToString("N"));
    var path = Path.Combine(folder, "feeds.json");
    const string older = "[{\"Name\":\"Vechi\",\"Url\":\"https://vechi.example.test/feed\",\"Folder\":\"F\"}]";
    const string truncated = "[{\"Name\":\"Bu";
    try
    {
        Directory.CreateDirectory(folder);
        var none = await FeedStore.LoadFeedsFileAsync(path);
        Check(none.Feeds.Count == 0 && !none.RecoveredFromBackup, "lipsa fișierului feeds.json înseamnă listă goală, fără recuperare");

        File.WriteAllText(path, older);
        var normal = await FeedStore.LoadFeedsFileAsync(path);
        Check(normal.Feeds.Count == 1 && normal.Feeds[0].Name == "Vechi" && !normal.RecoveredFromBackup, "un feeds.json valid se citește normal");

        File.WriteAllText(path + ".bak", older);
        File.WriteAllText(path, truncated);
        var recovered = await FeedStore.LoadFeedsFileAsync(path);
        var kept = Directory.GetFiles(folder, "feeds.json.corrupt-*");
        Check(recovered.RecoveredFromBackup && recovered.Feeds.Count == 1 && recovered.Feeds[0].Name == "Vechi",
            "un feeds.json trunchiat este înlocuit cu copia .bak");
        Check(kept.Length == 1 && File.ReadAllText(kept[0]) == truncated && File.ReadAllText(path) == older,
            "fișierul corupt rămâne păstrat lângă cel restaurat, iar feeds.json devine valid");
        Check(File.ReadAllText(path + ".bak") == older, "copia .bak rămâne neschimbată după restaurare");

        File.WriteAllText(path, "");
        var empty = await FeedStore.LoadFeedsFileAsync(path);
        Check(empty.RecoveredFromBackup && empty.Feeds.Count == 1, "un feeds.json gol este tratat ca fiind corupt");

        File.Delete(path + ".bak");
        File.WriteAllText(path, truncated);
        var threw = false;
        try { await FeedStore.LoadFeedsFileAsync(path); }
        catch (JsonException) { threw = true; }
        Check(threw && File.ReadAllText(path) == truncated, "fără copie .bak pornirea se oprește și fișierul rămâne neatins");

        File.WriteAllText(path + ".bak", "{rupt");
        threw = false;
        try { await FeedStore.LoadFeedsFileAsync(path); }
        catch (JsonException) { threw = true; }
        Check(threw && File.ReadAllText(path) == truncated && File.ReadAllText(path + ".bak") == "{rupt",
            "dacă și copia .bak este coruptă, eroarea originală se propagă și niciun fișier nu se modifică");
    }
    finally
    {
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }
}

async Task RunDownloadLimitSmokeAsync()
{
    const string smallFeed = "<rss version=\"2.0\"><channel><title>Mic</title><item><guid>1</guid><title>Articol</title></item></channel></rss>";
    var smallReader = new RssReader(new UpdateSmokeHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(smallFeed, Encoding.UTF8, "application/rss+xml") }));
    Check((await smallReader.LoadAsync("https://feed.example.test/small.xml")).Count == 1, "un flux obișnuit se descarcă normal sub limita de dimensiune");

    var oversized = new byte[(int)RssReader.MaximumDownloadBytes + 1024];
    var largeReader = new RssReader(new UpdateSmokeHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(oversized) }));
    Check(await ThrowsUpdateAsync<HttpRequestException>(() => largeReader.LoadAsync("https://feed.example.test/huge.xml")),
        "un flux mai mare decât limita de dimensiune este refuzat fără a fi încărcat în memorie");
}

async Task CheckYouTubeDirectLinkAsync()
{
    Check(!YouTubeLinkParser.LooksLikeAddress("NASA Artemis") && !YouTubeLinkParser.TryParse("NASA Artemis", out _),
        "textul obișnuit rămâne termen de căutare, nu adresă directă");
    Check(YouTubeLinkParser.TryParse("https://www.youtube.com/watch?v=abcDEF12345&t=30", out var watch)
        && watch is { Kind: YouTubeLinkKind.Video, Id: "abcDEF12345", CanonicalUrl: "https://www.youtube.com/watch?v=abcDEF12345" },
        "linkul watch recunoaște ID-ul videoclipului și elimină parametrii de urmărire");
    Check(YouTubeLinkParser.TryParse("youtu.be/abcDEF12345?t=30", out var shortLink)
        && shortLink is { Kind: YouTubeLinkKind.Video, Id: "abcDEF12345" },
        "linkul scurt youtu.be este acceptat fără schemă");
    Check(YouTubeLinkParser.TryParse("https://youtube.com/shorts/abcDEF12345", out var shorts)
        && shorts is { Kind: YouTubeLinkKind.Video, Id: "abcDEF12345" },
        "linkul YouTube Shorts este recunoscut");
    Check(YouTubeLinkParser.TryParse("https://www.youtube.com/playlist?list=PL1234567890abcdefghijk&si=tracking", out var playlist)
        && playlist is { Kind: YouTubeLinkKind.Playlist, Id: "PL1234567890abcdefghijk", CanonicalUrl: "https://www.youtube.com/playlist?list=PL1234567890abcdefghijk" },
        "linkul playlist recunoaște lista și elimină parametrii de urmărire");
    Check(YouTubeLinkParser.TryParse("https://www.youtube.com/feeds/videos.xml?playlist_id=PL1234567890abcdefghijk", out var playlistFeedLink)
        && playlistFeedLink is { Kind: YouTubeLinkKind.Playlist, Id: "PL1234567890abcdefghijk" },
        "adresa RSS directă a unui playlist este recunoscută și normalizată la pagina playlistului");
    Check(YouTubeLinkParser.TryParse("https://www.youtube.com/channel/UC1234567890123456789012", out var channel)
        && channel is { Kind: YouTubeLinkKind.Channel, Id: "UC1234567890123456789012", NeedsChannelResolution: false },
        "linkul cu ID de canal este recunoscut fără rezolvare suplimentară");
    Check(YouTubeLinkParser.TryParse("https://www.youtube.com/feeds/videos.xml?channel_id=UC1234567890123456789012", out var channelFeedLink)
        && channelFeedLink is { Kind: YouTubeLinkKind.Channel, Id: "UC1234567890123456789012" },
        "adresa RSS directă a unui canal este recunoscută și normalizată la pagina canalului");
    Check(YouTubeLinkParser.TryParse("www.youtube.com/@NASA/videos", out var handle)
        && handle is { Kind: YouTubeLinkKind.Channel, Id: "@NASA", NeedsChannelResolution: true },
        "adresa de canal cu @handle este recunoscută pentru rezolvare");
    Check(!YouTubeLinkParser.TryParse("https://youtube.com.evil.example/watch?v=abcDEF12345", out _)
        && YouTubeLinkParser.LooksLikeAddress("https://example.test/video"),
        "domeniile false nu sunt acceptate, iar URL-urile necunoscute nu devin interogări textuale");

    const string channelPage = "<html><head><link rel=\"canonical\" href=\"https://www.youtube.com/channel/UC1234567890123456789012\" />"
        + "<meta property=\"og:title\" content=\"NASA - YouTube\" /></head></html>";
    var parsedChannelPage = YouTubeChannelSearchService.ParseChannelPage(channelPage);
    Check(parsedChannelPage.ChannelId == "UC1234567890123456789012" && parsedChannelPage.Name == "NASA",
        "pagina unui canal cu handle rezolvă ID-ul canonic și numele afișat");

    const string atom = "<feed xmlns=\"http://www.w3.org/2005/Atom\"><title>NASA YouTube</title><entry><id>v1</id><title>Videoclip nou</title><published>2026-10-28T12:00:00Z</published></entry></feed>";
    var playlistReader = new RssReader(new UpdateSmokeHttpHandler(request =>
    {
        Check(request.RequestUri!.AbsoluteUri == "https://www.youtube.com/feeds/videos.xml?playlist_id=PL1234567890abcdefghijk",
            "URL-ul de playlist este convertit în feedul RSS standard");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(atom, Encoding.UTF8, "application/atom+xml") };
    }));
    using var noRequestClient = new HttpClient(new UpdateSmokeHttpHandler(_ => throw new InvalidOperationException("Nu se aștepta acces la pagina canalului.")));
    var playlistFeed = await YouTubeDirectLinkService.ResolveFeedAsync(playlist!, noRequestClient, playlistReader);
    Check(playlistFeed.IsVerified && playlistFeed.Name == "NASA YouTube" && playlistFeed.ArticleCount == 1
        && playlistFeed.WebPageUrl == "https://www.youtube.com/playlist?list=PL1234567890abcdefghijk",
        "linkul direct al playlistului produce un feed normal verificat și ușor de abonat");

    var channelClient = new HttpClient(new UpdateSmokeHttpHandler(request =>
    {
        Check(request.RequestUri!.AbsoluteUri == "https://www.youtube.com/@NASA"
            && request.Headers.Contains("Cookie"),
            "rezolvarea handle-ului cere pagina YouTube cu preferința de consimțământ deja folosită de aplicație");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(channelPage, Encoding.UTF8, "text/html") };
    }));
    var channelReader = new RssReader(new UpdateSmokeHttpHandler(request =>
    {
        Check(request.RequestUri!.AbsoluteUri == "https://www.youtube.com/feeds/videos.xml?channel_id=UC1234567890123456789012",
            "handle-ul rezolvat este convertit în feedul RSS al ID-ului canonic");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(atom, Encoding.UTF8, "application/atom+xml") };
    }));
    var channelFeed = await YouTubeDirectLinkService.ResolveFeedAsync(handle!, channelClient, channelReader);
    Check(channelFeed.IsVerified && channelFeed.Name == "NASA" && channelFeed.ArticleCount == 1
        && channelFeed.WebPageUrl == "https://www.youtube.com/channel/UC1234567890123456789012",
        "linkul de canal cu @handle se rezolvă și se verifică înainte de abonare");
    channelClient.Dispose();
}

static async Task<bool> ThrowsUpdateAsync<TException>(Func<Task> action) where TException : Exception
{
    try { await action(); return false; }
    catch (TException) { return true; }
}

sealed class UpdateSmokeHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromResult(responder(request));
}
