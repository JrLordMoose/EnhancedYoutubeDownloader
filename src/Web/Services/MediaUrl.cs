using System.Text.RegularExpressions;

namespace EnhancedYoutubeDownloader.Web.Services;

/// <summary>A pasted link turned into something safe to hand to yt-dlp.</summary>
/// <param name="Platform">Display name, e.g. "YouTube" or "TikTok".</param>
/// <param name="Key">Stable cache key (YouTube video ID, or the canonical URL).</param>
/// <param name="Url">The only URL yt-dlp ever sees: https, known host, no user info or port.</param>
public sealed record MediaTarget(string Platform, string Key, string Url, string? YouTubeId)
{
    public bool IsYouTube => YouTubeId is not null;
}

/// <summary>
/// Validates pasted links for the web version.
/// The desktop app accepts any of yt-dlp's 1,800+ sites, but a public server must not fetch
/// arbitrary URLs: that would let anyone make it request internal addresses (SSRF) or use it
/// for sites we don't want to serve. So only the hosts below are accepted, the URL is rebuilt
/// from its parts, and yt-dlp's catch-all "generic" extractor is disabled (see YtDlpRunner).
/// </summary>
public static partial class MediaUrl
{
    private sealed record Site(string Name, string[] Domains, Func<string[], bool>? IsSingleVideo = null);

    // Each site below was tested with public posts from the server (December 2026). Reddit and
    // Vimeo were left out because they now require a signed-in account; Threads has no yt-dlp
    // extractor. Bilibili (412) and Rumble (403) block the server's datacenter IP: see BlockedSites.
    private static readonly Site[] Sites =
    [
        new("TikTok", ["tiktok.com"],
            s => s.Length >= 3 && s[1].Equals("video", StringComparison.OrdinalIgnoreCase)    // /@user/video/123
                 || s.Length >= 2 && s[0].Equals("t", StringComparison.OrdinalIgnoreCase)       // /t/abc
                 || s.Length == 1 && !s[0].StartsWith('@')),                                    // vm.tiktok.com/abc
        new("Instagram", ["instagram.com"],
            s => s.Length >= 2 && s[0].ToLowerInvariant() is "p" or "reel" or "reels" or "tv"
                 || s.Length >= 3 && s[1].ToLowerInvariant() is "p" or "reel"),                 // /user/reel/abc
        new("X (Twitter)", ["x.com", "twitter.com"],
            s => s.Length >= 3 && s[1].Equals("status", StringComparison.OrdinalIgnoreCase)
                 || s.Length >= 4 && s[0] == "i" && s[2] == "status"),
        new("Facebook", ["facebook.com", "fb.watch"],
            s => s.Length >= 1),
        new("Dailymotion", ["dailymotion.com", "dai.ly"], s => s.Length >= 1),
        new("Twitch", ["twitch.tv"],
            s => s.Length >= 1), // clips, VODs; live channels are refused after lookup
        new("SoundCloud", ["soundcloud.com"],
            s => s.Length == 2 && s[1] != "sets" && s[1] != "tracks"),
        new("Streamable", ["streamable.com"], s => s.Length == 1),
        new("Pinterest", ["pinterest.com", "pin.it"], s => s.Length >= 1),
        new("Bluesky", ["bsky.app"],
            s => s.Length >= 4 && s[0] == "profile" && s[2] == "post"),
    ];

    /// <summary>Sites that work in the desktop app but refuse our server's IP address.</summary>
    private static readonly (string Name, string[] Domains)[] BlockedSites =
    [
        ("Bilibili", ["bilibili.com", "b23.tv"]),
        ("Rumble", ["rumble.com"]),
    ];

    private static readonly HashSet<string> YouTubeHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "youtube.com", "www.youtube.com", "m.youtube.com", "music.youtube.com",
        "youtu.be", "www.youtu.be", "youtube-nocookie.com", "www.youtube-nocookie.com",
    };

    /// <summary>Names shown on the page under the input.</summary>
    public static IReadOnlyList<string> SiteNames { get; } = ["YouTube", .. Sites.Select(s => s.Name)];

    [GeneratedRegex("^[A-Za-z0-9_-]{11}$")]
    private static partial Regex IdRegex();

    public static bool IsValidYouTubeId(string? id) => id is not null && IdRegex().IsMatch(id);

    public static string YouTubeWatchUrl(string videoId) => $"https://www.youtube.com/watch?v={videoId}";

    public static string YouTubeThumbnailUrl(string videoId) => $"https://i.ytimg.com/vi/{videoId}/hqdefault.jpg";

    /// <summary>Returns the target, or null with a reason the visitor can act on.</summary>
    public static MediaTarget? TryParse(string? input, out string? error)
    {
        error = null;
        var text = ExtractFirstUrl(input?.Trim() ?? "");

        if (text.Length == 0)
        {
            error = "Paste a video link first.";
            return null;
        }
        if (text.Length > 2048)
        {
            error = "That link is too long.";
            return null;
        }

        // A bare YouTube ID is accepted too.
        if (IsValidYouTubeId(text) && !text.Contains('.'))
            return YouTube(text);

        if (!text.Contains("://", StringComparison.Ordinal))
            text = "https://" + text;

        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
            || uri.HostNameType != UriHostNameType.Dns
            || !string.IsNullOrEmpty(uri.UserInfo)
            || !uri.IsDefaultPort)
        {
            error = "That doesn't look like a video link.";
            return null;
        }

        var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (YouTubeHosts.Contains(uri.Host))
            return ParseYouTube(uri, segments, out error);

        var blocked = BlockedSites.FirstOrDefault(b => b.Domains.Any(d => HostMatches(uri.Host, d)));
        if (blocked.Name is not null)
        {
            error = $"{blocked.Name} blocks downloads from our web server, so it isn't available on the web version. The free desktop app downloads it from your own connection.";
            return null;
        }

        var site = Sites.FirstOrDefault(s => s.Domains.Any(d => HostMatches(uri.Host, d)));
        if (site is null)
        {
            error = $"This site isn't supported on the web version. Supported: {string.Join(", ", SiteNames)}. The desktop app supports many more.";
            return null;
        }

        if (site.IsSingleVideo is not null && !site.IsSingleVideo(segments))
        {
            error = $"Paste a link to a single {site.Name} video or post. Profiles and playlists aren't supported on the web version.";
            return null;
        }

        // Rebuilt from parts: https, lower-case host, path and query only (fragment dropped).
        var canonical = new UriBuilder(Uri.UriSchemeHttps, uri.Host.ToLowerInvariant())
        {
            Path = uri.AbsolutePath,
            Query = StripTracking(uri.Query),
        }.Uri.AbsoluteUri;

        return new MediaTarget(site.Name, canonical, canonical, null);
    }

    private static MediaTarget? ParseYouTube(Uri uri, string[] segments, out string? error)
    {
        error = null;
        string? id = null;

        if (uri.Host.EndsWith("youtu.be", StringComparison.OrdinalIgnoreCase))
            id = segments.FirstOrDefault();
        else if (segments.Length == 1 && segments[0].Equals("watch", StringComparison.OrdinalIgnoreCase))
            id = GetQueryValue(uri.Query, "v");
        else if (segments.Length >= 2 && segments[0].ToLowerInvariant() is "shorts" or "live" or "embed" or "v" or "e")
            id = segments[1];
        else if (segments.Length >= 1 && segments[0].ToLowerInvariant() is "playlist" or "channel" or "c" or "user"
                 || segments.FirstOrDefault()?.StartsWith('@') == true)
        {
            error = "Playlists and channels aren't supported on the web version yet. Paste a link to a single video, or use the desktop app.";
            return null;
        }

        if (!IsValidYouTubeId(id))
        {
            error = "That doesn't look like a link to a YouTube video.";
            return null;
        }

        return YouTube(id!);
    }

    private static MediaTarget YouTube(string id) => new("YouTube", "yt:" + id, YouTubeWatchUrl(id), id);

    private static bool HostMatches(string host, string domain) =>
        host.Equals(domain, StringComparison.OrdinalIgnoreCase)
        || host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);

    /// <summary>Share sheets often send "Check this out https://…": use the first URL in the text.</summary>
    private static string ExtractFirstUrl(string text)
    {
        var match = Regex.Match(text, @"https?://\S+", RegexOptions.IgnoreCase);
        return match.Success ? match.Value.TrimEnd('.', ',', ')', '"', '\'') : text;
    }

    private static string StripTracking(string query)
    {
        var kept = query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(p =>
            {
                var key = p.Split('=', 2)[0].ToLowerInvariant();
                return !key.StartsWith("utm_") && key is not "igsh" and not "igshid" and not "si" and not "s" and not "t" and not "fbclid" and not "_r" and not "is_from_webapp" and not "sender_device";
            });
        return string.Join('&', kept);
    }

    private static string? GetQueryValue(string query, string key)
    {
        foreach (var part in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = part.Split('=', 2);
            if (kv.Length == 2 && kv[0] == key)
                return Uri.UnescapeDataString(kv[1]);
        }
        return null;
    }
}
