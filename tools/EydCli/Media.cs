using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Eyd;

internal sealed record VideoProbe(
    bool HasVideo,
    bool HasAudio,
    int Width,
    int Height,
    string FpsRational,
    double Fps,
    string AvgFpsRational,
    double AvgFps,
    double Duration,
    long FrameCount,
    string? VideoCodec,
    string? AudioCodec,
    long SizeBytes);

internal sealed record FrameInfo(int Index, double Time, double SourceTime, long SourceFrame, bool Key, string Path);

/// <summary>ffprobe / ffmpeg work on a local file: metadata, frame list, frame extraction, cuts.</summary>
internal static partial class Media
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static async Task<VideoProbe> ProbeAsync(string file)
    {
        var r = await Tools.RunAsync(Tools.Ffprobe,
        [
            "-v", "error", "-count_packets",
            "-show_entries",
            "stream=codec_type,codec_name,width,height,r_frame_rate,avg_frame_rate,nb_read_packets:format=duration,size",
            "-of", "json", file,
        ]);
        if (r.ExitCode != 0)
            throw new EydException("ffprobe could not read the file: " + r.StdErr.Trim());

        using var doc = JsonDocument.Parse(r.StdOut);
        var streams = doc.RootElement.GetProperty("streams").EnumerateArray().ToList();
        var v = streams.FirstOrDefault(s => Str(s, "codec_type") == "video");
        var a = streams.FirstOrDefault(s => Str(s, "codec_type") == "audio");
        var hasV = v.ValueKind == JsonValueKind.Object;
        var format = doc.RootElement.GetProperty("format");
        var rate = hasV ? Str(v, "r_frame_rate") ?? "0/1" : "0/1";
        var avg = hasV ? Str(v, "avg_frame_rate") ?? "0/1" : "0/1";

        return new VideoProbe(
            hasV,
            a.ValueKind == JsonValueKind.Object,
            hasV ? Int(v, "width") : 0,
            hasV ? Int(v, "height") : 0,
            rate,
            Round(Rational(rate)),
            avg,
            Round(Rational(avg)),
            Round(Dbl(Str(format, "duration"))),
            hasV ? (long)Dbl(Str(v, "nb_read_packets")) : 0,
            hasV ? Str(v, "codec_name") : null,
            a.ValueKind == JsonValueKind.Object ? Str(a, "codec_name") : null,
            (long)Dbl(Str(format, "size")));
    }

    /// <summary>Presentation-order timestamps and keyframe flags, from packets (no decoding, fast).</summary>
    public static async Task<List<(double Pts, bool Key)>> PacketTimesAsync(string file)
    {
        var r = await Tools.RunAsync(Tools.Ffprobe,
        [
            "-v", "error", "-select_streams", "v:0", "-show_entries", "packet=pts_time,flags", "-of", "csv=p=0", file,
        ]);
        if (r.ExitCode != 0)
            throw new EydException("ffprobe could not list frames: " + r.StdErr.Trim());

        var list = new List<(double, bool)>();
        foreach (var line in r.StdOut.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var parts = line.Split(',');
            if (parts.Length < 2 || !double.TryParse(parts[0], NumberStyles.Float, Inv, out var pts))
                continue;
            list.Add((pts, parts[1].Contains('K')));
        }
        list.Sort((x, y) => x.Item1.CompareTo(y.Item1));
        return list;
    }

    /// <summary>
    /// mode: keyframes | all | every:N. Times are relative to the clip's first frame;
    /// sourceOffset is where the clip starts in the original video.
    /// </summary>
    public static async Task<List<FrameInfo>> ExtractFramesAsync(
        string file, string mode, string dir, double sourceOffset, double sourceFps, int maxFrames,
        double? rangeStart = null, double? rangeEnd = null)
    {
        var packets = await PacketTimesAsync(file);
        if (packets.Count == 0)
            throw new EydException("The file has no video frames.");
        var t0 = packets[0].Pts;

        string? select;
        int expected;
        var inRange = packets.Where(p => (rangeStart is null || p.Pts - t0 >= rangeStart - 1e-6)
                                         && (rangeEnd is null || p.Pts - t0 <= rangeEnd + 1e-6)).ToList();
        switch (mode)
        {
            case "keyframes" or "key":
                select = "eq(key,1)";
                expected = inRange.Count(p => p.Key);
                break;
            case "all":
                select = null;
                expected = inRange.Count;
                break;
            default:
                var m = EveryRegex().Match(mode);
                if (!m.Success)
                    throw new EydException("frames must be keyframes, all, or every:N (e.g. every:5)", 2);
                var n = int.Parse(m.Groups[1].Value, Inv);
                select = $"not(mod(n,{n}))";
                expected = (inRange.Count + n - 1) / n;
                mode = $"every:{n}";
                break;
        }
        if (expected > maxFrames)
            throw new EydException(
                $"That would extract {expected} frames (limit {maxFrames}). Use frames=every:N, a shorter start/end, or max-frames=N.", 2);

        if (rangeStart is not null || rangeEnd is not null)
        {
            var s = (t0 + (rangeStart ?? 0)).ToString("0.######", Inv);
            var e = (t0 + (rangeEnd ?? 1e9)).ToString("0.######", Inv);
            select = select is null ? $"between(t,{s},{e})" : $"between(t,{s},{e})*{select}";
        }

        Directory.CreateDirectory(dir);
        foreach (var old in Directory.GetFiles(dir, "*.jpg"))
            File.Delete(old);

        var filter = (select is null ? string.Empty : $"select='{select}',") + "showinfo";
        var tmpPattern = Path.Combine(dir, "tmp_%06d.jpg");
        var r = await Tools.RunAsync(Tools.Ffmpeg,
        [
            "-hide_banner", "-nostdin", "-y", "-i", file, "-map", "0:v:0", "-vf", filter, "-fps_mode", "vfr",
            "-q:v", "2", tmpPattern,
        ]);
        if (r.ExitCode != 0)
            throw new EydException("ffmpeg could not extract frames: " + LastLines(r.StdErr));

        var times = ShowInfoRegex().Matches(r.StdErr)
            .Select(x => double.Parse(x.Groups[1].Value, Inv))
            .ToList();
        var outputs = Directory.GetFiles(dir, "tmp_*.jpg").Order(StringComparer.Ordinal).ToList();

        var frames = new List<FrameInfo>();
        for (var i = 0; i < outputs.Count; i++)
        {
            var pts = i < times.Count ? times[i] : double.NaN;
            var index = double.IsNaN(pts) ? i : NearestIndex(packets, pts);
            var time = Round((double.IsNaN(pts) ? packets[index].Pts : pts) - t0);
            var source = Round(sourceOffset + time);
            var name = $"f{index:D6}_t{time.ToString("0000.000", Inv)}.jpg";
            var final = Path.Combine(dir, name);
            File.Move(outputs[i], final, true);
            frames.Add(new FrameInfo(index, time, source, (long)Math.Round(source * sourceFps), packets[index].Key, final));
        }
        return frames;
    }

    /// <summary>Frame-accurate cut (re-encoded, every frame kept as-is with passthrough timing).</summary>
    public static async Task CutAsync(string input, string output, double start, double? end, bool audioOnly)
    {
        var args = new List<string> { "-hide_banner", "-nostdin", "-y", "-ss", start.ToString("0.###", Inv) };
        if (end is { } e)
            args.AddRange(["-to", e.ToString("0.###", Inv)]);
        args.AddRange(["-i", input]);
        if (audioOnly)
            args.AddRange(["-vn", "-c:a", "libmp3lame", "-q:a", "2"]);
        else
            args.AddRange(
            [
                "-map", "0:v:0?", "-map", "0:a:0?", "-c:v", "libx264", "-preset", "veryfast", "-crf", "16",
                "-pix_fmt", "yuv420p", "-fps_mode", "passthrough", "-c:a", "aac", "-b:a", "192k",
                "-movflags", "+faststart",
            ]);
        args.Add(output);
        var r = await Tools.RunAsync(Tools.Ffmpeg, args);
        if (r.ExitCode != 0)
            throw new EydException("ffmpeg could not cut the clip: " + LastLines(r.StdErr));
    }

    public static string Clock(double seconds)
    {
        var ts = TimeSpan.FromSeconds(Math.Max(0, seconds));
        return ts.TotalHours >= 1
            ? ts.ToString(@"h\:mm\:ss\.fff", Inv)
            : ts.ToString(@"m\:ss\.fff", Inv);
    }

    /// <summary>Clock without milliseconds when they are zero (durations, search results).</summary>
    public static string Short(double seconds)
    {
        var c = Clock(seconds);
        return c.EndsWith(".000", StringComparison.Ordinal) ? c[..^4] : c;
    }

    private static int NearestIndex(List<(double Pts, bool Key)> packets, double pts)
    {
        int lo = 0, hi = packets.Count - 1;
        while (lo < hi)
        {
            var mid = (lo + hi) / 2;
            if (packets[mid].Pts < pts)
                lo = mid + 1;
            else
                hi = mid;
        }
        if (lo > 0 && Math.Abs(packets[lo - 1].Pts - pts) < Math.Abs(packets[lo].Pts - pts))
            lo--;
        return lo;
    }

    public static string LastLines(string text, int count = 3) =>
        string.Join(" | ", text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).TakeLast(count));

    private static double Round(double v) => Math.Round(v, 3);

    private static double Rational(string r)
    {
        var p = r.Split('/');
        var num = Dbl(p[0]);
        var den = p.Length > 1 ? Dbl(p[1]) : 1;
        return den == 0 ? 0 : num / den;
    }

    private static string? Str(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v)
            ? v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString()
            : null;

    private static int Int(JsonElement e, string name) => (int)Dbl(Str(e, name));

    private static double Dbl(string? s) =>
        double.TryParse(s, NumberStyles.Float, Inv, out var d) ? d : 0;

    [GeneratedRegex(@"^every[:=]?(\d+)$")]
    private static partial Regex EveryRegex();

    [GeneratedRegex(@"Parsed_showinfo.*?\bn:\s*\d+\s+pts:\s*-?\d+\s+pts_time:(-?[\d.]+)")]
    private static partial Regex ShowInfoRegex();
}
