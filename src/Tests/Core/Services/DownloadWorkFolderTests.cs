using EnhancedYoutubeDownloader.Core.Services;
using EnhancedYoutubeDownloader.Core.Utils;
using FluentAssertions;
using Xunit;

namespace EnhancedYoutubeDownloader.Tests.Core.Services;

/// <summary>
/// Session 47: downloads run in a work folder and only replace the user's file on success;
/// progress reports run in order and stop with the run.
/// </summary>
public class DownloadWorkFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(),
        "eyd-work-" + Guid.NewGuid().ToString("N")
    );

    public DownloadWorkFolderTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private string WorkDir()
    {
        var dir = Path.Combine(_root, YtDlpDownloadService.WorkFolderName, "abcd1234");
        Directory.CreateDirectory(dir);
        return dir;
    }

    [Fact]
    public void PromoteWorkFiles_ReplacesExistingFileAndMovesSubtitlesButNotPartials()
    {
        var finalPath = Path.Combine(_root, "Video.mp4");
        File.WriteAllText(finalPath, "old");
        File.WriteAllText(Path.Combine(_root, "Video.en.srt"), "old subs");

        var work = WorkDir();
        var produced = Path.Combine(work, "Video.mp4");
        File.WriteAllText(produced, "new");
        File.WriteAllText(Path.Combine(work, "Video.en.srt"), "new subs");
        File.WriteAllText(Path.Combine(work, "Video.f137.mp4.part"), "partial");

        YtDlpDownloadService.PromoteWorkFiles(work, produced, finalPath);

        File.ReadAllText(finalPath).Should().Be("new");
        File.ReadAllText(Path.Combine(_root, "Video.en.srt")).Should().Be("new subs");
        File.Exists(Path.Combine(_root, "Video.f137.mp4.part")).Should().BeFalse();
    }

    [Fact]
    public void PromoteWorkFiles_NamesMp3SubtitlesAfterTheFile()
    {
        var finalPath = Path.Combine(_root, "Song.mp3");
        var work = WorkDir();
        var produced = Path.Combine(work, "Song.mp3");
        File.WriteAllText(produced, "audio");
        File.WriteAllText(Path.Combine(work, "Song.mp3.en.srt"), "subs");

        YtDlpDownloadService.PromoteWorkFiles(work, produced, finalPath);

        File.Exists(Path.Combine(_root, "Song.en.srt")).Should().BeTrue();
    }

    [Fact]
    public async Task DeleteDirectoryWithRetries_RemovesRunAndEmptySharedFolderOnly()
    {
        var work = WorkDir();
        File.WriteAllText(Path.Combine(work, "Video.mp4.part"), "partial");
        var shared = Path.GetDirectoryName(work)!;
        var other = Path.Combine(shared, "other123");
        Directory.CreateDirectory(other);

        await YtDlpDownloadService.DeleteDirectoryWithRetriesAsync(work);
        Directory.Exists(work).Should().BeFalse();
        Directory.Exists(shared).Should().BeTrue("another run still uses it");

        await YtDlpDownloadService.DeleteDirectoryWithRetriesAsync(other);
        Directory.Exists(shared).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteDirectoryWithRetries_WaitsForALockedFile()
    {
        var work = WorkDir();
        var file = Path.Combine(work, "Video.mp4.part");
        var stream = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.None);
        _ = Task.Delay(800).ContinueWith(_ => stream.Dispose());

        await YtDlpDownloadService.DeleteDirectoryWithRetriesAsync(work);

        Directory.Exists(work).Should().BeFalse();
    }

    [Fact]
    public async Task InlineProgress_ReportsInOrderAndStopsWhenCanceled()
    {
        var seen = new List<int>();
        using var cts = new CancellationTokenSource();
        var progress = new InlineProgress<int>(seen.Add, cts.Token);

        await Task.WhenAll(
            Enumerable.Range(0, 4).Select(t => Task.Run(() => progress.Report(t)))
        );
        for (var i = 10; i < 20; i++)
            progress.Report(i);
        cts.Cancel();
        progress.Report(99);

        seen.Should().HaveCount(14);
        seen.Skip(4).Should().Equal(Enumerable.Range(10, 10));
        seen.Should().NotContain(99);
    }
}
