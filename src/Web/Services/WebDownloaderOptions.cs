namespace EnhancedYoutubeDownloader.Web.Services;

/// <summary>
/// Server settings. Bound from the "Downloader" section of appsettings.json, or from
/// environment variables such as Downloader__MaxFileSizeMb=300.
/// </summary>
public sealed class WebDownloaderOptions
{
    public const string SectionName = "Downloader";

    /// <summary>yt-dlp executable (a bare name is looked up on PATH).</summary>
    public string YtDlpPath { get; set; } = "yt-dlp";

    /// <summary>ffmpeg executable (a bare name is looked up on PATH).</summary>
    public string FfmpegPath { get; set; } = "ffmpeg";

    /// <summary>
    /// Value for yt-dlp's --js-runtimes, e.g. "deno" or "quickjs:/path/qjs". YouTube needs a
    /// JavaScript runtime to sign media URLs; without one every download fails with 403.
    /// Empty = let yt-dlp auto-detect (it finds Deno on PATH by itself).
    /// </summary>
    public string? JsRuntime { get; set; }

    /// <summary>
    /// Optional Netscape cookies.txt for a throwaway YouTube account. Helps when YouTube shows
    /// "Sign in to confirm you're not a bot" to the server. Never use a personal account.
    /// </summary>
    public string? CookiesFile { get; set; }

    /// <summary>
    /// The same cookies.txt, base64-encoded, for hosts that only take secrets as environment
    /// variables (Fly.io: <c>fly secrets set Downloader__CookiesBase64=...</c>). Used when
    /// <see cref="CookiesFile"/> is empty. Since 2026-12-20 set on Render to a THROWAWAY account whose age
    /// isn't verified (no age-restricted videos); never the visitor's sign-in (Terms v1.4 §4).
    /// </summary>
    public string? CookiesBase64 { get; set; }

    /// <summary>Where downloads are written until the user saves them. Wiped on startup.</summary>
    public string WorkFolder { get; set; } = Path.Combine(Path.GetTempPath(), "eyd-web");

    public int MaxDurationMinutes { get; set; } = 60;
    public int MaxFileSizeMb { get; set; } = 500;
    public int MaxVideoHeight { get; set; } = 1080;

    /// <summary>yt-dlp processes running at once across the whole server.</summary>
    public int MaxConcurrentDownloads { get; set; } = 2;

    /// <summary>Jobs waiting for a slot. Beyond this, new requests get "server busy".</summary>
    public int MaxQueuedJobs { get; set; } = 20;

    /// <summary>Unfinished jobs one visitor (IP) may have at a time.</summary>
    public int MaxActiveJobsPerIp { get; set; } = 2;

    public int JobsPerIpPerHour { get; set; } = 10;
    public int InfoRequestsPerIpPerMinute { get; set; } = 20;

    /// <summary>Finished files are deleted this long after they are ready.</summary>
    public int FileLifetimeMinutes { get; set; } = 30;

    /// <summary>Hard stop for one download, including conversion.</summary>
    public int DownloadTimeoutMinutes { get; set; } = 15;

    /// <summary>How long a video lookup may take. Small free machines need longer for YouTube.</summary>
    public int InfoTimeoutSeconds { get; set; } = 45;

    /// <summary>
    /// Read the visitor IP from X-Forwarded-For / Fly-Client-IP. Only turn on behind a proxy
    /// you control (Fly.io, Render, nginx): otherwise visitors can fake their IP and dodge
    /// the rate limits.
    /// </summary>
    public bool TrustForwardedHeaders { get; set; }

    /// <summary>
    /// Header that holds the visitor's address, set by the host's own proxy (used ahead of
    /// X-Forwarded-For). Fly.io: Fly-Client-IP. Render (behind Cloudflare): True-Client-IP.
    /// </summary>
    public string ClientIpHeader { get; set; } = "Fly-Client-IP";
}
