using System.Collections.Concurrent;
using System.Threading.Channels;
using Microsoft.Extensions.Options;
using YoutubeDLSharp;

namespace EnhancedYoutubeDownloader.Web.Services;

/// <summary>
/// Holds jobs in memory, queues them, and runs a fixed number of yt-dlp workers.
/// One server instance only: jobs are lost on restart, which is fine because files are
/// temporary anyway.
/// </summary>
public sealed class DownloadJobService : BackgroundService
{
    private readonly ConcurrentDictionary<string, DownloadJob> _jobs = new();
    private readonly Channel<DownloadJob> _queue;
    private readonly WebDownloaderOptions _options;
    private readonly YtDlpRunner _runner;
    private readonly ILogger<DownloadJobService> _logger;
    private readonly object _admitLock = new();

    public DownloadJobService(
        IOptions<WebDownloaderOptions> options,
        YtDlpRunner runner,
        ILogger<DownloadJobService> logger
    )
    {
        _options = options.Value;
        _runner = runner;
        _logger = logger;
        _queue = Channel.CreateBounded<DownloadJob>(
            new BoundedChannelOptions(Math.Max(1, _options.MaxQueuedJobs)) { FullMode = BoundedChannelFullMode.Wait }
        );
    }

    public DownloadJob? Get(string id) => _jobs.TryGetValue(id, out var job) ? job : null;

    public IEnumerable<DownloadJob> All => _jobs.Values;

    /// <summary>Queues a job, or throws <see cref="UserFacingException"/> when limits are hit.</summary>
    public DownloadJob Enqueue(VideoInfo video, OutputFormat format, int height, string clientKey)
    {
        lock (_admitLock)
        {
            if (_jobs.Values.Count(j => j.IsActive && j.ClientKey == clientKey) >= _options.MaxActiveJobsPerIp)
                throw new UserFacingException("You already have downloads in progress. Wait for them to finish first.");

            var job = new DownloadJob
            {
                Id = Guid.NewGuid().ToString("N"),
                Video = video,
                Format = format,
                Height = Math.Clamp(height, 144, _options.MaxVideoHeight),
                ClientKey = clientKey,
            };

            if (!_queue.Writer.TryWrite(job))
                throw new UserFacingException("The server is busy right now. Please try again in a few minutes.");

            _jobs[job.Id] = job;
            _logger.LogInformation("Job {JobId} queued: {Url} {Format} {Height}p", job.Id, video.Url, format, job.Height);
            return job;
        }
    }

    public int QueuePosition(DownloadJob job) =>
        job.Status != JobStatus.Queued
            ? 0
            : _jobs.Values.Count(j => j.Status == JobStatus.Queued && j.CreatedAt < job.CreatedAt) + 1;

    /// <summary>Removes a job and its files (used by cleanup).</summary>
    public void Remove(DownloadJob job)
    {
        if (!_jobs.TryRemove(job.Id, out _))
            return;
        job.Cancellation.Cancel();
        DeleteFolder(JobFolder(job));
        job.Cancellation.Dispose();
    }

    public string JobFolder(DownloadJob job) => Path.Combine(_options.WorkFolder, "jobs", job.Id);

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var workers = Enumerable
            .Range(0, Math.Max(1, _options.MaxConcurrentDownloads))
            .Select(_ => Task.Run(() => WorkerAsync(stoppingToken), stoppingToken));
        return Task.WhenAll(workers);
    }

    private async Task WorkerAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            if (!_jobs.ContainsKey(job.Id) || job.Cancellation.IsCancellationRequested)
                continue;

            await RunJobAsync(job, stoppingToken);
        }
    }

    private async Task RunJobAsync(DownloadJob job, CancellationToken stoppingToken)
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, job.Cancellation.Token);
        linked.CancelAfter(TimeSpan.FromMinutes(_options.DownloadTimeoutMinutes));

        job.Status = JobStatus.Downloading;
        var folder = JobFolder(job);
        var parts = job.Format == OutputFormat.Mp4 ? 2 : 1;
        var finishedParts = 0;
        var last = 0.0;

        var progress = new Progress<DownloadProgress>(p =>
        {
            if (p.State == DownloadState.PostProcessing)
            {
                job.Status = JobStatus.Processing;
                job.Progress = 99;
                return;
            }
            if (p.State != DownloadState.Downloading)
                return;

            // Video and audio download one after the other, each from 0 to 100%.
            if (p.Progress + 0.3 < last && finishedParts < parts - 1)
                finishedParts++;
            last = p.Progress;
            job.Progress = Math.Min(98, Math.Max(job.Progress, (finishedParts + p.Progress) / parts * 100));
        });

        try
        {
            var file = await _runner.DownloadAsync(job, folder, progress, linked.Token);
            var info = new FileInfo(file);

            job.FilePath = file;
            job.FileSize = info.Length;
            job.DownloadName = SafeFileName(job.Video.Title) + info.Extension.ToLowerInvariant();
            job.ReadyAt = DateTimeOffset.UtcNow;
            job.ExpiresAt = job.ReadyAt.Value.AddMinutes(_options.FileLifetimeMinutes);
            job.Progress = 100;
            job.Status = JobStatus.Ready;
            _logger.LogInformation("Job {JobId} ready ({Size} bytes)", job.Id, info.Length);
        }
        catch (UserFacingException ex)
        {
            Fail(job, ex.Message);
        }
        catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested && !job.Cancellation.IsCancellationRequested)
        {
            Fail(job, "This download took too long and was stopped. Try a lower quality or MP3.");
        }
        catch (OperationCanceledException)
        {
            Fail(job, "This download was canceled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Job {JobId} crashed", job.Id);
            Fail(job, "Something went wrong on our side. Please try again.");
        }
    }

    private void Fail(DownloadJob job, string message)
    {
        job.Status = JobStatus.Failed;
        job.Error = message;
        job.ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(10);
        DeleteFolder(JobFolder(job));
    }

    internal static string SafeFileName(string title)
    {
        var invalid = Path.GetInvalidFileNameChars().Concat(['/', '\\', ':', '*', '?', '"', '<', '>', '|']).ToHashSet();
        var cleaned = new string(title.Select(c => invalid.Contains(c) || char.IsControl(c) ? ' ' : c).ToArray());
        cleaned = string.Join(' ', cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Trim('.', ' ');
        if (cleaned.Length > 120)
            cleaned = cleaned[..120].TrimEnd();
        return cleaned.Length == 0 ? "video" : cleaned;
    }

    private void DeleteFolder(string folder)
    {
        try
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning("Could not delete {Folder}: {Message}", folder, ex.Message);
        }
    }
}

/// <summary>Deletes expired jobs and files every minute, and leftovers on startup.</summary>
public sealed class CleanupService(
    DownloadJobService jobs,
    IOptions<WebDownloaderOptions> options,
    ILogger<CleanupService> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var root = options.Value.WorkFolder;
        try
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
            Directory.CreateDirectory(root);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning("Could not reset work folder {Folder}: {Message}", root, ex.Message);
        }

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var now = DateTimeOffset.UtcNow;
            foreach (var job in jobs.All.Where(j => j.ExpiresAt is { } e && e <= now).ToList())
            {
                jobs.Remove(job);
                logger.LogInformation("Job {JobId} expired and was deleted", job.Id);
            }
        }
    }
}
