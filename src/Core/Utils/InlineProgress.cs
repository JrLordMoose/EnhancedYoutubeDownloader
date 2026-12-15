namespace EnhancedYoutubeDownloader.Core.Utils;

/// <summary>
/// An <see cref="IProgress{T}"/> that runs the handler right away, one report at a time, in
/// the order the reports come in. <see cref="Progress{T}"/> created off the UI thread posts
/// every report to the thread pool separately, so reports ran at the same time and out of
/// order: the bar and speed jumped backwards, and a late report from a stopped run could
/// overwrite the state of the next one. Reports stop once <paramref name="stopToken"/> is
/// cancelled (Pause, Cancel).
/// </summary>
internal sealed class InlineProgress<T>(Action<T> handler, CancellationToken stopToken = default)
    : IProgress<T>
{
    private readonly object _gate = new();

    public void Report(T value)
    {
        if (stopToken.IsCancellationRequested)
            return;

        lock (_gate)
        {
            if (stopToken.IsCancellationRequested)
                return;

            try
            {
                handler(value);
            }
            catch (Exception ex)
            {
                // A progress update must never break the download that reports it
                TraceLog.Write($"[PROGRESS] Handler error: {ex.Message}");
            }
        }
    }
}
