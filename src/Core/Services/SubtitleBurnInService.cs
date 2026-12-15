using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using EnhancedYoutubeDownloader.Shared.Interfaces;

namespace EnhancedYoutubeDownloader.Core.Services;

using EnhancedYoutubeDownloader.Core.Utils;

/// <summary>
/// Service for burning professional-styled subtitles into videos using FFmpeg
/// </summary>
public class SubtitleBurnInService : ISubtitleBurnInService
{
    private readonly string _ffmpegPath;
    private readonly string _ffprobePath;

    public SubtitleBurnInService()
    {
        _ffmpegPath = ToolPaths.Ffmpeg;
        _ffprobePath = ToolPaths.Ffprobe;
    }

    public async Task<bool> BurnSubtitlesAsync(
        string videoPath,
        string subtitlePath,
        string outputPath,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            if (!File.Exists(videoPath))
                throw new FileNotFoundException($"Video file not found: {videoPath}");

            if (!File.Exists(subtitlePath))
                throw new FileNotFoundException($"Subtitle file not found: {subtitlePath}");

            if (!File.Exists(_ffmpegPath))
                throw new FileNotFoundException($"FFmpeg not found: {_ffmpegPath}");

            // Escape paths for FFmpeg subtitles filter
            // FFmpeg filter syntax requires escaping special characters: \ : ' [ ] ( )
            // Reference: https://ffmpeg.org/ffmpeg-filters.html#toc-Filtergraph-syntax-1
            var escapedSubtitlePath = EscapeSubtitlePath(subtitlePath);

            // Build FFmpeg subtitle filter with professional styling
            // Fixed settings: Font size 24, black semi-transparent background
            var subtitleFilter =
                $"subtitles='{escapedSubtitlePath}':force_style='"
                + $"FontName=Arial,"
                + $"FontSize=24,"
                + $"PrimaryColour=&H00FFFFFF,"
                + // White text
                $"OutlineColour=&H00000000,"
                + // Black outline
                $"BackColour=&H40000000,"
                + // Black background with 75% opacity
                $"BorderStyle=4,"
                + // Box background
                $"Outline=1,"
                + // Text outline thickness
                $"Shadow=0,"
                + // No shadow
                $"MarginV=20,"
                + // Bottom margin
                $"Alignment=2'"; // Bottom center

            // Build FFmpeg command
            var arguments =
                $"-i \"{videoPath}\" -vf \"{subtitleFilter}\" -c:a copy -y \"{outputPath}\"";

            TraceLog.Write($"[BURN-SUBS] Starting FFmpeg process...");
            TraceLog.Write($"[BURN-SUBS] Command: {_ffmpegPath} {arguments}");

            var processInfo = new ProcessStartInfo
            {
                FileName = _ffmpegPath,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
            };

            Process? process = null;

            try
            {
                process = new Process { StartInfo = processInfo };

                // Get total duration for progress reporting
                var duration = await GetVideoDurationAsync(videoPath, cancellationToken);

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (string.IsNullOrEmpty(e.Data))
                        return;

                    // Parse FFmpeg progress output
                    // Example: "frame= 1234 fps=30 size=  12345kB time=00:00:41.23 bitrate=..."
                    var timeMatch = Regex.Match(e.Data, @"time=(\d{2}):(\d{2}):(\d{2}\.\d{2})");
                    if (timeMatch.Success && duration > 0)
                    {
                        try
                        {
                            var hours = int.Parse(timeMatch.Groups[1].Value);
                            var minutes = int.Parse(timeMatch.Groups[2].Value);
                            var seconds = double.Parse(timeMatch.Groups[3].Value);
                            var currentTime = hours * 3600 + minutes * 60 + seconds;

                            var progressValue = Math.Min(currentTime / duration, 1.0);
                            progress?.Report(progressValue);
                        }
                        catch (Exception ex)
                        {
                            TraceLog.Write($"[BURN-SUBS] Failed to parse progress: {ex.Message}");
                        }
                    }
                };

                // Consume stdout to prevent blocking
                process.OutputDataReceived += (sender, e) => { };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                await process.WaitForExitAsync(cancellationToken);

                if (process.ExitCode != 0)
                {
                    TraceLog.Write($"[BURN-SUBS] FFmpeg exited with code: {process.ExitCode}");
                    return false;
                }

                progress?.Report(1.0);
                TraceLog.Write($"[BURN-SUBS] Subtitles burned successfully: {outputPath}");
                return true;
            }
            catch (OperationCanceledException)
            {
                try
                {
                    if (process != null && !process.HasExited)
                    {
                        process.Kill(entireProcessTree: true);
                        TraceLog.Write($"[BURN-SUBS] FFmpeg process killed due to cancellation");
                    }
                }
                catch (Exception ex)
                {
                    TraceLog.Write($"[BURN-SUBS] Failed to kill process: {ex.Message}");
                }
                throw;
            }
            finally
            {
                process?.Dispose();
            }
        }
        catch (OperationCanceledException)
        {
            // Pause/Cancel must reach the caller; returning false made the download end as
            // Completed after the user had canceled it (and its files were already deleted)
            throw;
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[BURN-SUBS] Error: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Gets the duration of a video file in seconds
    /// </summary>
    private async Task<double> GetVideoDurationAsync(
        string videoPath,
        CancellationToken cancellationToken
    )
    {
        try
        {
            if (!File.Exists(_ffprobePath))
            {
                TraceLog.Write(
                    $"[BURN-SUBS] ffprobe not found at {_ffprobePath}, progress reporting disabled"
                );
                return 0;
            }

            var arguments =
                $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{videoPath}\"";

            var processInfo = new ProcessStartInfo
            {
                FileName = _ffprobePath,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
            };

            using var process = new Process { StartInfo = processInfo };
            process.Start();

            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);

            if (double.TryParse(output.Trim(), out var duration))
                return duration;

            return 0;
        }
        catch (Exception ex)
        {
            TraceLog.Write($"[BURN-SUBS] Failed to get video duration: {ex.Message}");
            return 0;
        }
    }

    /// <summary>
    /// Escapes special characters in file paths for FFmpeg subtitles filter
    /// </summary>
    /// <remarks>
    /// FFmpeg's subtitles filter requires proper escaping of special characters in file paths.
    /// The escaping requirements differ between Windows and Unix-like systems due to path separators.
    ///
    /// Characters that need escaping in filter parameters:
    /// - Backslash (\) - Path separator on Windows, escape character in FFmpeg
    /// - Colon (:) - Drive letter separator on Windows, option separator in FFmpeg filters
    /// - Single quote (') - Quote character in filter strings
    /// - Parentheses ((), ) - Special characters in filter syntax
    /// - Square brackets ([, ]) - Special characters in filter syntax
    ///
    /// References:
    /// - https://ffmpeg.org/ffmpeg-filters.html#toc-Filtergraph-syntax-1
    /// - https://stackoverflow.com/questions/45916331/escape-special-characters-in-ffmpeg-subtitle-filename
    /// </remarks>
    private static string EscapeSubtitlePath(string path)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            // Windows path escaping for FFmpeg subtitles filter
            // Order matters: escape backslashes first, then other special characters

            // 1. Escape backslashes: \ → \\\\ (quadruple backslash)
            //    Windows paths use backslash as separator, FFmpeg needs them escaped
            var escaped = path.Replace("\\", "\\\\\\\\");

            // 2. Escape colons: : → \\: (double backslash + colon)
            //    Drive letters (C:) need special handling
            escaped = escaped.Replace(":", "\\\\:");

            // 3. Escape single quotes: ' → \\' (double backslash + quote)
            escaped = escaped.Replace("'", "\\\\'");

            // 4. Escape parentheses: ( → \( and ) → \)
            //    These are special filter syntax characters
            escaped = escaped.Replace("(", "\\(");
            escaped = escaped.Replace(")", "\\)");

            // 5. Escape square brackets: [ → \[ and ] → \]
            escaped = escaped.Replace("[", "\\[");
            escaped = escaped.Replace("]", "\\]");

            return escaped;
        }
        else
        {
            // Unix/Linux/macOS path escaping for FFmpeg subtitles filter
            // Forward slashes don't need escaping, but other special characters do

            var escaped = path;

            // 1. Escape backslashes (rare on Unix, but could be in filenames)
            escaped = escaped.Replace("\\", "\\\\");

            // 2. Escape colons: : → \:
            escaped = escaped.Replace(":", "\\:");

            // 3. Escape single quotes: ' → \'
            escaped = escaped.Replace("'", "\\'");

            // 4. Escape parentheses
            escaped = escaped.Replace("(", "\\(");
            escaped = escaped.Replace(")", "\\)");

            // 5. Escape square brackets
            escaped = escaped.Replace("[", "\\[");
            escaped = escaped.Replace("]", "\\]");

            return escaped;
        }
    }

    public async Task<bool> EmbedSubtitlesAsync(
        string videoPath,
        string subtitlePath,
        CancellationToken cancellationToken = default
    )
    {
        if (!File.Exists(videoPath) || !File.Exists(subtitlePath) || !File.Exists(_ffmpegPath))
        {
            TraceLog.Write("[EMBED-SUBS] Missing video, subtitle or ffmpeg; skipping");
            return false;
        }

        var extension = Path.GetExtension(videoPath);
        var codec =
            extension.Equals(".webm", StringComparison.OrdinalIgnoreCase) ? "webvtt"
            : extension.Equals(".mkv", StringComparison.OrdinalIgnoreCase) ? "srt"
            : "mov_text";
        var tempOutput = Path.Combine(
            Path.GetDirectoryName(videoPath) ?? string.Empty,
            $"{Path.GetFileNameWithoutExtension(videoPath)}.subs-tmp{extension}"
        );

        var args = new[]
        {
            "-y",
            "-hide_banner",
            "-loglevel",
            "error",
            "-i",
            videoPath,
            "-i",
            subtitlePath,
            "-map",
            "0",
            "-map",
            "1:0",
            "-c",
            "copy",
            "-c:s",
            codec,
            tempOutput,
        };

        if (!await RunFfmpegAsync(args, cancellationToken) || !File.Exists(tempOutput))
        {
            if (File.Exists(tempOutput))
                File.Delete(tempOutput);
            return false;
        }

        File.Move(tempOutput, videoPath, overwrite: true);
        TraceLog.Write($"[EMBED-SUBS] Embedded {codec} subtitles into {videoPath}");
        return true;
    }

    public Task<bool> ExtractWavAudioAsync(
        string videoPath,
        string wavOutputPath,
        CancellationToken cancellationToken = default
    )
    {
        var args = new[]
        {
            "-y",
            "-hide_banner",
            "-loglevel",
            "error",
            "-i",
            videoPath,
            "-vn",
            "-ac",
            "1",
            "-ar",
            "16000",
            "-c:a",
            "pcm_s16le",
            wavOutputPath,
        };
        return RunFfmpegAsync(args, cancellationToken);
    }

    private async Task<bool> RunFfmpegAsync(
        IEnumerable<string> args,
        CancellationToken cancellationToken
    )
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = _ffmpegPath,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
        };

        // ArgumentList quotes each value, so titles with spaces/quotes are passed safely
        foreach (var arg in args)
            startInfo.ArgumentList.Add(arg);

        using var process = new Process { StartInfo = startInfo };
        process.Start();
        var stderrTask = process.StandardError.ReadToEndAsync(cancellationToken);
        var stdoutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);

        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException) { }
            throw;
        }

        await stdoutTask;
        var stderr = await stderrTask;
        if (process.ExitCode != 0)
        {
            TraceLog.Write($"[FFMPEG] Exit {process.ExitCode}: {stderr.Trim()}");
            return false;
        }

        return true;
    }
}
