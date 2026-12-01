using System.Globalization;
using System.Text;
using EnhancedYoutubeDownloader.Shared.Interfaces;
using Whisper.net;
using Whisper.net.Ggml;

namespace EnhancedYoutubeDownloader.Core.Services;
using EnhancedYoutubeDownloader.Core.Utils;

/// <summary>
/// Service for generating subtitles using OpenAI Whisper via Whisper.net
/// </summary>
public class SubtitleGenerationService : ISubtitleGenerationService, IDisposable
{
    // OpenAI Whisper "base" (multilingual), whisper.cpp GGML format: 147,951,465 bytes (~141 MB)
    private const string ModelName = "ggml-base.bin";
    private readonly string _modelDirectory;
    private readonly ISubtitleBurnInService _ffmpeg;
    private WhisperFactory? _whisperFactory;
    private bool _disposed;

    public string? LastFailureReason { get; private set; }

    public SubtitleGenerationService(ISubtitleBurnInService ffmpeg)
    {
        _ffmpeg = ffmpeg;
        // Store models in AppData
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        _modelDirectory = Path.Combine(appDataPath, "EnhancedYoutubeDownloader", "WhisperModels");
        Directory.CreateDirectory(_modelDirectory);
    }

    public async Task<bool> GenerateSubtitlesAsync(
        string videoFilePath,
        string outputSubtitlePath,
        string language = "auto",
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        LastFailureReason = null;
        var stage = "preparing";
        try
        {
            if (!File.Exists(videoFilePath))
            {
                LastFailureReason = "the downloaded video file couldn't be found";
                return false;
            }

            // Ensure model is downloaded (progress 0.0 - 0.2)
            progress?.Report(0.0);
            if (!await IsModelAvailableAsync())
            {
                stage = "model";
                await DownloadModelAsync(new Progress<double>(p => progress?.Report(p * 0.2)), cancellationToken);
            }

            progress?.Report(0.2);

            // Initialize Whisper factory if not already done
            stage = "load";
            var modelPath = Path.Combine(_modelDirectory, ModelName);
            _whisperFactory ??= WhisperFactory.FromPath(modelPath);

            // Create processor with language settings. Whisper reports real progress in
            // percent; map it to 0.3 - 0.95 of the overall bar.
            using var processor = _whisperFactory.CreateBuilder()
                .WithLanguage(string.IsNullOrWhiteSpace(language) ? "auto" : language)
                .WithProgressHandler(percent => progress?.Report(0.3 + Math.Clamp(percent, 0, 100) / 100.0 * 0.65))
                .Build();

            var subtitles = new List<SubtitleSegment>();
            var totalSegments = 0;

            // Whisper only accepts 16 kHz mono PCM WAV, so extract that from the video first
            stage = "audio";
            progress?.Report(0.25);
            var wavPath = Path.Combine(Path.GetTempPath(), $"eyd-whisper-{Guid.NewGuid():N}.wav");
            if (!await _ffmpeg.ExtractWavAudioAsync(videoFilePath, wavPath, cancellationToken))
            {
                TraceLog.Write("[AI-SUBS] Audio extraction failed");
                LastFailureReason = "the video's audio couldn't be read";
                return false;
            }

            stage = "transcribe";
            progress?.Report(0.3);

            try
            {
                await using var fileStream = File.OpenRead(wavPath);
                await foreach (var segment in processor.ProcessAsync(fileStream, cancellationToken))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    subtitles.Add(new SubtitleSegment
                    {
                        Index = ++totalSegments,
                        StartTime = segment.Start,
                        EndTime = segment.End,
                        Text = segment.Text.Trim()
                    });
                }
            }
            finally
            {
                if (File.Exists(wavPath))
                    File.Delete(wavPath);
            }

            progress?.Report(0.95);

            if (subtitles.Count == 0)
            {
                TraceLog.Write("[AI-SUBS] Whisper produced no speech segments");
                LastFailureReason = "no speech was found in the video";
                return false;
            }

            // Write SRT file
            await WriteSrtFileAsync(outputSubtitlePath, subtitles, cancellationToken);

            progress?.Report(1.0);
            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            TraceLog.Write($"Failed to generate subtitles ({stage}): {ex.Message}");
            LastFailureReason = stage switch
            {
                "model" => "the AI model (~141 MB) couldn't be downloaded. Check your internet connection and try again",
                "load" => @"the AI model couldn't be loaded. Delete %AppData%\EnhancedYoutubeDownloader\WhisperModels and try again",
                "audio" => "the video's audio couldn't be read",
                _ => $"transcription failed ({ex.Message})",
            };
            return false;
        }
    }

    public Task<bool> IsModelAvailableAsync()
    {
        var modelPath = Path.Combine(_modelDirectory, ModelName);
        return Task.FromResult(File.Exists(modelPath));
    }

    public async Task DownloadModelAsync(IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var modelPath = Path.Combine(_modelDirectory, ModelName);

            if (File.Exists(modelPath))
            {
                progress?.Report(1.0);
                return;
            }

            progress?.Report(0.0);

            // Download from Hugging Face (official Whisper.net models)
            var modelUrl = $"https://huggingface.co/ggerganov/whisper.cpp/resolve/main/{ModelName}";

            using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
            using var response = await httpClient.GetAsync(modelUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? 0;
            var downloadedBytes = 0L;

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            // Download to a temp file so an interrupted download never leaves a corrupt model
            var tempModelPath = modelPath + ".download";
            await using (var fileStream = new FileStream(tempModelPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
            {
                var buffer = new byte[8192];
                int bytesRead;

                while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);

                    downloadedBytes += bytesRead;

                    if (totalBytes > 0)
                    {
                        var downloadProgress = (double)downloadedBytes / totalBytes;
                        progress?.Report(downloadProgress);
                    }
                }
            }

            File.Move(tempModelPath, modelPath, overwrite: true);
            progress?.Report(1.0);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            TraceLog.Write($"Failed to download Whisper model: {ex.Message}");
            throw;
        }
    }

    private static async Task WriteSrtFileAsync(string outputPath, List<SubtitleSegment> segments, CancellationToken cancellationToken)
    {
        var sb = new StringBuilder();

        foreach (var segment in segments)
        {
            sb.AppendLine(segment.Index.ToString());
            sb.AppendLine($"{FormatSrtTime(segment.StartTime)} --> {FormatSrtTime(segment.EndTime)}");
            sb.AppendLine(segment.Text);
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(outputPath, sb.ToString(), Encoding.UTF8, cancellationToken);
    }

    private static string FormatSrtTime(TimeSpan time)
    {
        // SRT format: HH:MM:SS,mmm
        return $"{time.Hours:D2}:{time.Minutes:D2}:{time.Seconds:D2},{time.Milliseconds:D3}";
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _whisperFactory?.Dispose();
        _whisperFactory = null;
        _disposed = true;
    }

    private class SubtitleSegment
    {
        public int Index { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
