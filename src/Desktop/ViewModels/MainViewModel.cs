using System;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EnhancedYoutubeDownloader.Framework;
using EnhancedYoutubeDownloader.Services;
using EnhancedYoutubeDownloader.Utils;
using EnhancedYoutubeDownloader.Utils.Extensions;
using EnhancedYoutubeDownloader.ViewModels.Components;

namespace EnhancedYoutubeDownloader.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ViewModelManager _viewModelManager;
    private readonly DialogManager _dialogManager;
    private readonly SettingsService _settingsService;
    private readonly UpdateCoordinator _updateCoordinator;

    public string Title { get; } = $"Enhanced YouTube Downloader v{Program.VersionString}";

    public DashboardViewModel Dashboard { get; }

    public SnackbarManager SnackbarManager { get; }

    public MainViewModel(
        ViewModelManager viewModelManager,
        SnackbarManager snackbarManager,
        SettingsService settingsService,
        DialogManager dialogManager,
        UpdateCoordinator updateCoordinator
    )
    {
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

    private async Task CheckForUpdatesAsync()
    {
        if (!_updateCoordinator.IsSupported)
            return;

        // Respect Settings > General > "Automatic updates"; manual checks still work
        if (!_settingsService.IsAutoUpdateEnabled)
            return;

        try
        {
            var updateVersion = await _updateCoordinator.CheckForUpdatesAsync();
            if (updateVersion is null)
                return;

            if (await _updateCoordinator.PromptAsync(updateVersion))
            {
                // Progress dialog -> install -> restart (the app exits inside this call)
                await _updateCoordinator.InstallNowAsync(updateVersion);
                return;
            }

            SnackbarManager.Notify(
                $"Update v{updateVersion.ToString(3)} will install when you close the app"
            );
            await _updateCoordinator.ScheduleInstallOnExitAsync(updateVersion);
        }
        catch
        {
            // Failure to update shouldn't crash the application
            SnackbarManager.Notify("Couldn't check for updates");
        }
    }

    [RelayCommand]
    private async Task InitializeAsync()
    {
        await ShowDevelopmentBuildMessageAsync();
        await ShowFFmpegMessageAsync();
        // Check for updates on startup (an accepted update restarts into the new version,
        // which then asks the folder question below)
        await CheckForUpdatesAsync();
        await AskDownloadFolderAsync();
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
