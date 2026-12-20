using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Eyd;

internal sealed record SearchHit(int Rank, string Title, string? Channel, double? Duration, string Url, long? Views);

/// <summary>Everything that talks to the network goes through yt-dlp.</summary>
internal static class YtDlp
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static bool IsUrl(string input) =>
        Uri.TryCreate(input.Trim(), UriKind.Absolute, out var u) && (u.Scheme == "http" || u.Scheme == "https");

    private static List<string> Common(CookieSource cookies)
    {
        var args = new List<string>
        {
            "--no-playlist", "--no-warnings", "--retries", "10", "--fragment-retries", "10",
            "--ffmpeg-location", Path.GetDirectoryName(Tools.Ffmpeg)!,
        };
        if (Tools.Find("qjs") is { } qjs)
            args.AddRange(["--js-runtimes", $"quickjs:{qjs}"]);
        args.AddRange(cookies.YtDlpArgs());
        return args;
    }

    public static async Task<List<SearchHit>> SearchAsync(string query, int limit)
    {
        var r = await RunAsync(
            ["--flat-playlist", "-J", "--no-warnings", $"ytsearch{Math.Clamp(limit, 1, 20)}:{query}"]);
        Check(r, "Search failed");
        using var doc = JsonDocument.Parse(r.StdOut);
        var hits = new List<SearchHit>();
        if (doc.RootElement.TryGetProperty("entries", out var entries))
            foreach (var e in entries.EnumerateArray())
            {
                var id = S(e, "id");
                var url = S(e, "url") ?? (id is null ? null : $"https://www.youtube.com/watch?v={id}");
                if (url is null)
                    continue;
                hits.Add(new SearchHit(hits.Count + 1, S(e, "title") ?? "(untitled)", S(e, "channel") ?? S(e, "uploader"),
                    D(e, "duration"), url, e.TryGetProperty("view_count", out var v) && v.TryGetInt64(out var n) ? n : null));
            }
        return hits;
    }

    /// <summary>The summary eyd keeps (and caches) about a video.</summary>
    public static async Task<JsonObject> InfoAsync(string url, CookieSource cookies)
    {
        var args = Common(cookies);
        args.AddRange(["-J", url]);
        var r = await RunAsync(args, cookies.Secrets);
        Check(r, "Could not read the video");
        using var doc = JsonDocument.Parse(r.StdOut);
        var e = doc.RootElement;

        var heights = new SortedSet<int>();
        double maxFps = 0;
        var hasAudio = false;
        long? bestSize = null;
        if (e.TryGetProperty("formats", out var formats))
            foreach (var f in formats.EnumerateArray())
            {
                if (S(f, "vcodec") is { } vc && vc != "none" && D(f, "height") is { } h and > 0)
                {
                    heights.Add((int)h);
                    maxFps = Math.Max(maxFps, D(f, "fps") ?? 0);
                }
                if (S(f, "acodec") is { } ac && ac != "none")
                    hasAudio = true;
            }
        if (e.TryGetProperty("filesize_approx", out var fa) && fa.TryGetInt64(out var size))
            bestSize = size;

        return new JsonObject
        {
            ["url"] = S(e, "webpage_url") ?? url,
            ["id"] = S(e, "id"),
            ["site"] = S(e, "extractor_key") ?? S(e, "extractor"),
            ["title"] = S(e, "title"),
            ["channel"] = S(e, "channel") ?? S(e, "uploader"),
            ["uploadDate"] = S(e, "upload_date"),
            ["duration"] = D(e, "duration"),
            ["durationText"] = D(e, "duration") is { } d ? Media.Short(d) : null,
            ["isLive"] = e.TryGetProperty("is_live", out var live) && live.ValueKind == JsonValueKind.True,
            ["width"] = D(e, "width"),
            ["height"] = D(e, "height"),
            ["fps"] = D(e, "fps"),
            ["availableHeights"] = new JsonArray(heights.Reverse().Select(h => (JsonNode)h).ToArray()),
            ["maxFps"] = maxFps,
            ["hasAudio"] = hasAudio,
            ["bestSizeMB"] = bestSize is { } b ? Math.Round(b / 1048576.0, 1) : null,
            ["subtitles"] = Langs(e, "subtitles"),
            ["autoCaptions"] = Langs(e, "automatic_captions", onlyOriginal: true),
            ["fetchedAt"] = DateTime.UtcNow.ToString("o", Inv),
        };
    }

    /// <summary>Downloads into outBase.(ext) and returns the final path.</summary>
    public static async Task<string> DownloadAsync(
        string url, CookieSource cookies, string outBase, int? res, int? fps, bool audioOnly, double? start, double? end)
    {
        var args = Common(cookies);
        if (audioOnly)
            args.AddRange(["-f", "ba/b", "-x", "--audio-format", "mp3", "--audio-quality", "0"]);
        else
        {
            // Resolution and frame rate rank before codec, or yt-dlp may pick a low-res h264 stream
            var sort = new List<string> { res is { } r ? $"res:{r}" : "res" };
            sort.Add(fps is { } f ? $"fps:{f}" : "fps");
            sort.AddRange(["vcodec:h264", "acodec:m4a"]);
            args.AddRange(["-f", "bv*+ba/b", "-S", string.Join(',', sort), "--merge-output-format", "mp4"]);
        }
        if (start is not null || end is not null)
        {
            var s = (start ?? 0).ToString("0.###", Inv);
            var e = end is { } x ? x.ToString("0.###", Inv) : "inf";
            args.AddRange(["--download-sections", $"*{s}-{e}", "--force-keyframes-at-cuts"]);
        }
        args.AddRange(["--no-part", "--no-mtime", "-o", outBase + ".%(ext)s", "--print", "after_move:filepath", url]);

        Console.Error.WriteLine("eyd: downloading…");
        var result = await RunAsync(args, cookies.Secrets);
        Check(result, "Download failed");
        var path = result.StdOut.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).LastOrDefault();
        if (path is null || !File.Exists(path))
            throw new EydException("yt-dlp finished but the file was not found.");
        return path;
    }

    /// <summary>Writes subtitles (manual first, else automatic) as VTT; returns the path or null.</summary>
    public static async Task<string?> SubtitlesAsync(string url, CookieSource cookies, string outBase, string lang)
    {
        var args = Common(cookies);
        args.AddRange(
        [
            "--skip-download", "--write-subs", "--write-auto-subs", "--sub-langs", $"{lang},{lang}-orig,{lang}.*",
            "--sub-format", "vtt/best", "--convert-subs", "vtt", "-o", outBase + ".%(ext)s", url,
        ]);
        var r = await RunAsync(args, cookies.Secrets);
        Check(r, "Could not get subtitles");
        var dir = Path.GetDirectoryName(outBase)!;
        var name = Path.GetFileName(outBase);
        return Directory.GetFiles(dir, name + ".*.vtt")
            .OrderBy(f => Path.GetFileName(f).Contains("-orig", StringComparison.Ordinal) ? 1 : 0)
            .ThenBy(f => f.Length)
            .FirstOrDefault();
    }

    private static bool _updatedThisRun;

    /// <summary>
    /// Runs yt-dlp. If it fails the way an outdated yt-dlp does ("YouTube changed something"),
    /// updates eyd's copy once and tries again.
    /// </summary>
    private static async Task<Tools.Result> RunAsync(IEnumerable<string> args, IEnumerable<string>? secrets = null)
    {
        var list = args.ToList();
        var r = await Tools.RunAsync(Tools.YtDlp, list, secrets);
        if (r.ExitCode == 0 || _updatedThisRun || !YtDlpTool.LooksOutdated(r.StdErr) || !File.Exists(YtDlpTool.OwnCopy))
            return r;

        _updatedThisRun = true;
        var update = await YtDlpTool.UpdateAsync();
        if (update["updated"]?.GetValue<bool>() != true)
        {
            YtDlpTool.Notes.Add($"yt-dlp failed in a way an update usually fixes, but {update["after"]} is already the newest.");
            return r;
        }
        YtDlpTool.Notes.Add($"yt-dlp failed, so eyd updated it ({update["before"]} → {update["after"]}) and tried again.");
        Console.Error.WriteLine("eyd: yt-dlp updated, trying again…");
        return await Tools.RunAsync(Tools.YtDlp, list, secrets);
    }

    private static void Check(Tools.Result r, string what)
    {
        if (r.ExitCode == 0)
            return;
        var lines = r.StdErr.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var error = lines.LastOrDefault(l => l.StartsWith("ERROR", StringComparison.Ordinal)) ?? lines.LastOrDefault() ?? "unknown error";
        var hint = error.Contains("Sign in", StringComparison.OrdinalIgnoreCase)
                   || error.Contains("cookies", StringComparison.OrdinalIgnoreCase)
                   || error.Contains("age", StringComparison.OrdinalIgnoreCase)
                   || error.Contains("private", StringComparison.OrdinalIgnoreCase)
            ? " (This needs a sign-in: set one up in the app's Settings > Advanced > Authentication, or pass --browser firefox / --cookies FILE.)"
            : string.Empty;
        throw new EydException($"{what}: {error}{hint}");
    }

    private static JsonArray Langs(JsonElement e, string prop, bool onlyOriginal = false)
    {
        var list = new JsonArray();
        if (!e.TryGetProperty(prop, out var subs) || subs.ValueKind != JsonValueKind.Object)
            return list;
        foreach (var p in subs.EnumerateObject())
            if (!onlyOriginal || p.Name.EndsWith("-orig", StringComparison.Ordinal) || p.Name == "en")
                list.Add(p.Name);
        return list;
    }

    private static string? S(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static double? D(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
}
