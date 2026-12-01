using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EnhancedYoutubeDownloader.Utils;

namespace EnhancedYoutubeDownloader.Services;

/// <summary>What the "Update available" dialog shows for a version.</summary>
public record ReleaseInfo(
    IReadOnlyList<string> WhatsNew,
    string? TermsVersion,
    string? TermsLastUpdated,
    string ReleaseUrl
);

/// <summary>
/// Reads a release's notes from GitHub (or the local test folder) for the update dialog:
/// - "What's new": the bullet points under the "## What's New" heading;
/// - the terms version, from the hidden marker the release workflow adds:
///   &lt;!-- terms-version: 1.0 | terms-updated: 2026-12-01 --&gt;
/// Never throws: on any failure it returns an empty list and an unknown terms version.
/// </summary>
public static class ReleaseNotesService
{
    private const string Repo = "JrLordMoose/EnhancedYoutubeDownloader";

    private static readonly HttpClient Http = CreateClient();

    public static async Task<ReleaseInfo> GetAsync(Version version)
    {
        var tag = $"v{version.ToString(3)}";
        var releaseUrl = $"https://github.com/{Repo}/releases/tag/{tag}";
        try
        {
            string? body = null;

            // Local update testing (see UpdateService.LocalSourceVariable): notes from a file
            var localSource = Environment.GetEnvironmentVariable(UpdateService.LocalSourceVariable);
            if (!string.IsNullOrWhiteSpace(localSource))
            {
                var notes = Path.Combine(localSource, $"release-notes-{version.ToString(3)}.md");
                if (File.Exists(notes))
                    body = await File.ReadAllTextAsync(notes);
            }

            if (body == null)
            {
                var json = await Http.GetStringAsync(
                    $"https://api.github.com/repos/{Repo}/releases/tags/{tag}"
                );
                using var doc = JsonDocument.Parse(json);
                body = doc.RootElement.TryGetProperty("body", out var b) ? b.GetString() : null;
            }

            return Parse(body ?? string.Empty, releaseUrl);
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[UPDATE] Couldn't read release notes for {tag}: {ex.Message}");
            return new ReleaseInfo([], null, null, releaseUrl);
        }
    }

    /// <summary>
    /// The full text of a newer terms version, read from the release's tag in the repository
    /// ("Installer Docs/v[version] [date]/v[version] Terms and Privacy.txt"). Null if unavailable.
    /// </summary>
    public static async Task<string?> GetTermsTextAsync(
        Version appVersion,
        string termsVersion,
        string? termsDate
    )
    {
        try
        {
            var localSource = Environment.GetEnvironmentVariable(UpdateService.LocalSourceVariable);
            if (!string.IsNullOrWhiteSpace(localSource))
            {
                var local = Path.Combine(localSource, $"terms-{termsVersion}.txt");
                if (File.Exists(local))
                    return await File.ReadAllTextAsync(local);
            }

            if (string.IsNullOrWhiteSpace(termsDate))
                return null;

            var path =
                Uri.EscapeDataString("Installer Docs")
                + "/"
                + Uri.EscapeDataString($"v{termsVersion} {termsDate}")
                + "/"
                + Uri.EscapeDataString($"v{termsVersion} Terms and Privacy.txt");
            var text = await Http.GetStringAsync(
                $"https://raw.githubusercontent.com/{Repo}/v{appVersion.ToString(3)}/{path}"
            );
            return text.TrimStart('\uFEFF');
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[UPDATE] Couldn't read terms v{termsVersion}: {ex.Message}");
            return null;
        }
    }

    public static ReleaseInfo Parse(string body, string releaseUrl)
    {
        var marker = Regex.Match(
            body,
            @"<!--\s*terms-version:\s*([\w.]+)(?:\s*\|\s*terms-updated:\s*([\d-]+))?\s*-->",
            RegexOptions.IgnoreCase
        );

        var whatsNew = new List<string>();
        var inSection = false;
        foreach (var raw in body.Replace("\r\n", "\n").Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith("#"))
            {
                if (inSection)
                    break;
                inSection = Regex.IsMatch(line, @"^#+\s*what'?s\s+new", RegexOptions.IgnoreCase);
                continue;
            }

            if (inSection && (line.StartsWith("- ") || line.StartsWith("* ")))
            {
                var item = line[2..].Replace("**", "").Replace("`", "").Trim();
                item = Regex.Replace(item, @"\[([^\]]+)\]\([^)]+\)", "$1");
                if (item.Length > 0)
                    whatsNew.Add(item);
            }
        }

        return new ReleaseInfo(
            whatsNew.Take(12).ToList(),
            marker.Success ? marker.Groups[1].Value : null,
            marker.Success && marker.Groups[2].Success ? marker.Groups[2].Value : null,
            releaseUrl
        );
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            $"EnhancedYoutubeDownloader/{Program.VersionString}"
        );
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }
}
