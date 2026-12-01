using EnhancedYoutubeDownloader.Core.Utils;
using FluentAssertions;
using Xunit;

namespace EnhancedYoutubeDownloader.Tests.Core.Services;

public class DuplicateFileNamingTests
{
    private static readonly string Dir = Path.Combine(Path.GetTempPath(), "eyd-dup");

    private static string Next(string fileName, params string[] existing) =>
        Path.GetFileName(DuplicateFileNaming.GetNextCopyPath(Path.Combine(Dir, fileName), existing));

    [Fact]
    public void FirstCopy_IsNumberOne() =>
        Next("Video.mp4", "Video.mp4").Should().Be("Video (1).mp4");

    [Fact]
    public void SecondCopy_IsNumberTwo() =>
        Next("Video.mp4", "Video.mp4", "Video (1).mp4").Should().Be("Video (2).mp4");

    [Fact]
    public void ThirdCopy_IsNumberThree() =>
        Next("Video.mp4", "Video.mp4", "Video (1).mp4", "Video (2).mp4").Should().Be("Video (3).mp4");

    [Fact]
    public void UsesHighestPlusOne_DoesNotFillGaps() =>
        Next("Video.mp4", "Video.mp4", "Video (2).mp4").Should().Be("Video (3).mp4");

    [Fact]
    public void KeepsExtension_AndIgnoresOtherExtensions() =>
        Next("Video.mp3", "Video.mp3", "Video (5).mp4").Should().Be("Video (1).mp3");

    [Fact]
    public void NameWithSpacesAndParentheses_IsMatchedLiterally() =>
        Next("My Song (Live) 2024.mp4", "My Song (Live) 2024.mp4", "My Song (Live) 2024 (1).mp4")
            .Should()
            .Be("My Song (Live) 2024 (2).mp4");

    [Fact]
    public void NameEndingInNumberInParentheses_GetsItsOwnSequence() =>
        Next("Track (2).mp4", "Track (2).mp4", "Track (3).mp4").Should().Be("Track (2) (1).mp4");

    [Fact]
    public void RegexCharactersInName_AreEscaped() =>
        Next("a+b [x].mp4", "a+b [x].mp4", "a+b [x] (4).mp4").Should().Be("a+b [x] (5).mp4");

    [Fact]
    public void IsCaseInsensitive_LikeWindows() =>
        Next("video.MP4", "Video.mp4", "VIDEO (7).mp4").Should().Be("video (8).MP4");

    [Fact]
    public void NeverReturnsATakenName() =>
        Path.GetFileName(
                DuplicateFileNaming.GetNextCopyPath(
                    Path.Combine(Dir, "Video.mp4"),
                    new[] { "Video.mp4" },
                    p => Path.GetFileName(p) == "Video (1).mp4"
                )
            )
            .Should()
            .Be("Video (2).mp4");

    [Fact]
    public void OnDisk_CreatesOneTwoThreeInOrder_WithoutOverwriting()
    {
        var dir = Path.Combine(Path.GetTempPath(), "eyd-dup-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var original = Path.Combine(dir, "Me at the (zoo).mp4");
            File.WriteAllText(original, "original");

            var names = new List<string>();
            for (var i = 0; i < 3; i++)
            {
                var copy = DuplicateFileNaming.GetNextCopyPath(original);
                File.Exists(copy).Should().BeFalse();
                File.WriteAllText(copy, "copy");
                names.Add(Path.GetFileName(copy));
            }

            names.Should().Equal("Me at the (zoo) (1).mp4", "Me at the (zoo) (2).mp4", "Me at the (zoo) (3).mp4");
            File.ReadAllText(original).Should().Be("original");
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }
}
