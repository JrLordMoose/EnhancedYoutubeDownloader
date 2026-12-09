using System;
using System.Diagnostics;
using System.IO;

namespace EnhancedYoutubeDownloader.Utils;

/// <summary>Opens the system file manager with a file selected (or its folder).</summary>
public static class FileReveal
{
    public static void ShowInFolder(string path)
    {
        var folder = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
        if (OperatingSystem.IsWindows() && File.Exists(path))
        {
            Process.Start(
                new ProcessStartInfo("explorer.exe", $"/select,\"{path}\"")
                {
                    UseShellExecute = true,
                }
            );
        }
        else if (OperatingSystem.IsMacOS() && File.Exists(path))
        {
            var startInfo = new ProcessStartInfo("open");
            startInfo.ArgumentList.Add("-R");
            startInfo.ArgumentList.Add(path);
            Process.Start(startInfo);
        }
        else if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
        {
            // Linux file managers have no common "select this file" option: open the folder
            Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });
        }
    }
}
