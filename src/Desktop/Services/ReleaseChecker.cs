using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EnhancedYoutubeDownloader.Utils;

namespace EnhancedYoutubeDownloader.Services;

/// <summary>
/// Update check for Linux and macOS (Onova, used on Windows, can't replace the app there).
/// Reads the latest GitHub release and finds this system's download:
/// EnhancedYoutubeDownloader-X.Y.Z-linux-x64.AppImage, -macos-arm64.dmg or -macos-x64.dmg.
/// "Update Now" opens that download; the user installs it the same way as the first time.
/// Local testing: set EYD_UPDATE_SOURCE to a folder holding a file with that naming (for
/// example EnhancedYoutubeDownloader-99.0.0-linux-x64.AppImage); it wins over GitHub.
/// </summary>
public static class ReleaseChecker
{
    private const string Repo = "JrLordMoose/EnhancedYoutubeDownloader";
    public const string ReleasesPage = $"https://github.com/{Repo}/releases/latest";

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("EnhancedYoutubeDownloader");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    /// <summary>"linux-x64", "linux-arm64", "macos-arm64" or "macos-x64"; null on Windows.</summary>
    public static string? PlatformSuffix
    {
        get
        {
            var arch = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "arm64" : "x64";
            if (OperatingSystem.IsLinux())
                return $"linux-{arch}";
            if (OperatingSystem.IsMacOS())
                return $"macos-{arch}";
            return null;
        }
    }

    public static bool IsSupported => PlatformSuffix != null;

    /// <summary>Newer version and its download link for this system, or null.</summary>
    public static async Task<(Version Version, string DownloadUrl)?> CheckAsync(Version current)
    {
        if (PlatformSuffix is not { } suffix)
            return null;

        var pattern = new Regex(
            $@"^EnhancedYoutubeDownloader-(\d+\.\d+\.\d+)-{Regex.Escape(suffix)}\.(AppImage|dmg)$",
            RegexOptions.IgnoreCase
        );

        try
        {
            var localSource = Environment.GetEnvironmentVariable(UpdateService.LocalSourceVariable);
            if (!string.IsNullOrWhiteSpace(localSource) && Directory.Exists(localSource))
            {
                var best = Directory
                    .GetFiles(localSource)
                    .Select(f => (Path: f, Match: pattern.Match(Path.GetFileName(f))))
                    .Where(x => x.Match.Success)
                    .Select(x => (x.Path, Version: Version.Parse(x.Match.Groups[1].Value)))
                    .OrderByDescending(x => x.Version)
                    .FirstOrDefault();
                return best.Path != null && best.Version > current
                    ? (best.Version, best.Path)
                    : null;
            }

            var json = await Http.GetStringAsync(
                $"https://api.github.com/repos/{Repo}/releases/latest"
            );
            using var doc = JsonDocument.Parse(json);
            var tag = doc.RootElement.GetProperty("tag_name").GetString() ?? string.Empty;
            if (!Version.TryParse(tag.TrimStart('v', 'V'), out var latest) || latest <= current)
                return null;

            // A release without a build for this system (e.g. Windows-only) isn't offered
            foreach (var asset in doc.RootElement.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? string.Empty;
                if (pattern.IsMatch(name))
                    return (latest, asset.GetProperty("browser_download_url").GetString()!);
            }

            TraceLog.Write($"[UPDATE] v{latest} has no {suffix} download; not offered");
            return null;
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[UPDATE] Release check failed: {ex.Message}");
            return null;
        }
    }
}
