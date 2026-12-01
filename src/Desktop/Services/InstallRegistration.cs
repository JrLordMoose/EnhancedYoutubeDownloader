using System;
using System.IO;
using System.Linq;
using System.Reflection;
using EnhancedYoutubeDownloader.Utils;
using Microsoft.Win32;

namespace EnhancedYoutubeDownloader.Services;

/// <summary>
/// Keeps the Windows "Installed apps" entry (written by the installer) correct after automatic
/// updates, which replace files in place and never touch the registry:
/// - DisplayVersion still showed the version first installed (e.g. 0.4.10 while running 0.4.15);
/// - UninstallString pointed to unins000.exe, which setup.iss renames to uninstall.exe, so
///   Settings › Apps › Uninstall couldn't find the uninstaller;
/// - Publisher and the size shown in Installed apps were out of date.
/// It also repairs "Uninstall Enhanced YouTube Downloader" shortcuts that older installers
/// pointed at unins000.exe.
/// Only the installed copy touches its own per-user key; dev builds and portable copies skip it.
/// </summary>
public static class InstallRegistration
{
    // setup.iss AppId={{A8F3D9E1-...}} → Inno Setup's per-user key "<AppId>_is1"
    private const string UninstallKey =
        @"Software\Microsoft\Windows\CurrentVersion\Uninstall\{A8F3D9E1-7B4C-4A2E-9F1D-3C5E8A6B2D4F}_is1";

    // setup.iss stores the optional uninstall shortcut's location here so the uninstaller can remove it
    private const string AppKey = @"Software\ThiinkMG\EnhancedYoutubeDownloader";

    private const string Publisher = "Thiink Media Graphics";
    private const string UninstallLinkName = "Uninstall Enhanced YouTube Downloader.lnk";

    public static void Repair()
    {
        if (!OperatingSystem.IsWindows())
            return;

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(UninstallKey, writable: true);
            if (key == null)
                return; // not installed with the installer (dev build, portable)

            var appDir = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            var installLocation = (
                key.GetValue("InstallLocation") as string ?? string.Empty
            ).TrimEnd(Path.DirectorySeparatorChar);
            if (!string.Equals(appDir, installLocation, StringComparison.OrdinalIgnoreCase))
                return; // some other copy is the registered one

            SetIfDifferent(key, "DisplayVersion", Program.VersionString);
            SetIfDifferent(key, "Publisher", Publisher);

            var uninstaller = Path.Combine(appDir, "uninstall.exe");
            var registered = (key.GetValue("UninstallString") as string ?? string.Empty).Trim('"');
            if (File.Exists(uninstaller) && !File.Exists(registered))
            {
                key.SetValue("UninstallString", $"\"{uninstaller}\"");
                key.SetValue("QuietUninstallString", $"\"{uninstaller}\" /SILENT");
                TraceLog.Write("[INSTALL] Uninstall entry now points to uninstall.exe");
            }

            // Installed apps shows EstimatedSize (KB). Updates add files, so recompute it.
            var sizeKb = (int)Math.Min(int.MaxValue, FolderSize(appDir) / 1024);
            if (sizeKb > 0 && !Equals(key.GetValue("EstimatedSize"), sizeKb))
                key.SetValue("EstimatedSize", sizeKb, RegistryValueKind.DWord);

            if (File.Exists(uninstaller))
                RepairUninstallShortcuts(appDir, uninstaller);
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[INSTALL] Couldn't update the installed-apps entry: {ex.Message}");
        }
    }

    private static void SetIfDifferent(RegistryKey key, string name, string value)
    {
        if (string.Equals(key.GetValue(name) as string, value, StringComparison.Ordinal))
            return;
        key.SetValue(name, value);
        TraceLog.Write($"[INSTALL] Installed-apps {name} set to {value}");
    }

    private static long FolderSize(string dir)
    {
        try
        {
            return new DirectoryInfo(dir)
                .EnumerateFiles("*", SearchOption.AllDirectories)
                .Sum(f => f.Length);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Points existing "Uninstall" shortcuts (Desktop, Start menu, or the place saved by the
    /// installer) at uninstall.exe when they still target the old unins000.exe or a missing file.
    /// </summary>
    private static void RepairUninstallShortcuts(string appDir, string uninstaller)
    {
        var candidates = new[]
        {
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                UninstallLinkName
            ),
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                "Enhanced YouTube Downloader",
                UninstallLinkName
            ),
            Registry.CurrentUser.OpenSubKey(AppKey)?.GetValue("UninstallShortcut") as string,
        };

        foreach (var link in candidates.Where(p => !string.IsNullOrEmpty(p)).Distinct())
        {
            if (!File.Exists(link))
                continue;
            try
            {
                var shell = Activator.CreateInstance(
                    Type.GetTypeFromProgID("WScript.Shell", throwOnError: true)!
                )!;
                var shortcut = Invoke(shell, "CreateShortcut", link!)!;
                var target = Get(shortcut, "TargetPath") as string ?? string.Empty;
                if (
                    string.Equals(target, uninstaller, StringComparison.OrdinalIgnoreCase)
                    || (
                        File.Exists(target)
                        && !Path.GetFileName(target)
                            .StartsWith("unins", StringComparison.OrdinalIgnoreCase)
                    )
                )
                    continue; // already correct, or points to something else on purpose

                Set(shortcut, "TargetPath", uninstaller);
                Set(shortcut, "WorkingDirectory", appDir);
                Set(
                    shortcut,
                    "IconLocation",
                    Path.Combine(appDir, "EnhancedYoutubeDownloader.exe") + ",0"
                );
                Invoke(shortcut, "Save");

                using var appKey = Registry.CurrentUser.CreateSubKey(AppKey);
                appKey.SetValue("UninstallShortcut", link!);
                TraceLog.Write($"[INSTALL] Uninstall shortcut repaired: {link}");
            }
            catch (Exception ex)
            {
                TraceLog.Write($"[INSTALL] Couldn't repair {link}: {ex.Message}");
            }
        }
    }

    private static object? Invoke(object target, string name, params object[] args) =>
        target.GetType().InvokeMember(name, BindingFlags.InvokeMethod, null, target, args);

    private static object? Get(object target, string name) =>
        target.GetType().InvokeMember(name, BindingFlags.GetProperty, null, target, null);

    private static void Set(object target, string name, object value) =>
        target
            .GetType()
            .InvokeMember(name, BindingFlags.SetProperty, null, target, new[] { value });
}
