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
