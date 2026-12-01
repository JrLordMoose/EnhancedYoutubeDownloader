using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using EnhancedYoutubeDownloader.Utils;
using Microsoft.Win32;

namespace EnhancedYoutubeDownloader.Services;

/// <summary>
/// The Terms of Use + Privacy Policy bundled with this build (Update B model):
/// - the text comes from "Installer Docs\v[version] [date]\v[version] Terms and Privacy.txt",
///   embedded at build time (see the csproj), so the app and the installer show the same text;
/// - users accept once per terms version: on the installer's license page (recorded in
///   HKCU\Software\ThiinkMG\EnhancedYoutubeDownloader) or in the app's terms dialog
///   (recorded in settings.json);
/// - updates only ask again when the terms version changes.
/// </summary>
public class TermsService
{
    public const string TermsUrl =
        "https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5";
    public const string PrivacyUrl =
        "https://whimsical-shock-d5d.notion.site/Privacy-Policy-429eeb9638a08158873bd917e45e91f9";

    private const string InstallerKey = @"Software\ThiinkMG\EnhancedYoutubeDownloader";

    private readonly SettingsService _settingsService;

    public TermsService(SettingsService settingsService)
    {
        _settingsService = settingsService;

        Text = LoadEmbeddedText();
        Version = Match(@"Terms version:\s*(\S+)") ?? "1.0";
        LastUpdated = Match(@"Last updated:\s*(\S+)") ?? string.Empty;
    }

    /// <summary>Full plain text of the bundled terms (Terms of Use, then Privacy Policy).</summary>
    public string Text { get; }

    /// <summary>Terms version bundled with this build, e.g. "1.0".</summary>
    public string Version { get; }

    /// <summary>yyyy-MM-dd the bundled terms were last updated.</summary>
    public string LastUpdated { get; }

    public string LastUpdatedDisplay =>
        DateTime.TryParse(LastUpdated, out var date) ? date.ToString("MMMM d, yyyy") : LastUpdated;

    public string DefaultFileName => $"Enhanced YouTube Downloader Terms v{Version}.txt";

    /// <summary>
    /// True when the user has accepted the bundled terms version, in the app or in the installer.
    /// An installer acceptance is copied into settings the first time it's seen.
    /// </summary>
    public bool IsAccepted()
    {
        // Testing hook (like EYD_UPDATE_SOURCE): show the first-launch terms window anyway
        if (Environment.GetEnvironmentVariable("EYD_TERMS_TEST") == "1")
            return false;

        // Accepting a newer version (e.g. in the update dialog) also covers older bundled terms
        if (IsAtLeast(_settingsService.AcceptedTermsVersion, Version))
            return true;

        if (OperatingSystem.IsWindows())
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(InstallerKey);
                if (
                    key?.GetValue("TermsAcceptedVersion") is string installerVersion
                    && IsAtLeast(installerVersion, Version)
                )
                {
                    Record(
                        key.GetValue("TermsAcceptedAt") as string,
                        "installer",
                        installerVersion
                    );
                    return true;
                }
            }
            catch (Exception ex)
            {
                TraceLog.Write($"[TERMS] Couldn't read the installer's acceptance: {ex.Message}");
            }
        }

        return false;
    }

    /// <summary>Saves that the user accepted the bundled terms (now).</summary>
    public void Accept() => Record(DateTime.Now.ToString("yyyy-MM-dd HH:mm"), "app");

    /// <summary>
    /// Saves acceptance of a newer terms version shown in the update dialog, so the updated app
    /// doesn't ask again on its first launch.
    /// </summary>
    public void AcceptUpdateTerms(string termsVersion) =>
        Record(DateTime.Now.ToString("yyyy-MM-dd HH:mm"), "update dialog", termsVersion);

    private void Record(string? acceptedAt, string where, string? version = null)
    {
        _settingsService.AcceptedTermsVersion = version ?? Version;
        _settingsService.AcceptedTermsAt = acceptedAt ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        _settingsService.Save();
        TraceLog.Write(
            $"[TERMS] Terms v{_settingsService.AcceptedTermsVersion} accepted ({where}) at {_settingsService.AcceptedTermsAt}"
        );
    }

    /// <summary>
    /// Compares a terms version from release notes with the accepted one. Unknown (null) counts
    /// as unchanged: the first-launch check in the new version still asks if it really changed.
    /// </summary>
    public bool HasChanged(string? releaseTermsVersion) =>
        !string.IsNullOrWhiteSpace(releaseTermsVersion)
        && !IsAtLeast(
            string.IsNullOrEmpty(_settingsService.AcceptedTermsVersion)
                ? Version
                : _settingsService.AcceptedTermsVersion,
            releaseTermsVersion
        );

    /// <summary>True when <paramref name="accepted"/> is the same as or newer than <paramref name="required"/>.</summary>
    public static bool IsAtLeast(string? accepted, string required)
    {
        if (string.IsNullOrWhiteSpace(accepted))
            return false;
        if (
            System.Version.TryParse(Pad(accepted), out var a)
            && System.Version.TryParse(Pad(required), out var r)
        )
            return a >= r;
        return string.Equals(accepted, required, StringComparison.Ordinal);

        static string Pad(string v) => v.Contains('.') ? v : v + ".0";
    }

    public void SaveTo(string path, string? text = null) =>
        File.WriteAllText(path, (text ?? Text).Replace("\r\n", "\n").Replace("\n", "\r\n"));

    private string? Match(string pattern)
    {
        var match = Regex.Match(Text, pattern);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static string LoadEmbeddedText()
    {
        try
        {
            using var stream = Assembly
                .GetExecutingAssembly()
                .GetManifestResourceStream("EnhancedYoutubeDownloader.Terms.txt");
            if (stream != null)
            {
                using var reader = new StreamReader(stream);
                return reader.ReadToEnd();
            }
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[TERMS] Couldn't load the bundled terms: {ex.Message}");
        }

        return "Terms version: 1.0\n\nThe terms couldn't be loaded. Read them online:\n"
            + TermsUrl
            + "\n"
            + PrivacyUrl;
    }
}
