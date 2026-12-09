namespace EnhancedYoutubeDownloader.Web.Services;

public enum OutputFormat
{
    Mp4,
    Mp3,
}

public enum JobStatus
{
    Queued,
    Downloading,
    Processing,
    Ready,
    Failed,
}

public sealed record VideoInfo(
    string Key,
    string Url,
    string Platform,
    string Title,
    string? Author,
    int? DurationSeconds,
    string? ThumbnailUrl,
    IReadOnlyList<int> Qualities,
    bool HasVideo
);

public sealed class DownloadJob
{
    public required string Id { get; init; }
    public required VideoInfo Video { get; init; }
    public required OutputFormat Format { get; init; }

    /// <summary>Maximum video height for MP4 (ignored for MP3).</summary>
    public required int Height { get; init; }

    public required string ClientKey { get; init; }
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;

    public JobStatus Status { get; set; } = JobStatus.Queued;
    public double Progress { get; set; }
    public string? Error { get; set; }
    public string? FilePath { get; set; }
    public string? DownloadName { get; set; }
    public long? FileSize { get; set; }
    public DateTimeOffset? ReadyAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }

    public CancellationTokenSource Cancellation { get; } = new();

    public bool IsActive => Status is JobStatus.Queued or JobStatus.Downloading or JobStatus.Processing;
}

/// <summary>A failure whose message is safe to show to visitors.</summary>
public sealed class UserFacingException(string message) : Exception(message);
