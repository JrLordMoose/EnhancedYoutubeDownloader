using System;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Framework;
using EnhancedYoutubeDownloader.Services;
using EnhancedYoutubeDownloader.Utils;
using EnhancedYoutubeDownloader.Utils.Extensions;
using EnhancedYoutubeDownloader.ViewModels.Components;
using EnhancedYoutubeDownloader.ViewModels.Dialogs;

namespace EnhancedYoutubeDownloader.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ViewModelManager _viewModelManager;
    private readonly DialogManager _dialogManager;
    private readonly SettingsService _settingsService;
    private readonly UpdateCoordinator _updateCoordinator;
    private readonly TermsService _termsService;

    public string Title { get; } = $"Enhanced YouTube Downloader v{Program.VersionString}";

    public DashboardViewModel Dashboard { get; }

    public SnackbarManager SnackbarManager { get; }

    public MainViewModel(
        ViewModelManager viewModelManager,
        SnackbarManager snackbarManager,
        SettingsService settingsService,
        DialogManager dialogManager,
        UpdateCoordinator updateCoordinator,
        TermsService termsService,
        CelebrationService celebrations
    )
    {
        Celebrations = celebrations;
        _termsService = termsService;
        _dialogManager = dialogManager;
        _viewModelManager = viewModelManager;
        SnackbarManager = snackbarManager;
        _settingsService = settingsService;
        _updateCoordinator = updateCoordinator;
        Dashboard = viewModelManager.CreateDashboardViewModel();
    }

    private Task ShowDevelopmentBuildMessageAsync()
    {
        if (!Program.IsDevelopmentBuild)
            return Task.CompletedTask;

        // If debugging, the user is likely a developer
        if (Debugger.IsAttached)
            return Task.CompletedTask;

        var dialog = _viewModelManager.CreateMessageBoxViewModel();
        // Set dialog properties here
        return Task.CompletedTask;
    }

    private Task ShowFFmpegMessageAsync()
    {
        // Check if FFmpeg is available
        var dialog = _viewModelManager.CreateMessageBoxViewModel();
        // Set dialog properties here
        return Task.CompletedTask;
    }

    /// <summary>
    /// Required updates: checked at EVERY startup (no opt-out). When a newer version exists the
    /// update window offers only "Update Now" (needs the terms checkbox when the terms changed)
    /// or "Decline and close". Declining closes the app; it asks again next launch.
    /// Returns false when the app is closing. If the check or the download fails (offline,
    /// GitHub down) the app stays usable, so nobody is locked out.
    /// </summary>
    private async Task<bool> CheckForUpdatesAsync()
    {
        if (!_updateCoordinator.IsSupported)
            return true;

        try
        {
            var updateVersion = await _updateCoordinator.CheckForUpdatesAsync();
            if (updateVersion is null)
                return true;

            var choice = await _updateCoordinator.PromptAsync(updateVersion);
            if (choice == TermsChoice.UpdateNow)
            {
                // Progress dialog -> install -> restart (the app exits inside this call).
                // If the install fails, it shows why and the current version keeps working.
                await _updateCoordinator.InstallNowAsync(updateVersion);
                return true;
            }

            TraceLog.Write("[UPDATE] Required update declined; closing the app");
            CloseApp();
            return false;
        }
        catch
        {
            // Failure to update shouldn't crash or block the application
            SnackbarManager.Notify("Couldn't check for updates");
            return true;
        }
    }

    private static void CloseApp()
    {
        if (
            Avalonia.Application.Current?.ApplicationLifetime
            is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
        )
            desktop.Shutdown(0);
    }

    [RelayCommand]
    private async Task InitializeAsync()
    {
        // Terms first (Update B): existing users accept once, and again only when the terms
        // version changes. Declining closes the app; settings, history and videos are kept.
        if (!await EnsureTermsAcceptedAsync())
            return;

        await CelebrateUpdateAsync();

        await ShowDevelopmentBuildMessageAsync();
        await ShowFFmpegMessageAsync();
        // Required update check on every startup (an accepted update restarts into the new
        // version, which then asks the folder question below)
        if (!await CheckForUpdatesAsync())
            return;
        await AskDownloadFolderAsync();
    }

    /// <summary>Plays the animations; MainView registers itself as the player.</summary>
    public CelebrationService Celebrations { get; }

    /// <summary>
    /// "You're up to date!" on the first launch after an update. Existing installs from before
    /// LastLaunchedVersion existed are recognised by the folder question's version, so the
    /// update to this version celebrates too. A fresh install (or a reset) has neither.
    /// </summary>
    private async Task CelebrateUpdateAsync()
    {
        var previous = string.IsNullOrEmpty(_settingsService.LastLaunchedVersion)
            ? _settingsService.DownloadFolderPromptVersion
            : _settingsService.LastLaunchedVersion;
        var updated =
            Version.TryParse(previous, out var before)
            && Version.TryParse(Program.VersionString, out var now)
            && now > before;

        if (!string.IsNullOrEmpty(previous))
            _settingsService.FirstDownloadCelebrated = true; // not a first-time user
        _settingsService.LastLaunchedVersion = Program.VersionString;
        _settingsService.Save();

        // Test switch: EYD_CELEBRATE=update or EYD_CELEBRATE=first plays one at startup
        var forced = Environment.GetEnvironmentVariable("EYD_CELEBRATE");
        if (string.Equals(forced, "first", StringComparison.OrdinalIgnoreCase))
        {
            await Celebrations.PlayAsync(Celebration.FirstDownload);
            return;
        }
        if (string.Equals(forced, "update", StringComparison.OrdinalIgnoreCase))
            updated = true;

        if (updated)
        {
            TraceLog.Write($"[CELEBRATE] Updated {previous} -> {Program.VersionString}");
            await Celebrations.PlayAsync(Celebration.UpdateInstalled);
        }
    }

    private async Task<bool> EnsureTermsAcceptedAsync()
    {
        if (_termsService.IsAccepted())
            return true;

        var dialog = TermsViewModel.ForFirstLaunch(
            _dialogManager,
            _termsService,
            hadAcceptedOlder: !string.IsNullOrEmpty(_settingsService.AcceptedTermsVersion)
        );
        if (await _dialogManager.ShowDialogAsync(dialog) == TermsChoice.Accept)
        {
            _termsService.Accept();
            return true;
        }

        TraceLog.Write("[TERMS] Terms declined; closing the app");
        CloseApp();
        return false;
    }

    /// <summary>
    /// Asks where downloads should be saved: once per new app version (and again after a
    /// settings reset), or every launch when Settings › Advanced says so.
    /// </summary>
    private async Task AskDownloadFolderAsync()
    {
        var firstRunOfVersion =
            _settingsService.DownloadFolderPromptVersion != Program.VersionString;
        if (!firstRunOfVersion && !_settingsService.AskDownloadFolderOnStartup)
            return;

        // Record first so an interrupted dialog doesn't repeat it for this version
        _settingsService.DownloadFolderPromptVersion = Program.VersionString;
        _settingsService.Save();

        var current = string.IsNullOrWhiteSpace(_settingsService.DefaultDownloadPath)
            ? SettingsService.FallbackDownloadPath
            : _settingsService.DefaultDownloadPath;

        var prompt = new Dialogs.MessageBoxViewModel
        {
            Title = "Where should your downloads be saved?",
            Message =
                $"Downloads are saved to:\n{current}\n\n"
                + "Choose a different folder, or keep this one.\n\n"
                + "You can change it any time in Settings › Downloads › Default Download Location. "
                + "To be asked every time the app opens, turn on Settings › Advanced › "
                + "Ask for download folder at startup.",
            PrimaryButtonText = "Choose Folder…",
            SecondaryButtonText = "Keep This Folder",
        };

        if (await _dialogManager.ShowDialogAsync(prompt) != true)
            return;

        var selected = await _dialogManager.PromptFolderPathAsync(
            "Choose where to save downloads",
            current
        );
        if (string.IsNullOrWhiteSpace(selected))
            return;

        _settingsService.DefaultDownloadPath = selected;
        _settingsService.Save();
        SnackbarManager.NotifySuccess($"Downloads will be saved to {selected}");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Save settings
            _settingsService.Save();
        }

        base.Dispose(disposing);
    }
}
