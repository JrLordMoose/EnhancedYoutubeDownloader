using System.Diagnostics;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eyd;

/// <summary>
/// Picks the newest yt-dlp (eyd's own copy or the installed app's, which the app keeps updated),
/// updates eyd's copy with yt-dlp -U, and says when it is getting old.
/// Versions are cached in ~/.eyd/tool-versions.json by path, size and date, so a run stays fast.
/// </summary>
internal static partial class YtDlpTool
{
    private static string Ext => OperatingSystem.IsWindows() ? ".exe" : string.Empty;
    private static string? _chosen;

    /// <summary>Notes for the result JSON (an automatic update, an old yt-dlp).</summary>
    public static List<string> Notes { get; } = [];

    /// <summary>eyd's own copy: the one next to eyd.exe (what `eyd update` updates).</summary>
    public static string OwnCopy => Path.Combine(AppContext.BaseDirectory, "yt-dlp" + Ext);

    private static string AppCopy => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Programs", "Enhanced YouTube Downloader", "yt-dlp" + Ext);

    private static string VersionsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".eyd", "tool-versions.json");

    public static string Chosen => _chosen ??= Choose();

    public static void Forget() => _chosen = null;

    private static string Choose()
    {
        // EYD_TOOLS_DIR is an explicit choice: no comparing
        if (Environment.GetEnvironmentVariable("EYD_TOOLS_DIR") is { Length: > 0 } custom
            && Path.Combine(custom, "yt-dlp" + Ext) is var forced && File.Exists(forced))
            return forced;

        var candidates = new[] { OwnCopy, OperatingSystem.IsWindows() ? AppCopy : null }
            .Where(p => p is not null && File.Exists(p))
            .Select(p => p!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (candidates.Count == 0)
            return Tools.Find("yt-dlp") ?? throw new EydException(
                "yt-dlp was not found. Run tools/EydCli/install.ps1, install the app, or set EYD_TOOLS_DIR.");

        return candidates
            .OrderByDescending(p => Parse(VersionOf(p)) ?? new Version(0, 0))
            .ThenBy(p => p == OwnCopy ? 0 : 1)
            .First();
    }

    /// <summary>Version string ("2026.11.23"), cached by path + size + last write time.</summary>
    public static string VersionOf(string path)
    {
        var info = new FileInfo(path);
        var stamp = $"{info.Length}:{info.LastWriteTimeUtc.Ticks}";
        var cache = Load();
        if (cache[path] is JsonObject entry && entry["stamp"]?.GetValue<string>() == stamp
            && entry["version"]?.GetValue<string>() is { } known)
            return known;

        var version = RunVersion(path);
        cache[path] = new JsonObject { ["stamp"] = stamp, ["version"] = version };
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(VersionsPath)!);
            File.WriteAllText(VersionsPath, cache.ToJsonString());
        }
        catch (IOException)
        {
            // Only a cache
        }
        return version;
    }

    /// <summary>Days since the chosen yt-dlp's release date (its version is the date).</summary>
    public static int? AgeDays()
    {
        var v = Parse(VersionOf(Chosen));
        if (v is null || v.Major < 2000)
            return null;
        try
        {
            return (int)(DateTime.UtcNow.Date - new DateTime(v.Major, v.Minor, Math.Max(1, v.Build))).TotalDays;
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    public static void AddAgeNote()
    {
        if (AgeDays() is { } days and > 30)
            Notes.Add($"yt-dlp is {days} days old ({VersionOf(Chosen)}). If downloads start failing, run `eyd update`.");
    }

    /// <summary>yt-dlp -U on eyd's own copy. Returns the update report.</summary>
    public static async Task<JsonObject> UpdateAsync()
    {
        if (!File.Exists(OwnCopy))
            throw new EydException($"eyd has no yt-dlp of its own at {OwnCopy}. Run tools/EydCli/install.ps1 first.");

        var before = VersionOf(OwnCopy);
        Console.Error.WriteLine("eyd: updating yt-dlp…");
        var r = await Tools.RunAsync(OwnCopy, ["-U"]);
        Forget();
        var after = VersionOf(OwnCopy);
        return new JsonObject
        {
            ["status"] = r.ExitCode == 0 ? "ok" : "error",
            ["path"] = OwnCopy,
            ["before"] = before,
            ["after"] = after,
            ["updated"] = before != after,
            ["output"] = Media.LastLines(r.StdOut + "\n" + r.StdErr),
            ["inUse"] = Chosen,
            ["inUseVersion"] = VersionOf(Chosen),
            ["appCopy"] = OperatingSystem.IsWindows() && File.Exists(AppCopy) ? VersionOf(AppCopy) : null,
        };
    }

    /// <summary>Errors that usually mean "YouTube changed something; a newer yt-dlp fixes it".</summary>
    public static bool LooksOutdated(string stderr) =>
        !stderr.Contains("Sign in", StringComparison.OrdinalIgnoreCase)
        && OutdatedRegex().IsMatch(stderr);

    private static string RunVersion(string path)
    {
        try
        {
            var psi = new ProcessStartInfo(path, "--version")
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true,
            };
            using var p = Process.Start(psi)!;
            var output = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit(30000);
            return output.Split('\n').FirstOrDefault()?.Trim() ?? "?";
        }
        catch (Exception)
        {
            return "?";
        }
    }

    private static Version? Parse(string version)
    {
        var parts = version.Split('.');
        if (parts.Length is < 2 or > 4 || !parts.All(p => int.TryParse(p, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)))
            return null;
        return Version.TryParse(version, out var v) ? v : null;
    }

    private static JsonObject Load()
    {
        try
        {
            return File.Exists(VersionsPath) && JsonNode.Parse(File.ReadAllText(VersionsPath)) is JsonObject o ? o : [];
        }
        catch (Exception)
        {
            return [];
        }
    }

    [GeneratedRegex(
        @"nsig|n challenge|signature (extraction|function)|Unable to extract|Requested format is not available|HTTP Error 403|Precondition check failed|player response|latest version|Only images are available|Failed to extract any player",
        RegexOptions.IgnoreCase)]
    private static partial Regex OutdatedRegex();
}
