using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eyd;

/// <summary>
/// eyd: Enhanced YouTube Downloader for Claude and scripts. JSON result on stdout, progress on stderr.
/// Exit codes: 0 ok, 1 error, 2 bad arguments, 3 the input matched several videos (pick one).
/// </summary>
internal static partial class Program
{
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private const string Help = """
        eyd: Enhanced YouTube Downloader command line (JSON on stdout)

          eyd search  <words> [--limit 5]
          eyd info    <url|words> [--first]
          eyd get     <url|words> [--res 1080] [--fps 60] [--start 1:20] [--end 1:45]
                      [--frames keyframes|all|every:N] [--sheet] [--audio-only] [--subs] [--lang en]
                      [--out DIR] [--full] [--no-cache] [--first]
          eyd frames  <video file> [--frames ...] [--sheet] [--start T] [--end T] [--out DIR]
          eyd transcript <url|words> [--lang en] [--start T] [--end T] [--out DIR]
          eyd doctor | eyd cache

        key=value words work too: eyd get <url> res=720 start=0:10 end=0:20 frames=keyframes sheet
        Sheet options: --cols 5 --tile 384 --per-sheet 30. Frames limit: --max-frames 1000.
        Sign-in: the app's settings are used; or --browser firefox / --cookies FILE / --no-cookies.
        Default output: ./_downloads/eyd/<title>_<id>/ (added to .gitignore). Cache: ~/.eyd/cache.
        """;

    public static async Task<int> Main(string[] argv)
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            var a = new Args(argv);
            if (a.Flag("help") || a.Command is "help" or "-h" or "--help")
            {
                Console.WriteLine(Help);
                return 0;
            }

            var result = a.Command switch
            {
                "search" => await SearchAsync(a),
                "info" => await InfoAsync(a),
                "get" or "download" => await GetAsync(a),
                "frames" => await FramesAsync(a),
                "transcript" or "subs" => await TranscriptAsync(a),
                "doctor" => await DoctorAsync(a),
                "cache" => CacheReport(),
                _ => throw new EydException($"Unknown command \"{a.Command}\". Run eyd help.", 2),
            };
            Console.WriteLine(result.ToJsonString(JsonOptions));
            return result["status"]?.GetValue<string>() == "choose" ? 3 : 0;
        }
        catch (EydException ex)
        {
            Console.WriteLine(new JsonObject { ["status"] = "error", ["error"] = ex.Message }.ToJsonString(JsonOptions));
            return ex.ExitCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine(new JsonObject { ["status"] = "error", ["error"] = ex.Message }.ToJsonString(JsonOptions));
            return 1;
        }
    }

    // ---------- commands ----------

    private static async Task<JsonObject> SearchAsync(Args a)
    {
        var query = Need(a.Input, "search needs some words");
        var hits = await YtDlp.SearchAsync(query, a.Int("limit") ?? 5);
        return new JsonObject { ["status"] = "ok", ["query"] = query, ["results"] = Hits(hits) };
    }

    private static async Task<JsonObject> InfoAsync(Args a)
    {
        var cookies = CookieSource.Resolve(a);
        var (choose, url, info, cacheDir) = await ResolveAsync(a, cookies);
        if (choose is not null)
            return choose;
        return new JsonObject
        {
            ["status"] = "ok",
            ["source"] = info!.DeepClone(),
            ["cached"] = new JsonArray(CachedMedia(cacheDir!).Select(f => (JsonNode)Path.GetFileName(f)!).ToArray()),
            ["infoFromCache"] = info["fromCache"]?.DeepClone(),
            ["url"] = url,
        };
    }

    private static async Task<JsonObject> GetAsync(Args a)
    {
        var cookies = CookieSource.Resolve(a);
        var (choose, url, info, cacheDir) = await ResolveAsync(a, cookies);
        if (choose is not null)
            return choose;

        var audio = a.Flag("audio-only");
        // Default: best up to 1080p. res=best (or max) lifts the cap.
        var res = a.Get("res") is "best" or "max" ? (int?)null : a.Int("res") ?? 1080;
        var fps = a.Int("fps");
        var duration = info!["duration"]?.GetValue<double>();
        var (start, end) = Range(a, duration);
        var section = start is not null || end is not null;
        var noCache = a.Flag("no-cache");
        CheckFrameBudget(a, info, start, end, fps);

        var mediaKey = audio ? "audio" : $"video_{res?.ToString(Inv) ?? "best"}_{fps?.ToString(Inv) ?? "any"}";
        var sectionKey = section ? $"{mediaKey}_{Ms(start ?? 0)}-{Ms(end ?? duration ?? 0)}" : mediaKey;
        var full = FindCached(cacheDir!, mediaKey);
        var cachedSection = section ? FindCached(cacheDir!, sectionKey) : null;

        string clip;
        string origin;
        if (!section)
        {
            if (full is not null && !noCache)
                (clip, origin) = (full, "cache");
            else
            {
                Delete(full);
                clip = await YtDlp.DownloadAsync(url!, cookies, Path.Combine(cacheDir!, mediaKey), res, fps, audio, null, null);
                origin = "download";
            }
        }
        else if (cachedSection is not null && !noCache)
            (clip, origin) = (cachedSection, "cache");
        else if (full is not null && !noCache)
        {
            clip = Path.Combine(cacheDir!, sectionKey + (audio ? ".mp3" : ".mp4"));
            Console.Error.WriteLine("eyd: cutting from the cached full video…");
            await Media.CutAsync(full, clip, start ?? 0, end, audio);
            origin = "cut from cached full video";
        }
        else if (a.Flag("full"))
        {
            Delete(full);
            full = await YtDlp.DownloadAsync(url!, cookies, Path.Combine(cacheDir!, mediaKey), res, fps, audio, null, null);
            clip = Path.Combine(cacheDir!, sectionKey + (audio ? ".mp3" : ".mp4"));
            await Media.CutAsync(full, clip, start ?? 0, end, audio);
            origin = "downloaded full video (cached), then cut";
        }
        else
        {
            Delete(cachedSection);
            clip = await YtDlp.DownloadAsync(url!, cookies, Path.Combine(cacheDir!, sectionKey), res, fps, audio, start, end);
            origin = "download (segment only)";
        }

        var (outDir, gitignore) = OutDir(a, info);
        var slug = Slug(info["title"]?.GetValue<string>() ?? "video", 40);
        var rangeTag = section ? $"_{Tag(start ?? 0)}-{Tag(end ?? duration ?? 0)}" : string.Empty;
        var outFile = Path.Combine(outDir, slug + rangeTag + Path.GetExtension(clip));
        if (!File.Exists(outFile) || new FileInfo(outFile).Length != new FileInfo(clip).Length)
            File.Copy(clip, outFile, true);

        var probe = await Media.ProbeAsync(outFile);
        var result = new JsonObject
        {
            ["status"] = "ok",
            ["source"] = Source(info),
            ["request"] = new JsonObject
            {
                ["res"] = res, ["fps"] = fps, ["start"] = start, ["end"] = end,
                ["audioOnly"] = audio, ["frames"] = a.Get("frames"), ["sheet"] = a.Flag("sheet"), ["subs"] = a.Flag("subs"),
            },
            ["file"] = new JsonObject
            {
                ["path"] = outFile,
                ["origin"] = origin,
                ["sizeMB"] = Math.Round(new FileInfo(outFile).Length / 1048576.0, 2),
                ["clipStartsAt"] = start ?? 0,
                ["clipStartsAtText"] = Media.Clock(start ?? 0),
            },
            ["media"] = ProbeJson(probe),
            ["notes"] = Notes(probe, res, fps),
            ["outDir"] = outDir,
            ["gitignore"] = gitignore,
            ["signIn"] = cookies.Kind,
        };

        if (!audio && probe.HasVideo && (a.Get("frames") is not null || a.Flag("sheet")))
            result["frames"] = await FramesJsonAsync(a, outFile, outDir, rangeTag.TrimStart('_'), probe, start ?? 0, info, null, null);

        if (a.Flag("subs"))
            result["transcript"] = await TranscriptJsonAsync(a, url!, cookies, cacheDir!, outDir, info, start, end, rangeTag);

        return result;
    }

    private static async Task<JsonObject> FramesAsync(Args a)
    {
        var file = Need(a.Input, "frames needs a video file path");
        if (!File.Exists(file))
            throw new EydException($"File not found: {file}", 2);
        file = Path.GetFullPath(file);
        var probe = await Media.ProbeAsync(file);
        if (!probe.HasVideo)
            throw new EydException("That file has no video stream.");
        var (start, end) = Range(a, probe.Duration);
        var outDir = a.Get("out") is { } o ? Path.GetFullPath(o) : Path.Combine(Path.GetDirectoryName(file)!, Path.GetFileNameWithoutExtension(file) + "_frames");
        Directory.CreateDirectory(outDir);
        var info = new JsonObject { ["title"] = Path.GetFileName(file), ["url"] = file };
        return new JsonObject
        {
            ["status"] = "ok",
            ["file"] = file,
            ["media"] = ProbeJson(probe),
            ["frames"] = await FramesJsonAsync(a, file, outDir, start is null && end is null ? string.Empty : $"{Tag(start ?? 0)}-{Tag(end ?? probe.Duration)}", probe, 0, info, start, end),
        };
    }

    private static async Task<JsonObject> TranscriptAsync(Args a)
    {
        var cookies = CookieSource.Resolve(a);
        var (choose, url, info, cacheDir) = await ResolveAsync(a, cookies);
        if (choose is not null)
            return choose;
        var (start, end) = Range(a, info!["duration"]?.GetValue<double>());
        var (outDir, gitignore) = OutDir(a, info);
        var rangeTag = start is not null || end is not null ? $"_{Tag(start ?? 0)}-{Tag(end ?? 0)}" : string.Empty;
        var t = await TranscriptJsonAsync(a, url!, cookies, cacheDir!, outDir, info, start, end, rangeTag);
        return new JsonObject { ["status"] = "ok", ["source"] = Source(info), ["transcript"] = t, ["gitignore"] = gitignore };
    }

    private static async Task<JsonObject> DoctorAsync(Args a) => new()
    {
        ["status"] = "ok",
        ["eyd"] = typeof(Program).Assembly.GetName().Version?.ToString(3),
        ["tools"] = new JsonObject
        {
            ["yt-dlp"] = new JsonObject { ["path"] = Tools.Find("yt-dlp"), ["version"] = await Tools.VersionAsync("yt-dlp", "--version") },
            ["ffmpeg"] = new JsonObject { ["path"] = Tools.Find("ffmpeg"), ["version"] = await Tools.VersionAsync("ffmpeg", "-version") },
            ["ffprobe"] = new JsonObject { ["path"] = Tools.Find("ffprobe"), ["version"] = await Tools.VersionAsync("ffprobe", "-version") },
            ["qjs"] = new JsonObject { ["path"] = Tools.Find("qjs") },
        },
        ["cacheDir"] = CacheRoot,
        ["signIn"] = CookieSource.Resolve(a).Kind,
    };

    private static JsonObject CacheReport()
    {
        var videos = new JsonArray();
        long total = 0;
        if (Directory.Exists(CacheRoot))
            foreach (var dir in Directory.GetDirectories(CacheRoot))
            {
                var files = Directory.GetFiles(dir);
                var size = files.Sum(f => new FileInfo(f).Length);
                total += size;
                string? title = null;
                var infoPath = Path.Combine(dir, "info.json");
                if (File.Exists(infoPath))
                    title = JsonNode.Parse(File.ReadAllText(infoPath))?["title"]?.GetValue<string>();
                videos.Add(new JsonObject
                {
                    ["dir"] = dir, ["title"] = title, ["sizeMB"] = Math.Round(size / 1048576.0, 1),
                    ["files"] = new JsonArray(files.Select(f => (JsonNode)Path.GetFileName(f)!).ToArray()),
                });
            }
        return new JsonObject
        {
            ["status"] = "ok", ["cacheDir"] = CacheRoot, ["totalMB"] = Math.Round(total / 1048576.0, 1), ["videos"] = videos,
            ["note"] = "Delete a folder here to free space; eyd downloads it again when needed.",
        };
    }

    // ---------- pieces ----------

    private static async Task<JsonObject> FramesJsonAsync(
        Args a, string file, string outDir, string baseName, VideoProbe probe, double sourceOffset, JsonObject info,
        double? rangeStart, double? rangeEnd)
    {
        var perSheet = a.Int("per-sheet") ?? 30;
        var mode = a.Get("frames")?.ToLowerInvariant();
        if (mode is null or "sheet")
        {
            // A sheet without a frame mode: about one sheet's worth of evenly spaced frames
            var span = (rangeEnd ?? probe.Duration) - (rangeStart ?? 0);
            var count = probe.Fps > 0 && span > 0 ? span * probe.Fps : probe.FrameCount;
            mode = $"every:{Math.Max(1, (int)Math.Ceiling(count / perSheet))}";
        }
        else if (mode is "every-frame")
            mode = "all";
        else if (mode.StartsWith("every", StringComparison.Ordinal) && !mode.Contains(':'))
            mode = "every:" + mode[5..].TrimStart('=', '-', '_');

        var tag = mode.Replace(':', '-');
        var suffix = baseName.Length > 0 ? "_" + baseName : string.Empty;
        var dir = Path.Combine(outDir, $"frames_{tag}{suffix}");
        Console.Error.WriteLine($"eyd: extracting frames ({mode})…");
        var frames = await Media.ExtractFramesAsync(file, mode, dir, sourceOffset, probe.Fps, a.Int("max-frames") ?? 1000, rangeStart, rangeEnd);

        var list = new JsonArray(frames.Select(f => (JsonNode)new JsonObject
        {
            ["index"] = f.Index, ["time"] = f.Time, ["sourceTime"] = f.SourceTime, ["sourceTimeText"] = Media.Clock(f.SourceTime),
            ["sourceFrame"] = f.SourceFrame, ["key"] = f.Key, ["path"] = f.Path,
        }).ToArray());
        var framesJson = Path.Combine(dir, "frames.json");
        File.WriteAllText(framesJson, new JsonObject
        {
            ["file"] = file, ["mode"] = mode, ["media"] = ProbeJson(probe), ["clipStartsAt"] = sourceOffset, ["frames"] = list.DeepClone(),
        }.ToJsonString(JsonOptions));

        var result = new JsonObject
        {
            ["mode"] = mode,
            ["count"] = frames.Count,
            ["dir"] = dir,
            ["framesJson"] = framesJson,
            ["fps"] = probe.Fps,
            ["fpsRational"] = probe.FpsRational,
            ["meaning"] = "index = frame number in the clip (0-based); time = seconds into the clip; sourceTime/sourceFrame = position in the original video",
        };
        if (frames.Count <= 60)
            result["list"] = list;

        if (a.Flag("sheet") || a.Get("frames") is "sheet")
        {
            var sheets = ContactSheet.Build(frames, Path.Combine(outDir, $"sheet_{tag}{suffix}"),
                info["title"]?.GetValue<string>() ?? baseName, info["url"]?.GetValue<string>() ?? file,
                probe, mode, sourceOffset, a.Int("cols") ?? 5, a.Int("tile") ?? 384, perSheet);
            result["sheets"] = new JsonArray(sheets.Select(s => (JsonNode)s).ToArray());
        }
        return result;
    }

    private static async Task<JsonObject> TranscriptJsonAsync(
        Args a, string url, CookieSource cookies, string cacheDir, string outDir, JsonObject info,
        double? start, double? end, string rangeTag)
    {
        var lang = a.Get("lang") ?? "en";
        var vtt = Directory.GetFiles(cacheDir, $"subs_{lang}.*.vtt")
            .OrderBy(f => Path.GetFileName(f).Contains("-orig", StringComparison.Ordinal) ? 1 : 0)
            .FirstOrDefault();
        if (vtt is null || a.Flag("no-cache"))
        {
            Console.Error.WriteLine("eyd: getting subtitles…");
            vtt = await YtDlp.SubtitlesAsync(url, cookies, Path.Combine(cacheDir, $"subs_{lang}"), lang);
        }
        if (vtt is null)
            return new JsonObject { ["found"] = false, ["language"] = lang, ["note"] = "No subtitles or automatic captions in that language." };

        var segments = Transcript.ParseVtt(vtt)
            .Where(s => (start is null || s.End > start) && (end is null || s.Start < end))
            .ToList();
        var language = Path.GetFileName(vtt).Split('.')[^2];
        var (json, txt) = Transcript.Write(segments, Path.Combine(outDir, $"transcript_{language}{rangeTag}"), language, Source(info));
        return new JsonObject
        {
            ["found"] = true, ["language"] = language, ["segments"] = segments.Count, ["json"] = json, ["txt"] = txt,
            ["preview"] = new JsonArray(segments.Take(5).Select(s => (JsonNode)$"[{Media.Clock(s.Start)}] {s.Text}").ToArray()),
        };
    }

    /// <summary>URL → info (cached by URL so a re-measure needs no network). Words → search, and ask unless --first.</summary>
    private static async Task<(JsonObject? Choose, string? Url, JsonObject? Info, string? CacheDir)> ResolveAsync(Args a, CookieSource cookies)
    {
        var input = Need(a.Input, $"{a.Command} needs a link or a video name");
        var url = input;
        if (!YtDlp.IsUrl(input))
        {
            var hits = await YtDlp.SearchAsync(input, a.Int("limit") ?? 5);
            if (hits.Count == 0)
                throw new EydException($"No videos found for \"{input}\".");
            if (!a.Flag("first"))
                return (new JsonObject
                {
                    ["status"] = "choose", ["query"] = input, ["results"] = Hits(hits),
                    ["next"] = "Ask the user which one, then run the same command with that url.",
                }, null, null, null);
            url = hits[0].Url;
        }

        var index = LoadIndex();
        if (!a.Flag("no-cache") && index.TryGetPropertyValue(url, out var known) && known?.GetValue<string>() is { } d)
        {
            var infoPath = Path.Combine(CacheRoot, d, "info.json");
            if (File.Exists(infoPath) && JsonNode.Parse(File.ReadAllText(infoPath)) is JsonObject cached)
            {
                cached["fromCache"] = true;
                return (null, url, cached, Path.Combine(CacheRoot, d));
            }
        }

        Console.Error.WriteLine("eyd: reading video details…");
        var info = await YtDlp.InfoAsync(url, cookies);
        var dirName = Slug($"{info["site"]?.GetValue<string>() ?? "web"}-{info["id"]?.GetValue<string>() ?? Guid.NewGuid().ToString("N")[..8]}", 80);
        var cacheDir = Path.Combine(CacheRoot, dirName);
        Directory.CreateDirectory(cacheDir);
        File.WriteAllText(Path.Combine(cacheDir, "info.json"), info.ToJsonString(JsonOptions));
        index[url] = dirName;
        if (info["url"]?.GetValue<string>() is { } canonical)
            index[canonical] = dirName;
        File.WriteAllText(IndexPath, index.ToJsonString(JsonOptions));
        info["fromCache"] = false;
        return (null, url, info, cacheDir);
    }

    /// <summary>Refuses frames=all / every:N on long spans before anything is downloaded.</summary>
    private static void CheckFrameBudget(Args a, JsonObject info, double? start, double? end, int? fps)
    {
        var mode = a.Get("frames")?.ToLowerInvariant();
        if (mode is null or "keyframes" or "key" or "sheet")
            return;
        var every = 1;
        if (mode != "all" && mode != "every-frame")
        {
            var digits = new string(mode.Where(char.IsDigit).ToArray());
            if (!int.TryParse(digits, NumberStyles.Integer, Inv, out every) || every < 1)
                return;
        }
        var duration = info["duration"]?.GetValue<double>() ?? 0;
        var span = (end ?? duration) - (start ?? 0);
        var rate = fps ?? (info["maxFps"]?.GetValue<double>() is { } m and > 0 ? m : 60);
        var estimate = (int)Math.Ceiling(span * rate / every);
        var max = a.Int("max-frames") ?? 1000;
        if (estimate > max)
            throw new EydException(
                $"That would extract about {estimate} frames (limit {max}). Use frames=every:N, a shorter start/end, or max-frames=N. Nothing was downloaded.", 2);
    }

    private static (double? Start, double? End) Range(Args a, double? duration)
    {
        var start = a.Time("start");
        var end = a.Time("end");
        if (start is null && end is null)
            return (null, null);
        start ??= 0;
        if (duration is { } d and > 0)
        {
            if (start >= d)
                throw new EydException($"start is past the end of the video ({Media.Clock(d)})", 2);
            if (end is null || end > d)
                end = d;
        }
        if (end is not null && end <= start)
            throw new EydException("end must be after start", 2);
        return (start, end);
    }

    private static (string Dir, string Gitignore) OutDir(Args a, JsonObject info)
    {
        if (a.Get("out") is { } custom)
        {
            var d = Path.GetFullPath(custom);
            Directory.CreateDirectory(d);
            return (d, "not changed (custom --out)");
        }

        var cwd = Directory.GetCurrentDirectory();
        var name = Slug($"{info["title"]?.GetValue<string>() ?? "video"}_{info["id"]?.GetValue<string>() ?? "x"}", 90);
        var dir = Path.Combine(cwd, "_downloads", "eyd", name);
        Directory.CreateDirectory(dir);
        return (dir, a.Flag("no-gitignore") ? "skipped (--no-gitignore)" : EnsureGitignore(cwd));
    }

    /// <summary>Keeps _downloads/ out of git in the repository the command runs in.</summary>
    private static string EnsureGitignore(string cwd)
    {
        var dir = new DirectoryInfo(cwd);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, ".git")) && !File.Exists(Path.Combine(dir.FullName, ".git")))
            dir = dir.Parent;
        if (dir is null)
            return "not a git repository";

        var path = Path.Combine(dir.FullName, ".gitignore");
        var lines = File.Exists(path) ? File.ReadAllLines(path) : [];
        if (lines.Any(l => l.Trim().TrimStart('/').TrimEnd('/') is "_downloads" or "_downloads/*" or "_downloads/**"))
            return "already ignored: " + path;
        var text = File.Exists(path) ? File.ReadAllText(path) : string.Empty;
        var prefix = text.Length == 0 ? string.Empty : (text.EndsWith('\n') ? string.Empty : Environment.NewLine) + Environment.NewLine;
        File.AppendAllText(path, $"{prefix}# Downloads from the EYD tool (never commit videos or frames){Environment.NewLine}_downloads/{Environment.NewLine}");
        return "added _downloads/ to " + path;
    }

    // ---------- helpers ----------

    private static string CacheRoot =>
        Environment.GetEnvironmentVariable("EYD_CACHE") is { Length: > 0 } c
            ? c
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".eyd", "cache");

    private static string IndexPath => Path.Combine(CacheRoot, "index.json");

    private static JsonObject LoadIndex()
    {
        Directory.CreateDirectory(CacheRoot);
        try
        {
            return File.Exists(IndexPath) && JsonNode.Parse(File.ReadAllText(IndexPath)) is JsonObject o ? o : [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static IEnumerable<string> CachedMedia(string dir) =>
        Directory.GetFiles(dir).Where(f => Path.GetExtension(f) is ".mp4" or ".mkv" or ".webm" or ".mp3" or ".m4a");

    private static string? FindCached(string dir, string key) =>
        CachedMedia(dir).FirstOrDefault(f => Path.GetFileNameWithoutExtension(f) == key);

    private static void Delete(string? file)
    {
        if (file is not null && File.Exists(file))
            File.Delete(file);
    }

    private static JsonObject Source(JsonObject info) => new()
    {
        ["url"] = info["url"]?.DeepClone(),
        ["id"] = info["id"]?.DeepClone(),
        ["site"] = info["site"]?.DeepClone(),
        ["title"] = info["title"]?.DeepClone(),
        ["channel"] = info["channel"]?.DeepClone(),
        ["duration"] = info["duration"]?.DeepClone(),
        ["durationText"] = info["durationText"]?.DeepClone(),
    };

    private static JsonObject ProbeJson(VideoProbe p) => new()
    {
        ["fps"] = p.Fps,
        ["fpsRational"] = p.FpsRational,
        ["avgFps"] = p.AvgFps,
        ["width"] = p.Width,
        ["height"] = p.Height,
        ["resolution"] = p.HasVideo ? $"{p.Width}x{p.Height}" : null,
        ["duration"] = p.Duration,
        ["durationText"] = Media.Short(p.Duration),
        ["frameCount"] = p.FrameCount,
        ["videoCodec"] = p.VideoCodec,
        ["audioCodec"] = p.AudioCodec,
        ["measuredBy"] = "ffprobe",
    };

    private static JsonArray Notes(VideoProbe p, int? res, int? fps)
    {
        var notes = new JsonArray();
        if (res is { } r && p.HasVideo && p.Height < r)
            notes.Add($"Asked for {r}p; the best available was {p.Height}p.");
        if (fps is { } f && p.HasVideo && p.Fps + 0.5 < f)
            notes.Add($"Asked for {f} fps; the best available was {p.Fps:0.###} fps.");
        if (p.HasVideo && Math.Abs(p.Fps - p.AvgFps) > 0.01 && p.AvgFps > 0)
            notes.Add("Frame rate is variable (fps vs avgFps differ): count frames by index, not by time × fps.");
        return notes;
    }

    private static JsonArray Hits(List<SearchHit> hits) =>
        new(hits.Select(h => (JsonNode)new JsonObject
        {
            ["rank"] = h.Rank, ["title"] = h.Title, ["channel"] = h.Channel,
            ["duration"] = h.Duration is { } d ? Media.Short(d) : null, ["views"] = h.Views, ["url"] = h.Url,
        }).ToArray());

    private static string Need(string value, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new EydException(message, 2) : value;

    private static string Ms(double seconds) => ((long)Math.Round(seconds * 1000)).ToString(Inv);

    private static string Tag(double seconds) => Media.Clock(seconds).Replace(':', '.').Replace(".000", string.Empty);

    private static string Slug(string text, int max = 60)
    {
        var s = SlugRegex().Replace(text, "-").Trim('-', '.', ' ');
        if (s.Length == 0)
            s = "video";
        return s.Length > max ? s[..max].TrimEnd('-', '.') : s;
    }

    [GeneratedRegex(@"[^\p{L}\p{N}._-]+")]
    private static partial Regex SlugRegex();
}
