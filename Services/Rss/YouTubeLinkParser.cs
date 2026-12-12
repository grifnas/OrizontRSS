using System.Text.RegularExpressions;

namespace CititorRSS.Jaws.Services.Rss;

internal enum YouTubeLinkKind
{
    Video,
    Playlist,
    Channel
}

internal sealed record YouTubeDirectLink(YouTubeLinkKind Kind, string Id, string CanonicalUrl, bool NeedsChannelResolution = false);

/// <summary>Recognizes supported public YouTube video, playlist, and channel links without treating them as search terms.</summary>
internal static class YouTubeLinkParser
{
    private static readonly Regex ExplicitSchemePattern = new(@"^[a-z][a-z0-9+.-]*://", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex BareYouTubeHostPattern = new(@"^(?:(?:www|m|music)\.)?(?:youtube\.com|youtu\.be|youtube-nocookie\.com)(?:[/?#]|$)", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex VideoIdPattern = new(@"^[A-Za-z0-9_-]{11}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex ChannelIdPattern = new(@"^UC[A-Za-z0-9_-]{22}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex PlaylistIdPattern = new(@"^[A-Za-z0-9_-]{10,80}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex ChannelHandlePattern = new(@"^@[A-Za-z0-9._-]{1,30}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex LegacyChannelPartPattern = new(@"^[A-Za-z0-9._-]{1,100}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    internal static bool LooksLikeAddress(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        var value = input.Trim();
        return ExplicitSchemePattern.IsMatch(value) || BareYouTubeHostPattern.IsMatch(value);
    }

    internal static bool TryParse(string? input, out YouTubeDirectLink? link)
    {
        link = null;
        if (string.IsNullOrWhiteSpace(input)) return false;

        var value = input.Trim();
        if (!ExplicitSchemePattern.IsMatch(value))
        {
            if (!BareYouTubeHostPattern.IsMatch(value)) return false;
            value = "https://" + value;
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https")
            || !string.IsNullOrEmpty(uri.UserInfo)
            || !IsYouTubeHost(uri.Host))
            return false;

        string[] segments;
        try
        {
            segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Select(segment => Uri.UnescapeDataString(segment))
                .ToArray();
        }
        catch (UriFormatException)
        {
            return false;
        }
        var host = uri.Host.ToLowerInvariant();

        if (host == "youtu.be" && segments.Length == 1 && IsVideoId(segments[0]))
        {
            link = Video(segments[0]);
            return true;
        }

        if (segments.Length == 1 && segments[0].Equals("watch", StringComparison.OrdinalIgnoreCase))
        {
            var videoId = GetQueryParameter(uri.Query, "v");
            if (IsVideoId(videoId))
            {
                link = Video(videoId);
                return true;
            }
        }

        if (segments.Length == 2 && segments[0].ToLowerInvariant() is "shorts" or "live" or "embed"
            && IsVideoId(segments[1]))
        {
            link = Video(segments[1]);
            return true;
        }

        if (segments.Length == 2 && segments[0].Equals("feeds", StringComparison.OrdinalIgnoreCase)
            && segments[1].Equals("videos.xml", StringComparison.OrdinalIgnoreCase))
        {
            var channelId = GetQueryParameter(uri.Query, "channel_id");
            if (IsChannelId(channelId))
            {
                link = new YouTubeDirectLink(YouTubeLinkKind.Channel, channelId,
                    $"https://www.youtube.com/channel/{Uri.EscapeDataString(channelId)}");
                return true;
            }

            var playlistId = GetQueryParameter(uri.Query, "playlist_id");
            if (IsPlaylistId(playlistId))
            {
                link = new YouTubeDirectLink(YouTubeLinkKind.Playlist, playlistId,
                    $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(playlistId)}");
                return true;
            }
        }

        if (segments.Length >= 1 && segments[0].Equals("playlist", StringComparison.OrdinalIgnoreCase))
        {
            var playlistId = GetQueryParameter(uri.Query, "list");
            if (IsPlaylistId(playlistId))
            {
                link = new YouTubeDirectLink(YouTubeLinkKind.Playlist, playlistId,
                    $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(playlistId)}");
                return true;
            }
        }

        if (segments.Length >= 2 && segments[0].Equals("channel", StringComparison.OrdinalIgnoreCase)
            && IsChannelId(segments[1]))
        {
            link = new YouTubeDirectLink(YouTubeLinkKind.Channel, segments[1],
                $"https://www.youtube.com/channel/{Uri.EscapeDataString(segments[1])}");
            return true;
        }

        if (segments.Length >= 1 && ChannelHandlePattern.IsMatch(segments[0]))
        {
            link = new YouTubeDirectLink(YouTubeLinkKind.Channel, segments[0],
                $"https://www.youtube.com/{EscapePathSegment(segments[0])}", NeedsChannelResolution: true);
            return true;
        }

        if (segments.Length >= 2 && segments[0].ToLowerInvariant() is "c" or "user"
            && LegacyChannelPartPattern.IsMatch(segments[1]))
        {
            link = new YouTubeDirectLink(YouTubeLinkKind.Channel, segments[1],
                $"https://www.youtube.com/{segments[0].ToLowerInvariant()}/{Uri.EscapeDataString(segments[1])}", NeedsChannelResolution: true);
            return true;
        }

        return false;
    }

    internal static bool IsChannelId(string? value) => !string.IsNullOrWhiteSpace(value) && ChannelIdPattern.IsMatch(value);

    private static bool IsVideoId(string? value) => !string.IsNullOrWhiteSpace(value) && VideoIdPattern.IsMatch(value);
    private static bool IsPlaylistId(string? value) => !string.IsNullOrWhiteSpace(value) && PlaylistIdPattern.IsMatch(value);

    private static bool IsYouTubeHost(string host) => host.ToLowerInvariant() is
        "youtube.com" or "www.youtube.com" or "m.youtube.com" or "music.youtube.com" or
        "youtu.be" or "youtube-nocookie.com" or "www.youtube-nocookie.com";

    private static YouTubeDirectLink Video(string videoId) =>
        new(YouTubeLinkKind.Video, videoId, $"https://www.youtube.com/watch?v={Uri.EscapeDataString(videoId)}");

    private static string EscapePathSegment(string value) =>
        Uri.EscapeDataString(value).Replace("%40", "@", StringComparison.OrdinalIgnoreCase);

    private static string GetQueryParameter(string query, string name)
    {
        foreach (var pair in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=');
            var key = separator < 0 ? pair : pair[..separator];
            try
            {
                if (!Uri.UnescapeDataString(key.Replace('+', ' ')).Equals(name, StringComparison.OrdinalIgnoreCase)) continue;
                var value = separator < 0 ? string.Empty : pair[(separator + 1)..];
                return Uri.UnescapeDataString(value.Replace('+', ' '));
            }
            catch (UriFormatException)
            {
                return string.Empty;
            }
        }
        return string.Empty;
    }
}
