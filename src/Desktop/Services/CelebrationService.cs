using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia.Threading;
using EnhancedYoutubeDownloader.Utils;

namespace EnhancedYoutubeDownloader.Services;

public enum Celebration
{
    /// <summary>"Your first download!": the first time someone downloads in a fresh install.</summary>
    FirstDownload,

    /// <summary>"You're up to date!": the first launch after an update installed.</summary>
    UpdateInstalled,
}

/// <summary>
/// Plays the short celebration animations (design/animations, embedded at build time). The main
/// window registers itself as the player; view models just ask for a celebration. Never throws:
/// a broken animation file must not get in the way of downloading.
/// </summary>
public class CelebrationService
{
    /// <summary>Set by MainView. Completes when the animation ends or is skipped.</summary>
    public Func<string, Task>? Player { get; set; }

    /// <summary>Test switch (EYD_CELEBRATE): keep the overlay up until clicked, up to 30 seconds.</summary>
    public bool HoldUntilDismissed { get; } =
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("EYD_CELEBRATE"));

    public Task PlayAsync(Celebration celebration)
    {
        var html = LoadHtml(celebration);
        if (html is null || Player is null)
            return Task.CompletedTask;

        return Dispatcher.UIThread.InvokeAsync(async () =>
        {
            try
            {
                await Player(html);
            }
            catch (Exception ex)
            {
                TraceLog.Write($"[CELEBRATE] {celebration} failed: {ex.Message}");
            }
        });
    }

    internal static string? LoadHtml(Celebration celebration)
    {
        var name = celebration switch
        {
            Celebration.FirstDownload => "first-download-desktop.html",
            _ => "update-celebration-desktop.html",
        };
        using var stream = typeof(CelebrationService).Assembly.GetManifestResourceStream(
            "Animations." + name
        );
        if (stream is null)
            return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>
    /// True when the system asks for less motion (Windows: Settings › Accessibility › Visual
    /// effects › Animation effects off). Then only the final frame is shown.
    /// </summary>
    public static bool PrefersReducedMotion()
    {
        if (!OperatingSystem.IsWindows())
            return false;
        try
        {
            var enabled = true;
            return SystemParametersInfo(SpiGetClientAreaAnimation, 0, ref enabled, 0) && !enabled;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private const uint SpiGetClientAreaAnimation = 0x1042;

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfo(
        uint uiAction,
        uint uiParam,
        [MarshalAs(UnmanagedType.Bool)] ref bool pvParam,
        uint fWinIni
    );
}
