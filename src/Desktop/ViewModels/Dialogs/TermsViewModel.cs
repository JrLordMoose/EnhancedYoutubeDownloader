using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Framework;
using EnhancedYoutubeDownloader.Services;
using EnhancedYoutubeDownloader.Utils;

namespace EnhancedYoutubeDownloader.ViewModels.Dialogs;

public enum TermsChoice
{
    /// <summary>Declined the terms (first launch) or closed the dialog.</summary>
    Decline = 0,

    /// <summary>Accepted the terms (first launch).</summary>
    Accept,

    /// <summary>Update dialog: install now (updates are required).</summary>
    UpdateNow,
}

/// <summary>
/// One dialog for terms acceptance (Update B):
/// - <see cref="ForFirstLaunch"/>: the bundled terms with a required "I accept" checkbox
///   (existing users who never accepted, or after the terms version changed);
/// - <see cref="ForUpdate"/>: "What's new" for every update, plus the new terms with a
///   required checkbox only when the terms version changed; otherwise a "Terms unchanged" line.
/// Both have "Download terms (.txt)" and links to the online pages.
/// </summary>
public partial class TermsViewModel : DialogViewModelBase<TermsChoice>
{
    private readonly DialogManager? _dialogManager;

    public TermsViewModel()
    {
        // Design-time
        TermsText = "Terms of Use…";
    }

    private TermsViewModel(DialogManager dialogManager)
    {
        _dialogManager = dialogManager;
    }

    public string Title { get; private init; } = "Terms of Use and Privacy Policy";

    public string Intro { get; private init; } = string.Empty;

    public bool IsUpdate { get; private init; }

    public bool IsFirstLaunch => !IsUpdate;

    public IReadOnlyList<string> WhatsNew { get; private init; } = [];

    public bool HasWhatsNew => WhatsNew.Count > 0;

    public bool NoWhatsNew => IsUpdate && WhatsNew.Count == 0;

    public string ReleaseUrl { get; private init; } = string.Empty;

    /// <summary>True when the terms must be read and accepted in this dialog.</summary>
    public bool RequiresAcceptance { get; private init; }

    public string TermsText { get; private init; } = string.Empty;

    public string TermsHeader { get; private init; } = string.Empty;

    /// <summary>Update dialog when terms didn't change: "Terms unchanged (v1.0, last updated …)".</summary>
    public string TermsUnchangedText { get; private init; } = string.Empty;

    public bool ShowTermsUnchanged => IsUpdate && !RequiresAcceptance;

    public string AcceptText { get; private init; } =
        "I have read and accept the Terms of Use and Privacy Policy";

    private string TermsVersion { get; init; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AcceptCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateNowCommand))]
    private bool _isAccepted;

    [ObservableProperty]
    private string _saveStatus = string.Empty;

    /// <summary>
    /// First launch: "Decline and close" first shows an inline "are you sure?" panel (no nested
    /// dialog: DialogHost shows one dialog at a time), so nobody closes the app by accident.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowFirstLaunchButtons))]
    [NotifyPropertyChangedFor(nameof(ShowUpdateButtons))]
    private bool _isConfirmingDecline;

    public bool ShowFirstLaunchButtons => IsFirstLaunch && !IsConfirmingDecline;

    public bool ShowUpdateButtons => IsUpdate && !IsConfirmingDecline;

    public string DeclineMessage =>
        IsUpdate
            ? "Close without updating? This version must be updated before you can keep using "
                + "Enhanced YouTube Downloader, and you'll be asked again the next time you open it. "
                + "Nothing is deleted: your settings, download list and videos stay as they are. "
                + "To remove the app instead, use Windows Settings › Apps › Installed apps › Uninstall."
            : "Close without accepting? Enhanced YouTube Downloader can't be used until you accept the "
                + "Terms of Use and Privacy Policy. Nothing is deleted: your settings, download list and "
                + "videos stay as they are, and you can accept the next time you open the app. To remove "
                + "the app instead, use Windows Settings › Apps › Installed apps › Uninstall.";

    public static TermsViewModel ForFirstLaunch(
        DialogManager dialogManager,
        TermsService terms,
        bool hadAcceptedOlder
    ) =>
        new(dialogManager)
        {
            Title = hadAcceptedOlder
                ? "Our Terms of Use and Privacy Policy have changed"
                : "Terms of Use and Privacy Policy",
            Intro = hadAcceptedOlder
                ? $"Please review and accept the updated terms (version {terms.Version}, last updated {terms.LastUpdatedDisplay}) to keep using Enhanced YouTube Downloader."
                : $"Please read and accept the Terms of Use and Privacy Policy (version {terms.Version}, last updated {terms.LastUpdatedDisplay}) to use Enhanced YouTube Downloader. You only need to do this once per terms version.",
            RequiresAcceptance = true,
            TermsText = terms.Text,
            TermsVersion = terms.Version,
            TermsHeader = $"Version {terms.Version} · Last updated {terms.LastUpdatedDisplay}",
        };

    public static TermsViewModel ForUpdate(
        DialogManager dialogManager,
        TermsService terms,
        Version newVersion,
        ReleaseInfo release,
        string? newTermsText
    )
    {
        var changed = terms.HasChanged(release.TermsVersion) && newTermsText != null;
        var termsDate = DateTime.TryParse(release.TermsLastUpdated, out var d)
            ? d.ToString("MMMM d, yyyy")
            : release.TermsLastUpdated ?? string.Empty;

        return new TermsViewModel(dialogManager)
        {
            IsUpdate = true,
            Title = $"Update available: v{newVersion.ToString(3)}",
            Intro = OperatingSystem.IsWindows()
                ? $"You have v{Program.VersionString}. This update is required to keep using Enhanced YouTube Downloader. Update Now shows the download progress; the app then closes, installs the update and reopens by itself (about 10–20 seconds). Your settings, shortcuts and videos are kept."
                : $"You have v{Program.VersionString}. This update is required to keep using Enhanced YouTube Downloader. Update Now opens the download for your system; install it the same way you installed this version. Your settings and videos are kept.",
            WhatsNew = release.WhatsNew,
            ReleaseUrl = release.ReleaseUrl,
            RequiresAcceptance = changed,
            TermsText = changed ? newTermsText! : terms.Text,
            TermsVersion = changed ? release.TermsVersion! : terms.Version,
            TermsHeader = changed
                ? $"Updated terms · Version {release.TermsVersion} · Last updated {termsDate}"
                : string.Empty,
            AcceptText = "I have read and accept the updated Terms of Use and Privacy Policy",
            TermsUnchangedText =
                $"Terms unchanged (v{terms.Version}, last updated {terms.LastUpdatedDisplay})",
        };
    }

    /// <summary>The terms version the user accepted in this dialog.</summary>
    public string AcceptedTermsVersion => TermsVersion;

    private bool CanContinue() => !RequiresAcceptance || IsAccepted;

    [RelayCommand(CanExecute = nameof(CanContinue))]
    private void Accept() => Close(TermsChoice.Accept);

    [RelayCommand]
    private void Decline() => IsConfirmingDecline = true;

    [RelayCommand]
    private void ConfirmDecline() => Close(TermsChoice.Decline);

    [RelayCommand]
    private void GoBack() => IsConfirmingDecline = false;

    [RelayCommand(CanExecute = nameof(CanContinue))]
    private void UpdateNow() => Close(TermsChoice.UpdateNow);

    [RelayCommand]
    private async Task DownloadTermsAsync()
    {
        if (_dialogManager == null)
            return;

        try
        {
            var path = await _dialogManager.PromptSaveFilePathAsync(
                $"Enhanced YouTube Downloader Terms v{TermsVersion}.txt",
                new Dictionary<string, string[]> { ["Text file"] = [".txt"] },
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Save the Terms of Use and Privacy Policy"
            );
            if (string.IsNullOrEmpty(path))
                return;

            System.IO.File.WriteAllText(
                path,
                TermsText.Replace("\r\n", "\n").Replace("\n", "\r\n")
            );
            SaveStatus = $"Saved to {path}";
            TraceLog.Write($"[TERMS] Saved terms v{TermsVersion} to {path}");
        }
        catch (Exception ex)
        {
            SaveStatus = $"Couldn't save the file: {ex.Message}";
        }
    }

    [RelayCommand]
    private void OpenTerms() => OpenUrl(TermsService.TermsUrl);

    [RelayCommand]
    private void OpenPrivacy() => OpenUrl(TermsService.PrivacyUrl);

    [RelayCommand]
    private void OpenRelease() => OpenUrl(ReleaseUrl);

    private static void OpenUrl(string url)
    {
        if (string.IsNullOrEmpty(url))
            return;
        try
        {
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[TERMS] Couldn't open {url}: {ex.Message}");
        }
    }
}
