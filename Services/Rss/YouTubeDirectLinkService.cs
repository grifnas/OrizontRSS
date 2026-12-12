using System.Net.Http;
using CititorRSS.Jaws.Localization;
using CititorRSS.Jaws.Models;

namespace CititorRSS.Jaws.Services.Rss;

/// <summary>Turns a recognized channel or playlist URL into a normal feed candidate and verifies its RSS feed.</summary>
internal static class YouTubeDirectLinkService
{
    private static readonly HttpClient ChannelPageClient = YouTubeCommon.CreateSearchClient();
    private static readonly RssReader Reader = new();

    internal static Task<DiscoveredFeed> ResolveFeedAsync(YouTubeDirectLink link, CancellationToken cancellationToken = default) =>
        ResolveFeedAsync(link, ChannelPageClient, Reader, cancellationToken);

    internal static async Task<DiscoveredFeed> ResolveFeedAsync(
        YouTubeDirectLink link,
        HttpClient channelPageClient,
        RssReader reader,
        CancellationToken cancellationToken = default)
    {
        string feedUrl;
        string webPageUrl;
        string fallbackName;

        if (link.Kind == YouTubeLinkKind.Playlist)
        {
            feedUrl = YouTubePlaylistSearchService.BuildFeedUrl(link.Id);
            webPageUrl = YouTubePlaylistSearchService.BuildPlaylistUrl(link.Id);
            fallbackName = UiText.Translate("Playlist din adresa YouTube");
        }
        else if (link.Kind == YouTubeLinkKind.Channel)
        {
            var channel = link.NeedsChannelResolution
                ? await YouTubeChannelSearchService.ResolveChannelPageAsync(link.CanonicalUrl, channelPageClient, cancellationToken).ConfigureAwait(false)
                : new YouTubeChannelSearchService.YouTubeChannelCandidate(UiText.Translate("Canal din adresa YouTube"), link.Id);
            feedUrl = YouTubeChannelSearchService.BuildFeedUrl(channel.ChannelId);
            webPageUrl = YouTubeChannelSearchService.BuildChannelUrl(channel.ChannelId);
            fallbackName = string.IsNullOrWhiteSpace(channel.Name)
                ? UiText.Translate("Canal din adresa YouTube")
                : channel.Name;
        }
        else
        {
            throw new ArgumentException("Feedurile directe YouTube sunt disponibile numai pentru canale și playlisturi.", nameof(link));
        }

        var feed = new DiscoveredFeed
        {
            Name = fallbackName,
            Url = feedUrl,
            WebPageUrl = webPageUrl,
            SourceSite = "YouTube",
            IsVerified = false
        };

        try
        {
            var preview = await reader.LoadPreviewAsync(feedUrl, cancellationToken).ConfigureAwait(false);
            if (preview.Articles.Count > 0)
            {
                if (link.Kind == YouTubeLinkKind.Playlist || !link.NeedsChannelResolution)
                    feed.Name = preview.Title;
                feed.Url = preview.Url;
                feed.IsVerified = true;
                feed.ArticleCount = preview.Articles.Count;
                feed.LatestArticle = preview.Articles.Max(article => article.Published);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            // Keep the recognized YouTube page visible; the existing Verify command can retry RSS later.
        }

        return feed;
    }
}
