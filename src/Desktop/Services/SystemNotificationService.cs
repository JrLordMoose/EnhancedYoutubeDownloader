using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using DesktopNotifications;
using DesktopNotifications.Windows;
using EnhancedYoutubeDownloader.Utils;

namespace EnhancedYoutubeDownloader.Services;

/// <summary>
/// Native Windows notifications (Action Center toasts) for finished downloads.
/// The notification manager is created lazily on first use, so users who never turn
/// notifications on never get the Start-menu/AUMID registration it performs.
/// </summary>
public class SystemNotificationService : IDisposable
{
    private const string AppUserModelId = "ThiinkMG.EnhancedYoutubeDownloader";

    // Matches setup.iss: {group}\{#MyAppName}. Re-saving the installer's own shortcut (same
    // target, now with our AUMID) avoids a duplicate Start-menu entry.
    private const string InstalledShortcutName =
        @"Enhanced YouTube Downloader\Enhanced YouTube Downloader";
    private const string DevShortcutName = "Enhanced YouTube Downloader (Dev)";

    private const string OpenFileAction = "open";
    private const string ShowInFolderAction = "folder";

    private readonly ConcurrentDictionary<string, string> _filesByKey = new();
    private INotificationManager? _manager;
    private bool _initFailed;

    public bool IsSupported => OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763);

    /// <summary>
    /// True when the main window is the active (focused) window. Notifications are only
    /// shown when the user is elsewhere.
    /// </summary>
    public static bool IsAppInForeground()
    {
        if (
            Application.Current?.ApplicationLifetime
            is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window }
        )
            return false;

        return window.IsActive && window.WindowState != WindowState.Minimized;
    }

    /// <summary>Creates the notification manager (registers the app with Windows).</summary>
    public bool EnsureInitialized()
    {
        if (_manager != null)
            return true;
        if (_initFailed || !IsSupported)
            return false;

        try
        {
            _manager = CreateManager();
            _manager.Initialize().GetAwaiter().GetResult();
            _manager.NotificationActivated += OnNotificationActivated;
            TraceLog.Write("[NOTIFY] Windows notification manager initialized");
            return true;
        }
        catch (Exception ex)
        {
            _initFailed = true;
            _manager = null;
            TraceLog.Write($"[NOTIFY] Could not initialize notifications: {ex.Message}");
            return false;
        }
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
    private static INotificationManager CreateManager()
    {
        var exePath = Environment.ProcessPath ?? string.Empty;
        // Dev builds run from src\...\bin\. Never let them overwrite the real shortcut.
        var isDevBuild = exePath.Contains(
            $"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}",
            StringComparison.OrdinalIgnoreCase
        );

        WindowsApplicationContext context;
        if (isDevBuild)
        {
            context = WindowsApplicationContext.FromCurrentProcess(
                DevShortcutName,
                AppUserModelId + ".Dev"
            );
        }
        else
        {
            try
            {
                context = WindowsApplicationContext.FromCurrentProcess(
                    InstalledShortcutName,
                    AppUserModelId
                );
            }
            catch (Exception ex)
            {
                // Start-menu folder missing (e.g. portable copy): fall back to a root shortcut
                TraceLog.Write(
                    $"[NOTIFY] Group shortcut unavailable ({ex.Message}); using root shortcut"
                );
                context = WindowsApplicationContext.FromCurrentProcess(
                    "Enhanced YouTube Downloader",
                    AppUserModelId
                );
            }
        }

        return new WindowsNotificationManager(context);
    }

    /// <summary>"Download complete" notification with Open file / Show in folder buttons.</summary>
    public Task ShowDownloadCompleteAsync(string title, string? filePath)
    {
        var notification = new Notification
        {
            Title = "Download complete",
            Body = string.IsNullOrWhiteSpace(title) ? "Your download is ready." : title,
        };

        if (!string.IsNullOrWhiteSpace(filePath))
        {
            var key = Guid.NewGuid().ToString("N");
            _filesByKey[key] = filePath;
            notification.Buttons.Add(("Open file", $"{OpenFileAction}|{key}"));
            notification.Buttons.Add(("Show in folder", $"{ShowInFolderAction}|{key}"));
        }

        return ShowAsync(notification);
    }

    /// <summary>Sends a sample notification so the user can check Windows shows it.</summary>
    public Task<bool> SendTestAsync() =>
        ShowAsync(
            new Notification
            {
                Title = "Notifications are working",
                Body = "You'll see this when a download finishes while you're in another app.",
            }
        );

    private async Task<bool> ShowAsync(Notification notification)
    {
        if (!EnsureInitialized() || _manager == null)
            return false;

        try
        {
            await _manager.ShowNotification(notification);
            return true;
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[NOTIFY] Failed to show notification: {ex.Message}");
            return false;
        }
    }

    private void OnNotificationActivated(object? sender, NotificationActivatedEventArgs e)
    {
        var parts = (e.ActionId ?? string.Empty).Split('|', 2);
        if (parts.Length == 2 && _filesByKey.TryGetValue(parts[1], out var filePath))
        {
            if (parts[0] == OpenFileAction)
                OpenFile(filePath);
            else if (parts[0] == ShowInFolderAction)
                ShowInFolder(filePath);
            return;
        }

        // Clicked the notification body: bring the app to the front
        Dispatcher.UIThread.Post(() =>
        {
            if (
                Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime
                {
                    MainWindow: { } window
                }
            )
            {
                if (window.WindowState == WindowState.Minimized)
                    window.WindowState = WindowState.Normal;
                window.Activate();
            }
        });
    }

    private static void OpenFile(string path)
    {
        try
        {
            if (File.Exists(path))
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[NOTIFY] Open file failed: {ex.Message}");
        }
    }

    private static void ShowInFolder(string path)
    {
        try
        {
            if (File.Exists(path))
                Process.Start(
                    new ProcessStartInfo("explorer.exe", $"/select,\"{path}\"")
                    {
                        UseShellExecute = true,
                    }
                );
            else if (Path.GetDirectoryName(path) is { } dir && Directory.Exists(dir))
                Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[NOTIFY] Show in folder failed: {ex.Message}");
        }
    }

    /// <summary>Opens Windows Settings › System › Notifications.</summary>
    public static void OpenWindowsNotificationSettings()
    {
        try
        {
            Process.Start(
                new ProcessStartInfo("ms-settings:notifications") { UseShellExecute = true }
            );
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[NOTIFY] Could not open Windows notification settings: {ex.Message}");
        }
    }

    public void Dispose()
    {
        _manager?.Dispose();
        _manager = null;
    }
}
