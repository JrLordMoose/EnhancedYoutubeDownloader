using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Eyd;

/// <summary>Finds and runs yt-dlp, ffmpeg, ffprobe and qjs.</summary>
internal static class Tools
{
    private static string Ext => OperatingSystem.IsWindows() ? ".exe" : string.Empty;

    /// <summary>
    /// Folders searched in order: EYD_TOOLS_DIR, next to eyd, the installed app, then PATH.
    /// </summary>
    private static IEnumerable<string> SearchDirs()
    {
        if (Environment.GetEnvironmentVariable("EYD_TOOLS_DIR") is { Length: > 0 } custom)
            yield return custom;
        yield return AppContext.BaseDirectory;
        if (OperatingSystem.IsWindows())
        {
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            yield return Path.Combine(local, "Programs", "Enhanced YouTube Downloader");
        }
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator))
            if (dir.Length > 0)
                yield return dir;
    }

    public static string? Find(string tool) =>
        SearchDirs().Select(d => Path.Combine(d, tool + Ext)).FirstOrDefault(File.Exists);

    public static string Require(string tool) =>
        Find(tool) ?? throw new EydException(
            $"{tool} was not found. Run tools/EydCli/install.ps1, install the app, or set EYD_TOOLS_DIR.");

    public static string YtDlp => Require("yt-dlp");
    public static string Ffmpeg => Require("ffmpeg");
    public static string Ffprobe => Require("ffprobe");

    public sealed record Result(int ExitCode, string StdOut, string StdErr);

    public static async Task<Result> RunAsync(string exe, IEnumerable<string> args, IEnumerable<string>? secrets = null)
    {
        var psi = new ProcessStartInfo(exe)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var a in args)
            psi.ArgumentList.Add(a);
        psi.Environment["PYTHONUTF8"] = "1";
        psi.Environment["PYTHONIOENCODING"] = "utf-8";

        using var p = Process.Start(psi) ?? throw new EydException($"Could not start {exe}");
        var outTask = p.StandardOutput.ReadToEndAsync();
        var errTask = p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();
        var stdout = await outTask;
        var stderr = await errTask;

        // Never let a cookies path (or anything else secret) reach output or logs
        foreach (var s in secrets ?? [])
            if (!string.IsNullOrEmpty(s))
            {
                stdout = stdout.Replace(s, "<cookies>", StringComparison.OrdinalIgnoreCase);
                stderr = stderr.Replace(s, "<cookies>", StringComparison.OrdinalIgnoreCase);
            }

        return new Result(p.ExitCode, stdout, stderr);
    }

    public static async Task<string> VersionAsync(string tool, string arg)
    {
        if (Find(tool) is not { } exe)
            return "missing";
        try
        {
            var r = await RunAsync(exe, [arg]);
            return (r.StdOut + r.StdErr).Split('\n').FirstOrDefault()?.Trim() ?? "?";
        }
        catch (Exception ex)
        {
            return "error: " + ex.Message;
        }
    }
}

/// <summary>Where a download gets its sign-in from. Only the kind is ever reported, never the value.</summary>
internal sealed class CookieSource
{
    public string? File { get; private init; }
    public string? Browser { get; private init; }
    public string Kind { get; private init; } = "none";

    public IEnumerable<string> Secrets => File is null ? [] : [File];

    public IEnumerable<string> YtDlpArgs()
    {
        if (File is not null)
            return ["--cookies", File];
        if (Browser is not null)
            return ["--cookies-from-browser", Browser];
        return [];
    }

    /// <summary>--cookies / --browser win; otherwise the desktop app's sign-in settings; --no-cookies turns both off.</summary>
    public static CookieSource Resolve(Args a)
    {
        if (a.Flag("no-cookies"))
            return new CookieSource();
        if (a.Get("cookies") is { } file)
            return System.IO.File.Exists(file)
                ? new CookieSource { File = Path.GetFullPath(file), Kind = "cookies file (--cookies)" }
                : throw new EydException("The --cookies file does not exist.");
        if (a.Get("browser") is { } browser)
            return new CookieSource { Browser = browser, Kind = $"browser ({browser})" };

        try
        {
            var path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EnhancedYoutubeDownloader",
                "settings.json");
            if (!System.IO.File.Exists(path))
                return new CookieSource();
            using var doc = JsonDocument.Parse(System.IO.File.ReadAllText(path));
            var root = doc.RootElement;
            if (root.TryGetProperty("CookiesFilePath", out var f) && f.GetString() is { Length: > 0 } cf && System.IO.File.Exists(cf))
                return new CookieSource { File = cf, Kind = "cookies file (app settings)" };
            if (root.TryGetProperty("UseBrowserCookies", out var u) && u.ValueKind == JsonValueKind.True
                && root.TryGetProperty("BrowserForCookies", out var b) && b.GetString() is { Length: > 0 } bn)
                return new CookieSource { Browser = bn, Kind = $"browser ({bn}, app settings)" };
        }
        catch (Exception)
        {
            // Unreadable settings: just download without sign-in
        }
        return new CookieSource();
    }
}

internal sealed class EydException(string message, int exitCode = 1) : Exception(message)
{
    public int ExitCode { get; } = exitCode;
}
