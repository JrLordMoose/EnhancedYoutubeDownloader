using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using EnhancedYoutubeDownloader.Framework;
using EnhancedYoutubeDownloader.Utils;
using EnhancedYoutubeDownloader.ViewModels.Dialogs;

namespace EnhancedYoutubeDownloader.Services;

/// <summary>
/// The ONE user-facing update flow, used by both the startup check and Settings ›
/// "Check for updates now". Lessons from v0.4.7 that this class exists to enforce:
/// <list type="number">
/// <item>Ask with a real dialog (v0.4.7's toast never rendered, so nobody knew an update existed).</item>
/// <item>Show download progress (the app used to just vanish).</item>
/// <item>Stop yt-dlp/ffmpeg/QuickJS so no file in the install folder is locked.</item>
/// <item>EXIT IMMEDIATELY after launching the updater: it waits ~15s for this process to
/// exit, then gives up with "Updatee did not exit in time" and nothing is installed.
/// v0.4.7's Settings path launched the updater but never exited.</item>
/// </list>
/// Test locally before every release: see UpdateService.LocalSourceVariable.
/// </summary>
public class UpdateCoordinator
{
    private static readonly string[] HelperProcesses = ["yt-dlp", "ffmpeg", "ffprobe", "qjs"];

    private readonly DialogManager _dialogManager;
    private readonly TermsService _termsService;
    private readonly UpdateService? _updateService;
    private Version? _installOnExitVersion;
    private bool _exitHandlerRegistered;

    // Linux/macOS: download link for the version found by CheckForUpdatesAsync
    private string? _downloadUrl;

    public UpdateCoordinator(
        DialogManager dialogManager,
        TermsService termsService,
        UpdateService? updateService = null
    )
    {
        _dialogManager = dialogManager;
        _termsService = termsService;
        _updateService = updateService;
    }

    /// <summary>Windows: Onova installs the update in place.</summary>
    [System.Runtime.Versioning.SupportedOSPlatformGuard("windows")]
    private bool IsSelfUpdate => _updateService != null && OperatingSystem.IsWindows();

    /// <summary>
    /// Windows installs updates itself; Linux and macOS are told about them and get a link to
    /// their download (<see cref="ReleaseChecker"/>).
    /// </summary>
    public bool IsSupported => IsSelfUpdate || ReleaseChecker.IsSupported;

    public async Task<Version?> CheckForUpdatesAsync()
    {
        if (IsSelfUpdate)
            return await _updateService!.CheckForUpdatesAsync();

        var found = await ReleaseChecker.CheckAsync(Program.Version);
        _downloadUrl = found?.DownloadUrl;
        return found?.Version;
    }

    /// <summary>
    /// The update dialog: "What's new" every time, and the new Terms of Use + Privacy Policy with
    /// a required checkbox only when the release's terms version differs from the accepted one
    /// (Update B). Accepting there is recorded, so the updated app doesn't ask again.
    /// Updates are required: returns UpdateNow, or Decline ("Decline and close").
    /// </summary>
    public async Task<TermsChoice> PromptAsync(Version version)
    {
        // Unattended update testing (monthly health check): auto-click "Update Now", but ONLY
        // when a local test package folder is configured, so real GitHub updates always ask.
        if (
            Environment.GetEnvironmentVariable("EYD_UPDATE_AUTOACCEPT") == "1"
            && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EYD_UPDATE_SOURCE"))
        )
        {
            return TermsChoice.UpdateNow;
        }

        var release = await ReleaseNotesService.GetAsync(version);
        string? newTerms = null;
        if (_termsService.HasChanged(release.TermsVersion))
        {
            newTerms = await ReleaseNotesService.GetTermsTextAsync(
                version,
                release.TermsVersion!,
                release.TermsLastUpdated
            );
            // If the new text can't be loaded, the dialog shows "unchanged" and the updated
            // app's first-launch check asks for acceptance instead.
        }

        var dialog = TermsViewModel.ForUpdate(
            _dialogManager,
            _termsService,
            version,
            release,
            newTerms
        );
        var choice = await _dialogManager.ShowDialogAsync(dialog);
        var result = choice == TermsChoice.UpdateNow ? TermsChoice.UpdateNow : TermsChoice.Decline;

        if (dialog.RequiresAcceptance && dialog.IsAccepted && result == TermsChoice.UpdateNow)
            _termsService.AcceptUpdateTerms(dialog.AcceptedTermsVersion);

        TraceLog.Write($"[UPDATE] v{version.ToString(3)}: user chose {result}");
        return result;
    }

    /// <summary>Downloads with a visible progress dialog, then installs and restarts.</summary>
    public async Task InstallNowAsync(Version version)
    {
        if (!IsSelfUpdate)
        {
            await OpenDownloadAsync(version);
            return;
        }

        var progressDialog = new UpdateProgressViewModel
        {
            Title = $"Updating to v{version.ToString(3)}",
            Status = "Downloading update...",
            Detail = "You can keep this window open. Don't turn off your computer.",
        };

        // Shown without awaiting: the dialog stays up while we drive it
        _ = _dialogManager.ShowDialogAsync(progressDialog);

        using var cancellation = new System.Threading.CancellationTokenSource();
        try
        {
            var progress = new Progress<double>(p =>
            {
                if (progressDialog.IsCanceled)
                    cancellation.Cancel();

                progressDialog.Progress = p * 100;
                progressDialog.Status = $"Downloading update... {p * 100:F0}%";
            });

            await _updateService!.PrepareUpdateAsync(version, progress, cancellation.Token);

            if (progressDialog.IsCanceled)
                return;

            progressDialog.CanCancel = false;
            progressDialog.IsIndeterminate = true;
            progressDialog.Status = "Installing update...";
            progressDialog.Detail =
                "The app will close now and reopen automatically in a few seconds. "
                + "A small updater window may appear briefly.";

            // Let the user read it before the window disappears
            await Task.Delay(TimeSpan.FromSeconds(2.5));

            StopHelperProcesses();
            _installOnExitVersion = null; // this path installs now; the exit hook must not run too
            _updateService.FinalizeUpdate(version, restart: true);
            TraceLog.Write($"[UPDATE] Updater launched for v{version}; exiting now");
            ExitApplication();
        }
        catch (OperationCanceledException) when (progressDialog.IsCanceled)
        {
            TraceLog.Write("[UPDATE] Update download canceled by the user");
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[UPDATE] Update failed: {ex.Message}");
            progressDialog.CloseCommand.Execute(false);

            await _dialogManager.ShowDialogAsync(
                new MessageBoxViewModel
                {
                    Title = "Update Failed",
                    Message =
                        $"The update couldn't be installed:\n{ex.Message}\n\n"
                        + "You can try again from Settings › General › Check for updates now, or "
                        + "download the installer from github.com/JrLordMoose/EnhancedYoutubeDownloader/releases.",
                    PrimaryButtonText = "OK",
                }
            );
        }
    }

    /// <summary>
    /// "Later": download quietly now, install when the user closes the app (no restart).
    /// </summary>
    public async Task ScheduleInstallOnExitAsync(Version version)
    {
        // Linux/macOS: nothing to prepare; the update is offered again on next launch
        if (!IsSelfUpdate)
            return;

        try
        {
            await _updateService!.PrepareUpdateAsync(version);
            _installOnExitVersion = version;

            if (
                !_exitHandlerRegistered
                && Application.Current?.ApplicationLifetime
                    is IClassicDesktopStyleApplicationLifetime lifetime
            )
            {
                lifetime.Exit += (_, _) => InstallPendingOnExit();
                _exitHandlerRegistered = true;
            }
        }
        catch (Exception ex)
        {
            // Not fatal: the update is offered again on next launch
            TraceLog.Write($"[UPDATE] Background download failed: {ex.Message}");
        }
    }

    private void InstallPendingOnExit()
    {
        if (_installOnExitVersion is not { } version || !IsSelfUpdate)
            return;

        try
        {
            StopHelperProcesses();
            _updateService!.FinalizeUpdate(version, restart: false);
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[UPDATE] Install-on-exit failed: {ex.Message}");
        }
        finally
        {
            _installOnExitVersion = null;
        }
    }

    /// <summary>
    /// Linux/macOS: open this system's download for the new version, then explain how to
    /// install it. The app keeps running; the new version replaces it when installed.
    /// </summary>
    private async Task OpenDownloadAsync(Version version)
    {
        var url = _downloadUrl ?? ReleaseChecker.ReleasesPage;
        try
        {
            if (File.Exists(url))
                FileReveal.ShowInFolder(url); // local test package
            else
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[UPDATE] Couldn't open the download: {ex.Message}");
        }

        var howTo = OperatingSystem.IsMacOS()
            ? "Open the downloaded .dmg and drag Enhanced YouTube Downloader into Applications, "
                + "replacing the old copy. Then open it again."
            : "Replace your old Enhanced YouTube Downloader .AppImage with the downloaded one, "
                + "make it executable (right-click › Properties › Allow executing, or chmod +x) "
                + "and open it.";

        await _dialogManager.ShowDialogAsync(
            new MessageBoxViewModel
            {
                Title = $"Downloading v{version.ToString(3)}",
                Message =
                    $"Your browser is downloading the new version.\n\n{howTo}\n\n"
                    + $"If the download didn't start: {url}",
                PrimaryButtonText = "OK",
            }
        );
    }

    /// <summary>
    /// Kills yt-dlp/ffmpeg/QuickJS processes started from THIS install folder (downloads, the
    /// startup yt-dlp self-update). A running yt-dlp.exe is locked and the updater can't
    /// replace it.
    /// </summary>
    private static void StopHelperProcesses()
    {
        var installDir = Path.GetFullPath(AppContext.BaseDirectory);
        foreach (var name in HelperProcesses)
        {
            foreach (var process in Process.GetProcessesByName(name))
            {
                try
                {
                    var path = process.MainModule?.FileName;
                    if (
                        path != null
                        && Path.GetFullPath(path)
                            .StartsWith(installDir, StringComparison.OrdinalIgnoreCase)
                    )
                    {
                        process.Kill(entireProcessTree: true);
                        process.WaitForExit(3000);
                    }
                }
                catch (Exception)
                {
                    // Access denied / already exited: nothing to do
                }
                finally
                {
                    process.Dispose();
                }
            }
        }
    }

    /// <summary>
    /// Normal shutdown, plus a hard exit as a safety net: if anything keeps the process alive,
    /// the updater's ~15s window lapses and the update silently fails (the v0.4.7 bug).
    /// </summary>
    private static void ExitApplication()
    {
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(4));
            Environment.Exit(0);
        });

        if (
            Application.Current?.ApplicationLifetime
            is IClassicDesktopStyleApplicationLifetime desktop
        )
            desktop.Shutdown(0);
        else
            Environment.Exit(0);
    }
}
