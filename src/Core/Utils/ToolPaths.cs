using System;
using System.IO;

namespace EnhancedYoutubeDownloader.Core.Utils;

/// <summary>
/// Paths of the tools bundled next to the app: yt-dlp.exe / ffmpeg.exe on Windows,
/// yt-dlp / ffmpeg (no extension) on Linux and macOS.
/// </summary>
public static class ToolPaths
{
    private static string Ext => OperatingSystem.IsWindows() ? ".exe" : string.Empty;

    public static string FileName(string tool) => tool + Ext;

    public static string InAppFolder(string tool) =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName(tool));

    public static string YtDlp => InAppFolder("yt-dlp");
    public static string Ffmpeg => InAppFolder("ffmpeg");
    public static string Ffprobe => InAppFolder("ffprobe");
    public static string QuickJs => InAppFolder("qjs");
}
