using System;
using System.IO;
using EnhancedYoutubeDownloader.Core.Utils;
using FluentAssertions;
using Xunit;

namespace EnhancedYoutubeDownloader.Tests.Core.Utils;

public class ToolPathsTests
{
    [Theory]
    [InlineData("yt-dlp")]
    [InlineData("ffmpeg")]
    [InlineData("ffprobe")]
    [InlineData("qjs")]
    public void FileName_HasExeOnlyOnWindows(string tool)
    {
        var expected = OperatingSystem.IsWindows() ? tool + ".exe" : tool;
        ToolPaths.FileName(tool).Should().Be(expected);
    }

    [Fact]
    public void Paths_AreInTheAppFolder()
    {
        var dir = AppDomain.CurrentDomain.BaseDirectory;
        foreach (
            var path in new[]
            {
                ToolPaths.YtDlp,
                ToolPaths.Ffmpeg,
                ToolPaths.Ffprobe,
                ToolPaths.QuickJs,
            }
        )
            Path.GetDirectoryName(path + "x")
                .Should()
                .Be(Path.GetDirectoryName(Path.Combine(dir, "x")));
    }
}
