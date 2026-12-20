using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eyd;

/// <summary>
/// ~/.eyd/cache: one folder per video. Each use stamps last-used.txt; cleanup removes whole videos,
/// longest-unused first, and never the one the current command uses. Only ever touches this folder
/// (never _downloads/): deleting from it only means a re-download later.
/// </summary>
internal static partial class CacheStore
{
    private const long DefaultMaxBytes = 10L * 1024 * 1024 * 1024;
    private const string LastUsedFile = "last-used.txt";

    public static string Root =>
        Environment.GetEnvironmentVariable("EYD_CACHE") is { Length: > 0 } c
            ? c
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".eyd", "cache");

    public static string IndexPath => Path.Combine(Root, "index.json");

    /// <summary>EYD_CACHE_MAX ("10GB", "500MB", "0" = no limit), default 10 GB.</summary>
    public static long MaxBytes =>
        Environment.GetEnvironmentVariable("EYD_CACHE_MAX") is { Length: > 0 } v && TryParseSize(v, out var b) ? b : DefaultMaxBytes;

    public static void Touch(string videoDir)
    {
        try
        {
            File.WriteAllText(Path.Combine(videoDir, LastUsedFile), DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
        }
        catch (IOException)
        {
            // Only affects cleanup order
        }
    }

    private sealed record Entry(string Dir, string? Title, long Bytes, DateTime LastUsed, int Files);

    private static List<Entry> Entries()
    {
        var list = new List<Entry>();
        if (!Directory.Exists(Root))
            return list;
        foreach (var dir in Directory.GetDirectories(Root))
        {
            var files = Directory.GetFiles(dir, "*", SearchOption.AllDirectories);
            string? title = null;
            try
            {
                var infoPath = Path.Combine(dir, "info.json");
                if (File.Exists(infoPath))
                    title = JsonNode.Parse(File.ReadAllText(infoPath))?["title"]?.GetValue<string>();
            }
            catch (Exception)
            {
                // Title is only for the report
            }
            list.Add(new Entry(dir, title, files.Sum(f => new FileInfo(f).Length), LastUsed(dir), files.Length));
        }
        return list;
    }

    private static DateTime LastUsed(string dir)
    {
        var stamp = Path.Combine(dir, LastUsedFile);
        if (File.Exists(stamp) && DateTime.TryParse(File.ReadAllText(stamp).Trim(), CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var t))
            return t.ToUniversalTime();
        return Directory.GetLastWriteTimeUtc(dir);
    }

    public static JsonObject Report()
    {
        var entries = Entries().OrderByDescending(e => e.Bytes).ToList();
        var total = entries.Sum(e => e.Bytes);
        var max = MaxBytes;
        return new JsonObject
        {
            ["status"] = "ok",
            ["cacheDir"] = Root,
            ["total"] = Size(total),
            ["limit"] = max > 0 ? Size(max) : "none",
            ["percentOfLimit"] = max > 0 ? Math.Round(100.0 * total / max, 1) : null,
            ["videos"] = new JsonArray(entries.Select(e => (JsonNode)new JsonObject
            {
                ["title"] = e.Title,
                ["size"] = Size(e.Bytes),
                ["lastUsed"] = e.LastUsed.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + " UTC",
                ["files"] = e.Files,
                ["dir"] = e.Dir,
            }).ToArray()),
            ["howToClean"] = "eyd cache clean --older-than 30d | --max 5GB | --all  (limit: EYD_CACHE_MAX, default 10GB)",
        };
    }

    /// <summary>eyd cache clean [--older-than 30d] [--max 5GB] [--all].</summary>
    public static JsonObject Clean(Args a)
    {
        var all = a.Flag("all");
        TimeSpan? olderThan = a.Get("older-than") is { } o ? ParseAge(o) : null;
        long? max = null;
        if (a.Get("max") is { } m)
            max = TryParseSize(m, out var b) ? b : throw new EydException("--max must be a size like 5GB or 500MB", 2);
        if (!all && olderThan is null && max is null)
            throw new EydException("Say what to remove: --older-than 30d, --max 5GB or --all", 2);

        var removed = new List<Entry>();
        foreach (var e in Entries().OrderBy(e => e.LastUsed))
            if (all || (olderThan is { } age && DateTime.UtcNow - e.LastUsed > age))
                if (Remove(e))
                    removed.Add(e);
        if (max is { } limit)
            removed.AddRange(ShrinkTo(limit, protect: null));

        return Result(removed, "manual clean");
    }

    /// <summary>After each get: trim to the limit, longest-unused first, never the video in use.</summary>
    public static JsonObject? EnforceLimit(string protect)
    {
        var max = MaxBytes;
        if (max <= 0)
            return null;
        var removed = ShrinkTo(max, protect);
        return removed.Count == 0 ? null : Result(removed, $"cache was over its {Size(max)} limit");
    }

    private static List<Entry> ShrinkTo(long limit, string? protect)
    {
        var removed = new List<Entry>();
        var entries = Entries();
        var total = entries.Sum(e => e.Bytes);
        foreach (var e in entries.OrderBy(e => e.LastUsed))
        {
            if (total <= limit)
                break;
            if (protect is not null && string.Equals(Path.GetFullPath(e.Dir), Path.GetFullPath(protect), StringComparison.OrdinalIgnoreCase))
                continue;
            if (Remove(e))
            {
                removed.Add(e);
                total -= e.Bytes;
            }
        }
        return removed;
    }

    private static bool Remove(Entry e)
    {
        // Safety: only direct subfolders of the cache root
        var root = Path.GetFullPath(Root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var dir = Path.GetFullPath(e.Dir);
        if (!dir.StartsWith(root, StringComparison.OrdinalIgnoreCase) || Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar)) + Path.DirectorySeparatorChar != root)
            return false;
        try
        {
            Directory.Delete(dir, true);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static JsonObject Result(List<Entry> removed, string reason)
    {
        PruneIndex();
        var left = Entries().Sum(e => e.Bytes);
        return new JsonObject
        {
            ["status"] = "ok",
            ["reason"] = reason,
            ["removed"] = new JsonArray(removed.Select(e => (JsonNode)new JsonObject
            {
                ["title"] = e.Title, ["size"] = Size(e.Bytes), ["lastUsed"] = e.LastUsed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            }).ToArray()),
            ["freed"] = Size(removed.Sum(e => e.Bytes)),
            ["cacheNow"] = Size(left),
        };
    }

    /// <summary>Drops index.json entries whose folder is gone.</summary>
    private static void PruneIndex()
    {
        try
        {
            if (!File.Exists(IndexPath) || JsonNode.Parse(File.ReadAllText(IndexPath)) is not JsonObject index)
                return;
            foreach (var key in index.Select(p => p.Key).ToList())
                if (index[key]?.GetValue<string>() is not { } d || !Directory.Exists(Path.Combine(Root, d)))
                    index.Remove(key);
            File.WriteAllText(IndexPath, index.ToJsonString(Program.JsonOptions));
        }
        catch (Exception)
        {
            // A stale entry only costs one fresh info lookup
        }
    }

    public static string Size(long bytes) =>
        bytes >= 1L << 30 ? $"{bytes / (double)(1L << 30):0.##} GB" : $"{bytes / (double)(1L << 20):0.#} MB";

    /// <summary>"10GB", "500MB", "1.5T", "0"; a bare number means GB.</summary>
    public static bool TryParseSize(string text, out long bytes)
    {
        bytes = 0;
        var m = SizeRegex().Match(text.Trim());
        if (!m.Success || !double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var n))
            return false;
        var unit = m.Groups[2].Value.ToUpperInvariant();
        var mult = unit switch
        {
            "K" or "KB" => 1L << 10,
            "M" or "MB" => 1L << 20,
            "T" or "TB" => 1L << 40,
            _ => 1L << 30,
        };
        bytes = (long)(n * mult);
        return true;
    }

    /// <summary>"30d", "12h", "2w", "45m"; a bare number means days.</summary>
    private static TimeSpan ParseAge(string text)
    {
        var m = AgeRegex().Match(text.Trim());
        if (!m.Success)
            throw new EydException("--older-than must look like 30d, 12h or 2w", 2);
        var n = double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        return m.Groups[2].Value.ToLowerInvariant() switch
        {
            "h" => TimeSpan.FromHours(n),
            "w" => TimeSpan.FromDays(n * 7),
            "m" => TimeSpan.FromMinutes(n),
            _ => TimeSpan.FromDays(n),
        };
    }

    [GeneratedRegex(@"^([\d.]+)\s*([kKmMgGtT][bB]?)?$")]
    private static partial Regex SizeRegex();

    [GeneratedRegex(@"^([\d.]+)\s*([dDhHwWmM]?)$")]
    private static partial Regex AgeRegex();
}
