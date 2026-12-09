using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using EnhancedYoutubeDownloader.Utils;
#if WINDOWS
using DesktopNotifications;
using DesktopNotifications.Windows;
#endif

namespace EnhancedYoutubeDownloader.Services;

/// <summary>
/// System notifications for finished downloads: Windows Action Center toasts (with Open file /
/// Show in folder buttons), notify-send on Linux and Notification Center (osascript) on macOS.
/// The notification manager is created lazily on first use, so users who never turn
/// notifications on never get the Start-menu/AUMID registration it performs.
/// </summary>
public class SystemNotificationService : IDisposable
{
    private const string AppUserModelId = "ThiinkMG.EnhancedYoutubeDownloader";
    private const string DisplayName = "Enhanced YouTube Downloader";

    // Dev builds run from src\...\bin\ and use their own ID so they never touch the real one
    private static readonly bool IsDevBuild = (Environment.ProcessPath ?? string.Empty).Contains(
        $"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}",
        StringComparison.OrdinalIgnoreCase
    );

    private static string ActiveAppUserModelId =>
        IsDevBuild ? AppUserModelId + ".Dev" : AppUserModelId;

    // Matches setup.iss: {group}\{#MyAppName}. Re-saving the installer's own shortcut (same
    // target, now with our AUMID) avoids a duplicate Start-menu entry.
    private const string InstalledShortcutName =
        @"Enhanced YouTube Downloader\Enhanced YouTube Downloader";
    private const string DevShortcutName = "Enhanced YouTube Downloader (Dev)";

    private const string OpenFileAction = "open";
    private const string ShowInFolderAction = "folder";

    private readonly ConcurrentDictionary<string, string> _filesByKey = new();
#if WINDOWS
    private INotificationManager? _manager;
#endif
    private bool _initFailed;

    public bool IsSupported =>
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763)
        || OperatingSystem.IsMacOS()
        || (OperatingSystem.IsLinux() && FindOnPath("notify-send") != null);

    private static string? FindOnPath(string name)
    {
        foreach (
            var dir in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(
                Path.PathSeparator,
                StringSplitOptions.RemoveEmptyEntries
            )
        )
        {
            var candidate = Path.Combine(dir, name);
            if (File.Exists(candidate))
                return candidate;
        }
        return null;
    }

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
        if (_initFailed || !IsSupported)
            return false;
#if !WINDOWS
        // Linux/macOS: each notification is a short process (notify-send / osascript)
        return true;
#else
        if (_manager != null)
            return true;

        try
        {
            _manager = CreateManager();
            _manager.Initialize().GetAwaiter().GetResult();
            _manager.NotificationActivated += OnNotificationActivated;
            if (OperatingSystem.IsWindows())
                BrandRegistration();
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
#endif
    }

#if WINDOWS

    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
    private static INotificationManager CreateManager()
    {
        WindowsApplicationContext context;
        if (IsDevBuild)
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

    /// <summary>
    /// The notification library registers the app under its exe name with a generic icon.
    /// Overwrite that with the proper display name and the app's own icon, so Windows shows
    /// "Enhanced YouTube Downloader" in banners, the notification center and Settings.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static void BrandRegistration()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(
                $@"Software\Classes\AppUserModelId\{ActiveAppUserModelId}"
            );
            key.SetValue("DisplayName", IsDevBuild ? DisplayName + " (Dev)" : DisplayName);

            var exePath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(exePath))
            {
                var iconPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "EnhancedYoutubeDownloader",
                    "notification-icon.png"
                );
                Directory.CreateDirectory(Path.GetDirectoryName(iconPath)!);
                using (var icon = System.Drawing.Icon.ExtractAssociatedIcon(exePath))
                using (var bitmap = icon?.ToBitmap())
                    bitmap?.Save(iconPath, System.Drawing.Imaging.ImageFormat.Png);
                if (File.Exists(iconPath))
                    key.SetValue("IconUri", iconPath);
            }
            key.SetValue("IconBackgroundColor", "00000000");
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[NOTIFY] Could not set display name/icon: {ex.Message}");
        }
    }
#endif

    /// <summary>What Windows currently allows for this app's notifications.</summary>
    public enum WindowsNotificationState
    {
        Unknown,
        Enabled,
        OffForThisApp,
        OffForAllApps,
        BlockedByAdministrator,
    }

    public WindowsNotificationState GetWindowsState()
    {
#if !WINDOWS
        return WindowsNotificationState.Unknown;
#else
        if (!IsSupported || !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            return WindowsNotificationState.Unknown;
        try
        {
            var setting = Windows
                .UI.Notifications.ToastNotificationManager.CreateToastNotifier(ActiveAppUserModelId)
                .Setting;
            return setting switch
            {
                Windows.UI.Notifications.NotificationSetting.Enabled =>
                    WindowsNotificationState.Enabled,
                Windows.UI.Notifications.NotificationSetting.DisabledForApplication =>
                    WindowsNotificationState.OffForThisApp,
                Windows.UI.Notifications.NotificationSetting.DisabledForUser =>
                    WindowsNotificationState.OffForAllApps,
                Windows.UI.Notifications.NotificationSetting.DisabledByGroupPolicy =>
                    WindowsNotificationState.BlockedByAdministrator,
                _ => WindowsNotificationState.Unknown,
            };
        }
        catch (Exception ex)
        {
            // Throws before the app has registered (notifications never turned on)
            TraceLog.Write($"[NOTIFY] Could not read Windows notification setting: {ex.Message}");
            return WindowsNotificationState.Unknown;
        }
#endif
    }

    /// <summary>"Download complete" notification (Windows adds Open file / Show in folder).</summary>
    public Task<bool> ShowDownloadCompleteAsync(string title, string? filePath)
    {
        var body = string.IsNullOrWhiteSpace(title) ? "Your download is ready." : title;
        var buttons = new System.Collections.Generic.List<(string Title, string ActionId)>();
        if (!string.IsNullOrWhiteSpace(filePath))
        {
            var key = Guid.NewGuid().ToString("N");
            _filesByKey[key] = filePath;
            buttons.Add(("Open file", $"{OpenFileAction}|{key}"));
            buttons.Add(("Show in folder", $"{ShowInFolderAction}|{key}"));
        }

        return ShowAsync("Download complete", body, buttons);
    }

    /// <summary>Sends a sample notification so the user can check the system shows it.</summary>
    public Task<bool> SendTestAsync() =>
        ShowAsync(
            "Notifications are working",
            OperatingSystem.IsWindows()
                ? "You'll see one of these each time a download finishes. They're also kept in the Windows notification center."
                : "You'll see one of these each time a download finishes.",
            []
        );

    private async Task<bool> ShowAsync(
        string title,
        string body,
        System.Collections.Generic.List<(string Title, string ActionId)> buttons
    )
    {
        if (!EnsureInitialized())
            return false;

        try
        {
#if WINDOWS
            if (_manager == null)
                return false;
            var notification = new Notification { Title = title, Body = body };
            foreach (var button in buttons)
                notification.Buttons.Add(button);
            await _manager.ShowNotification(notification);
            return true;
#else
            return await ShowWithCommandAsync(title, body);
#endif
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[NOTIFY] Failed to show notification: {ex.Message}");
            return false;
        }
    }

    /// <summary>Linux: notify-send. macOS: AppleScript "display notification".</summary>
    private static async Task<bool> ShowWithCommandAsync(string title, string body)
    {
        ProcessStartInfo startInfo;
        if (OperatingSystem.IsMacOS())
        {
            static string Quote(string text) =>
                "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
            startInfo = new ProcessStartInfo("osascript");
            startInfo.ArgumentList.Add("-e");
            startInfo.ArgumentList.Add(
                $"display notification {Quote(body)} with title {Quote(title)}"
            );
        }
        else
        {
            startInfo = new ProcessStartInfo("notify-send");
            startInfo.ArgumentList.Add("--app-name=" + DisplayName);
            startInfo.ArgumentList.Add(title);
            startInfo.ArgumentList.Add(body);
        }
        startInfo.UseShellExecute = false;
        startInfo.CreateNoWindow = true;

        using var process = Process.Start(startInfo);
        if (process == null)
            return false;
        await process.WaitForExitAsync();
        return process.ExitCode == 0;
    }

#if WINDOWS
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
#endif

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
            FileReveal.ShowInFolder(path);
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
#if WINDOWS
        _manager?.Dispose();
        _manager = null;
#endif
    }
}
