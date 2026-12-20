using EnhancedYoutubeDownloader.Core.Utils;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using YoutubeDLSharp;
using YoutubeDLSharp.Options;

namespace EnhancedYoutubeDownloader.Web.Services;

/// <summary>
/// Runs yt-dlp through YoutubeDLSharp (the same wrapper the desktop app uses) and maps
/// failures to messages a visitor can act on. Raw yt-dlp output is only logged.
/// </summary>
public sealed class YtDlpRunner(
    IOptions<WebDownloaderOptions> options,
    IMemoryCache cache,
    ILogger<YtDlpRunner> logger,
    IHostEnvironment environment
)
{
    private static readonly int[] StandardHeights = [2160, 1440, 1080, 720, 480, 360, 240];

    private readonly WebDownloaderOptions _options = options.Value;

    private YoutubeDL CreateClient(string outputFolder) =>
        new()
        {
            YoutubeDLPath = ResolveTool(_options.YtDlpPath),
            FFmpegPath = ResolveTool(_options.FfmpegPath),
            OutputFolder = outputFolder,
            OverwriteFiles = true,
        };

    /// <summary>Paths with a folder part are relative to the app; bare names stay for PATH lookup.</summary>
    private string ResolveTool(string path) =>
        path.Contains('/') || path.Contains('\\')
            ? Path.GetFullPath(Path.Combine(environment.ContentRootPath, path))
            : path;

    /// <summary>"quickjs:../path/qjs.exe" → runtime name kept, path made absolute.</summary>
    private string ResolveJsRuntime(string value)
    {
        var colon = value.IndexOf(':');
        if (colon <= 0 || colon == value.Length - 1)
            return value;
        // Leave Windows drive letters ("C:\...") alone: runtime names are longer than one letter.
        if (colon == 1)
            return value;
        return $"{value[..colon]}:{ResolveTool(value[(colon + 1)..])}";
    }

    private byte[]? DecodedCookies => _decodedCookies.Value;

    private readonly Lazy<byte[]?> _decodedCookies = new(() =>
    {
        var value = options.Value.CookiesBase64;
        if (string.IsNullOrWhiteSpace(value))
            return null;
        try
        {
            return Convert.FromBase64String(value.Trim());
        }
        catch (FormatException)
        {
            logger.LogWarning("Downloader:CookiesBase64 is not valid base64; ignoring it");
            return null;
        }
    });

    private OptionSet BaseOptions(string workFolder)
    {
        var set = new OptionSet
        {
            NoPlaylist = true,
            IgnoreConfig = true,
            NoMtime = true,
        };

        if (!string.IsNullOrWhiteSpace(_options.JsRuntime))
            set.AddCustomOption("--js-runtimes", ResolveJsRuntime(_options.JsRuntime));

        // yt-dlp rewrites the cookies file it is given, so each run gets its own copy.
        var cookies = string.IsNullOrWhiteSpace(_options.CookiesFile) ? null : ResolveTool(_options.CookiesFile);
        if (cookies is not null && File.Exists(cookies))
        {
            Directory.CreateDirectory(workFolder);
            var copy = Path.Combine(workFolder, $"cookies-{Guid.NewGuid():N}.txt");
            File.Copy(cookies, copy, overwrite: true);
            set.Cookies = copy;
        }
        else if (DecodedCookies is { } bytes)
        {
            Directory.CreateDirectory(workFolder);
            var copy = Path.Combine(workFolder, $"cookies-{Guid.NewGuid():N}.txt");
            File.WriteAllBytes(copy, bytes);
            set.Cookies = copy;
        }

        // Never fall back to the catch-all extractor: only real site extractors run.
        set.AddCustomOption("--use-extractors", "default,-generic");
        set.AddCustomOption("--retries", "5");
        set.AddCustomOption("--fragment-retries", "5");
        return set;
    }

    public async Task<VideoInfo> GetInfoAsync(MediaTarget target, CancellationToken cancellationToken)
    {
        if (cache.TryGetValue<VideoInfo>(target.Key, out var cached) && cached is not null)
            return cached;

        var scratch = Path.Combine(_options.WorkFolder, "info");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(Math.Clamp(_options.InfoTimeoutSeconds, 10, 300)));

        var set = BaseOptions(scratch);
        set.AddCustomOption("--playlist-items", "1");
        RunResult<YoutubeDLSharp.Metadata.VideoData> result;
        try
        {
            result = await CreateClient(scratch)
                .RunVideoDataFetch(target.Url, timeout.Token, flat: false, overrideOptions: set);

            // Instagram answers the server with 429 now and then; a second try usually works.
            if (!result.Success && IsRateLimited(string.Join(" ", result.ErrorOutput ?? [])))
            {
                await Task.Delay(TimeSpan.FromSeconds(3), timeout.Token);
                result = await CreateClient(scratch)
                    .RunVideoDataFetch(target.Url, timeout.Token, flat: false, overrideOptions: set);
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new UserFacingException($"{target.Platform} took too long to answer. Please try again.");
        }
        finally
        {
            DeleteQuietly(set.Cookies);
        }

        if (!result.Success || result.Data is null || string.IsNullOrWhiteSpace(result.Data.Title))
        {
            var raw = string.Join(" ", result.ErrorOutput ?? []);
            logger.LogWarning("Info fetch failed for {Url}: {Error}", target.Url, raw);
            throw new UserFacingException(DescribeFailure(raw, target.Platform));
        }

        var data = result.Data;
        if (data.ResultType != YoutubeDLSharp.Metadata.MetadataType.Video)
            throw new UserFacingException("This link is a playlist or profile. Paste a link to a single video.");
        if (data.IsLive == true)
            throw new UserFacingException("Live streams can't be downloaded. Try again after the stream ends.");

        int? duration = data.Duration is > 0 ? (int)Math.Round(data.Duration.Value) : null;

        var heights = (data.Formats ?? [])
            .Where(f => f.Height is > 0 && !string.Equals(f.VideoCodec, "none", StringComparison.OrdinalIgnoreCase))
            .Select(f => f.Height!.Value)
            .ToHashSet();
        var maxAvailable = heights.Count > 0 ? heights.Max() : 720;
        var qualities = StandardHeights
            .Where(h => h <= _options.MaxVideoHeight && h <= Math.Max(maxAvailable, 360))
            .Where(h => heights.Count == 0 || heights.Any(a => a >= h * 0.9))
            .ToList();
        if (qualities.Count == 0)
            qualities.Add(Math.Min(360, _options.MaxVideoHeight));

        // Only "none" means audio-only. Facebook and Rumble list formats without a codec (null),
        // and those are videos: treating null as audio left them with MP3 as the only choice.
        var hasVideo = heights.Count > 0
            || (data.Formats ?? []).Any(f => !string.Equals(f.VideoCodec, "none", StringComparison.OrdinalIgnoreCase))
            || data.Formats is null or { Length: 0 };

        var thumbnail = target.YouTubeId is { } ytId
            ? MediaUrl.YouTubeThumbnailUrl(ytId)
            : data.Thumbnail is { } t && t.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ? t : null;

        var title = string.IsNullOrWhiteSpace(data.Title) ? $"{target.Platform} video" : data.Title.Trim();
        if (title.Length > 200)
            title = title[..200].TrimEnd() + "…";

        var info = new VideoInfo(
            target.Key,
            target.Url,
            target.Platform,
            title,
            FirstNonEmpty(data.Uploader, data.Channel, data.Creator),
            duration,
            thumbnail,
            qualities,
            hasVideo
        );

        cache.Set(target.Key, info, TimeSpan.FromMinutes(15));
        return info;
    }

    /// <summary>Downloads into <paramref name="jobFolder"/> and returns the file path.</summary>
    public async Task<string> DownloadAsync(
        DownloadJob job,
        string jobFolder,
        IProgress<DownloadProgress> progress,
        CancellationToken cancellationToken
    )
    {
        Directory.CreateDirectory(jobFolder);
        var set = BaseOptions(jobFolder);
        set.Output = Path.Combine(jobFolder, "media.%(ext)s");
        set.MaxFilesize = $"{_options.MaxFileSizeMb}M";
        set.MatchFilters = $"!is_live & duration <= {_options.MaxDurationMinutes * 60}";

        if (job.Format == OutputFormat.Mp3)
        {
            set.Format = "ba/b";
            set.ExtractAudio = true;
            set.AudioFormat = AudioConversionFormat.Mp3;
            set.AddCustomOption("--audio-quality", "0");
            set.EmbedMetadata = true;
        }
        else
        {
            set.Format = BuildMp4Format(job.Height);
            set.AddCustomOption("--merge-output-format", "mp4");
            set.EmbedMetadata = true;
        }

        RunResult<string> result;
        try
        {
            result = await CreateClient(jobFolder)
                .RunVideoDownload(job.Video.Url, progress: progress, ct: cancellationToken, overrideOptions: set);
        }
        finally
        {
            DeleteQuietly(set.Cookies);
        }

        if (!result.Success)
        {
            var raw = string.Join(" ", result.ErrorOutput ?? []);
            logger.LogWarning("Download failed for job {JobId} ({Url}): {Error}", job.Id, job.Video.Url, raw);
            throw new UserFacingException(DescribeFailure(raw, job.Video.Platform));
        }

        var file = FindOutput(jobFolder, job.Format);
        if (file is null)
        {
            // yt-dlp exits successfully when --max-filesize or --match-filter skips the video.
            logger.LogWarning("Job {JobId}: yt-dlp succeeded but wrote no file", job.Id);
            throw new UserFacingException(
                $"This video is over the web version's limit ({_options.MaxFileSizeMb} MB or {_options.MaxDurationMinutes} minutes). Try a lower quality, MP3, or the desktop app."
            );
        }

        return file;
    }

    /// <summary>
    /// Prefers H.264 + AAC in MP4: it plays on every phone (iPhones can't play VP9/AV1 MP4s
    /// from the Files app). Falls back to whatever exists at or below the height.
    /// </summary>
    internal static string BuildMp4Format(int height) =>
        $"bv*[height<={height}][vcodec^=avc1]+ba[ext=m4a]"
        + $"/bv*[height<={height}][ext=mp4]+ba[ext=m4a]"
        + $"/b[height<={height}][ext=mp4]"
        + $"/bv*[height<={height}]+ba"
        + $"/b[height<={height}]"
        + "/b";

    internal static string? FindOutput(string folder, OutputFormat format)
    {
        var wanted = format == OutputFormat.Mp3 ? ".mp3" : ".mp4";
        var files = Directory.EnumerateFiles(folder, "media.*")
            .Where(f => !f.EndsWith(".part", StringComparison.OrdinalIgnoreCase)
                        && !f.EndsWith(".ytdl", StringComparison.OrdinalIgnoreCase)
                        && !Path.GetFileName(f).Contains(".f", StringComparison.Ordinal)) // unmerged fragments: media.f137.mp4
            .Select(f => new FileInfo(f))
            .Where(f => f.Length > 0)
            .OrderByDescending(f => f.Extension.Equals(wanted, StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(f => f.Length)
            .ToList();
        return files.FirstOrDefault()?.FullName;
    }

    internal static string DescribeFailure(string raw, string platform)
    {
        // Sensitive, mature or age-restricted posts (any site) only open for signed-in adults,
        // and the server has no account of the visitor's (their sign-in stays on their device).
        if (IsSignedInAdultsOnly(raw))
            return $"{platform} marked this as sensitive or age-restricted, so it only opens for signed-in adults. "
                + "The web version runs on our server and can't use your own sign-in, even if you're logged in on this device. "
                + "The desktop app can use your sign-in and download it.";

        if (IsRateLimited(raw))
            return $"{platform} is limiting requests from our server right now. Please try again in a few minutes, or use the desktop app.";

        if (YtDlpErrorClassifier.Classify(raw) != YtDlpErrorKind.Other)
            return platform == "YouTube"
                ? "YouTube is asking our server to prove it isn't a bot, so this video can't be fetched right now. Please try again later, or use the desktop app."
                : $"{platform} wants a signed-in account for this video, so the web version can't fetch it. The desktop app can use your own sign-in.";

        if (raw.Contains("Unsupported URL", StringComparison.OrdinalIgnoreCase))
            return "This link doesn't point to a video we can download.";
        if (raw.Contains("No video", StringComparison.OrdinalIgnoreCase) || raw.Contains("There's no video", StringComparison.OrdinalIgnoreCase))
            return "This post doesn't contain a video.";

        if (raw.Contains("Private video", StringComparison.OrdinalIgnoreCase) || raw.Contains("private", StringComparison.OrdinalIgnoreCase) && raw.Contains("account", StringComparison.OrdinalIgnoreCase))
            return "This video is private.";
        if (raw.Contains("members", StringComparison.OrdinalIgnoreCase))
            return "This video is for channel members only.";
        if (raw.Contains("not available in your country", StringComparison.OrdinalIgnoreCase)
            || raw.Contains("blocked it in your country", StringComparison.OrdinalIgnoreCase))
            return "This video isn't available in our server's region.";
        if (raw.Contains("Video unavailable", StringComparison.OrdinalIgnoreCase)
            || raw.Contains("has been removed", StringComparison.OrdinalIgnoreCase)
            || raw.Contains("HTTP Error 404", StringComparison.OrdinalIgnoreCase)
            || raw.Contains("HTTP Error 410", StringComparison.OrdinalIgnoreCase)
            || platform == "Bluesky" && raw.Contains("HTTP Error 400", StringComparison.OrdinalIgnoreCase)) // deleted post
            return "This video is unavailable. It may have been removed.";
        if (raw.Contains("live event", StringComparison.OrdinalIgnoreCase) || raw.Contains("Premieres in", StringComparison.OrdinalIgnoreCase))
            return "This video hasn't started yet.";

        return "Something went wrong while fetching this video. Please try again in a minute.";
    }

    // Wording yt-dlp passes on from sites that hide a post from signed-out visitors because it is
    // sensitive, mature or age-restricted (TikTok, YouTube, X, Instagram, Facebook, Reddit,
    // Dailymotion, Twitch, Bluesky, Vimeo…). Only the ERROR part counts (warnings can say "logged in").
    private static readonly string[] AdultGatePhrases =
    [
        "comfortable for some audiences",
        "confirm your age",
        "age-restricted",
        "age restricted",
        "age-gated",
        "age verification",
        "inappropriate for some users",
        "may be inappropriate",
        "nsfw",
        "over 18",
        "18 years",
        "18+",
        "mature content",
        "mature audiences",
        "adult content",
        "sensitive content",
        "sensitive media",
        "marked as sensitive",
        "content warning",
    ];

    internal static bool IsSignedInAdultsOnly(string raw)
    {
        var errorIndex = raw.IndexOf("ERROR:", StringComparison.Ordinal);
        var error = errorIndex >= 0 ? raw[errorIndex..] : raw;
        return AdultGatePhrases.Any(p => error.Contains(p, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsRateLimited(string raw) =>
        raw.Contains("HTTP Error 429", StringComparison.OrdinalIgnoreCase)
        || raw.Contains("Too Many Requests", StringComparison.OrdinalIgnoreCase);

    private static string? FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();

    private static void DeleteQuietly(string? path)
    {
        if (string.IsNullOrEmpty(path))
            return;
        try
        {
            File.Delete(path);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
