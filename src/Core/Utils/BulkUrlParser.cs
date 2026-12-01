using System.Text.RegularExpressions;

namespace EnhancedYoutubeDownloader.Core.Utils;

/// <summary>One entry the user typed that can't be downloaded, with a plain-language reason.</summary>
public sealed record FlaggedEntry(string Text, string Reason);

/// <summary>Result of splitting the link box into a bulk batch.</summary>
public sealed class BulkParseResult
{
    /// <summary>Distinct links, in the order they were entered (with https:// added if missing).</summary>
    public List<string> Urls { get; } = new();

    /// <summary>Entries that aren't links or aren't supported.</summary>
    public List<FlaggedEntry> Flagged { get; } = new();

    /// <summary>How many repeated links were dropped.</summary>
    public int DuplicatesRemoved { get; set; }

    /// <summary>
    /// True when the input holds two or more link-looking entries. One link or plain search
    /// text keeps the normal single-video / search flow.
    /// </summary>
    public bool IsBulk => Urls.Count + Flagged.Count(f => f.Reason != NotALink) >= 2;

    public const string NotALink = "Not a link";
}

/// <summary>
/// Splits the "Enter video URL" text into several links: separated by commas, spaces or line
/// breaks, trimmed, empty entries ignored, duplicates removed, invalid ones flagged.
/// </summary>
public static class BulkUrlParser
{
    private static readonly Regex Separators = new(@"[,\s]+", RegexOptions.Compiled);

    // A host like "tiktok.com" or "www.x.com" (letters/digits/hyphens, at least one dot, TLD 2+)
    private static readonly Regex HostLike = new(
        @"^[a-z0-9-]+(\.[a-z0-9-]+)*\.[a-z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    private static readonly Regex YouTubeVideoId = new(
        @"(?:youtube\.com/(?:watch\?(?:[^#\s]*?&)?v=|shorts/|embed/|live/|v/)|youtu\.be/)([a-zA-Z0-9_-]{11})",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    // Paid streaming with DRM: yt-dlp can't (and the app won't) download these
    private static readonly string[] DrmHosts =
    {
        "netflix.com",
        "disneyplus.com",
        "hulu.com",
        "primevideo.com",
        "max.com",
        "hbomax.com",
        "peacocktv.com",
        "paramountplus.com",
        "tv.apple.com",
    };

    public static BulkParseResult Parse(string? input)
    {
        var result = new BulkParseResult();
        if (string.IsNullOrWhiteSpace(input))
            return result;

        // Ordinal: YouTube IDs and URL paths are case-sensitive (hosts are lowercased already)
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var raw in Separators.Split(input))
        {
            var token = raw.Trim().Trim('"', '\'', '<', '>', '(', ')', '[', ']');
            if (token.Length == 0)
                continue;

            if (!TryGetUrl(token, out var url, out var host))
            {
                result.Flagged.Add(new FlaggedEntry(token, BulkParseResult.NotALink));
                continue;
            }

            if (DrmHosts.Any(d => host == d || host.EndsWith("." + d, StringComparison.Ordinal)))
            {
                result.Flagged.Add(new FlaggedEntry(token, "Not supported (DRM-protected streaming service)"));
                continue;
            }

            if (!seen.Add(DuplicateKey(url, host)))
            {
                result.DuplicatesRemoved++;
                continue;
            }

            result.Urls.Add(url);
        }

        return result;
    }

    /// <summary>"https://…" or a bare "site.com/…" becomes an absolute http(s) URL.</summary>
    private static bool TryGetUrl(string token, out string url, out string host)
    {
        url = token.Contains("://", StringComparison.Ordinal) ? token : "https://" + token;
        host = string.Empty;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return false;
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            return false;
        if (!HostLike.IsMatch(uri.Host))
            return false;

        // A bare word with a dot ("hello.world") isn't a link unless it has a path or a known TLD
        if (!token.Contains("://", StringComparison.Ordinal) && uri.AbsolutePath == "/" && !token.Contains('/'))
            return false;

        host = uri.Host.ToLowerInvariant();
        if (host.StartsWith("www.", StringComparison.Ordinal))
            host = host[4..];
        if (host.StartsWith("m.", StringComparison.Ordinal))
            host = host[2..];
        return true;
    }

    /// <summary>Two links count as the same video when they point at the same thing.</summary>
    private static string DuplicateKey(string url, string host)
    {
        var youtube = YouTubeVideoId.Match(url);
        if (youtube.Success && !url.Contains("list=", StringComparison.OrdinalIgnoreCase))
            return "yt:" + youtube.Groups[1].Value;

        var uri = new Uri(url);
        return host + uri.PathAndQuery.TrimEnd('/');
    }
}
