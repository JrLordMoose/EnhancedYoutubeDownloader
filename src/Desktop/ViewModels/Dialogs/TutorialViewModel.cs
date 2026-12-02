using System;
using System.Diagnostics;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Framework;

namespace EnhancedYoutubeDownloader.ViewModels.Dialogs;

using EnhancedYoutubeDownloader.Utils;

/// <summary>
/// ViewModel for the Tutorial/Help dialog
/// </summary>
public partial class TutorialViewModel : DialogViewModelBase
{
    public const string GitHubUrl = "https://github.com/JrLordMoose/EnhancedYoutubeDownloader";

    // Same Bug Report & Suggestion form used by the error dialog, README and website.
    public const string FeedbackFormUrl =
        "https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform";

    public const string CreatorSiteUrl = "https://www.thiinkmediagraphics.com/";

    // Notion Help Center (published to the web by Thiink Media Graphics)
    public const string HelpCenterUrl =
        "https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2";
    public const string TermsUrl =
        "https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5";
    public const string PrivacyUrl =
        "https://whimsical-shock-d5d.notion.site/Privacy-Policy-429eeb9638a08158873bd917e45e91f9";

    // Help Center troubleshooting page (Notion) and the GitHub guide with screenshots
    public const string TroubleshootingUrl =
        "https://whimsical-shock-d5d.notion.site/5-Troubleshooting-FAQ-429eeb9638a081dc9f96dd426e5bc703";
    public const string TroubleshootingGuideUrl =
        "https://github.com/JrLordMoose/EnhancedYoutubeDownloader/blob/main/TROUBLESHOOTING.md";

    public string Title => "How to Use Enhanced YouTube Downloader";

    public TutorialViewModel()
    {
        // Design-time constructor
    }

    [RelayCommand]
    private void OpenGitHub() => OpenUrl(GitHubUrl);

    [RelayCommand]
    private void OpenBugReport() => OpenUrl(FeedbackFormUrl);

    [RelayCommand]
    private void OpenCreatorSite() => OpenUrl(CreatorSiteUrl);

    [RelayCommand]
    private void OpenHelpCenter() => OpenUrl(HelpCenterUrl);

    [RelayCommand]
    private void OpenTroubleshooting() => OpenUrl(TroubleshootingUrl);

    [RelayCommand]
    private void OpenTroubleshootingGuide() => OpenUrl(TroubleshootingGuideUrl);

    [RelayCommand]
    private void OpenTerms() => OpenUrl(TermsUrl);

    [RelayCommand]
    private void OpenPrivacy() => OpenUrl(PrivacyUrl);

    [RelayCommand]
    private void CloseDialog()
    {
        Close(true);
    }

    private static void OpenUrl(string url)
    {
        try
        {
            TraceLog.Write($"[TUTORIAL] Opening {url}");
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[TUTORIAL] Failed to open {url}: {ex.Message}");
        }
    }
}
