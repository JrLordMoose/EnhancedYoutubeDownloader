using EnhancedYoutubeDownloader.Web.Services;
using FluentAssertions;
using Xunit;

namespace EnhancedYoutubeDownloader.Tests.Web;

public class MediaUrlTests
{
    [Theory]
    [InlineData("https://www.youtube.com/watch?v=jNQXAC9IVRw", "jNQXAC9IVRw")]
    [InlineData("https://youtu.be/jNQXAC9IVRw?si=abc", "jNQXAC9IVRw")]
    [InlineData("youtube.com/shorts/jNQXAC9IVRw", "jNQXAC9IVRw")]
    [InlineData("https://m.youtube.com/watch?v=jNQXAC9IVRw&list=PL123", "jNQXAC9IVRw")]
    [InlineData("https://music.youtube.com/watch?v=jNQXAC9IVRw", "jNQXAC9IVRw")]
    [InlineData("jNQXAC9IVRw", "jNQXAC9IVRw")]
    public void YouTube_links_become_canonical_watch_urls(string input, string id)
    {
        var target = MediaUrl.TryParse(input, out var error);

        error.Should().BeNull();
        target!.YouTubeId.Should().Be(id);
        target.Url.Should().Be($"https://www.youtube.com/watch?v={id}");
    }

    [Theory]
    [InlineData("https://www.tiktok.com/@pokemonlife22/video/7059698374567611694", "TikTok")]
    [InlineData("https://www.instagram.com/reel/Chunk8-jurw/?igsh=xyz", "Instagram")]
    [InlineData("https://x.com/SpaceX/status/2077785645645209727", "X (Twitter)")]
    [InlineData("https://twitter.com/captainamerica/status/719944021058060289", "X (Twitter)")]
    [InlineData("https://www.facebook.com/video.php?v=274175099429670", "Facebook")]
    [InlineData("https://www.dailymotion.com/video/x5kesuj", "Dailymotion")]
    [InlineData("https://www.twitch.tv/videos/6528877", "Twitch")]
    [InlineData("https://soundcloud.com/ethmusic/lostin-powers-she-so-heavy", "SoundCloud")]
    [InlineData("https://streamable.com/moo", "Streamable")]
    [InlineData("https://www.pinterest.com/pin/664281013778109217/", "Pinterest")]
    [InlineData("https://bsky.app/profile/bsky.app/post/3l3vgf77uco2g", "Bluesky")]
    public void Supported_sites_are_accepted(string input, string platform)
    {
        var target = MediaUrl.TryParse(input, out var error);

        error.Should().BeNull();
        target!.Platform.Should().Be(platform);
        target.Url.Should().StartWith("https://");
    }

    [Fact]
    public void Url_is_taken_from_shared_text_and_tracking_is_dropped()
    {
        var target = MediaUrl.TryParse("Look at this! https://www.instagram.com/reel/Chunk8-jurw/?igsh=abc&utm_source=ig_web", out _);

        target!.Url.Should().Be("https://www.instagram.com/reel/Chunk8-jurw/");
    }

    [Theory]
    [InlineData("http://169.254.169.254/latest/meta-data")]
    [InlineData("http://localhost:5180/api/config")]
    [InlineData("http://127.0.0.1/")]
    [InlineData("https://example.com/video.mp4")]
    [InlineData("https://www.reddit.com/r/videos/comments/6rrwyj/x/")]
    [InlineData("https://vimeo.com/76979871")]
    [InlineData("https://www.bilibili.com/video/BV13x41117TL")]
    [InlineData("https://rumble.com/vdmum1-moose-the-dog-helps-girls-dig-a-snow-fort.html")]
    [InlineData("https://user:pass@x.com/a/status/1")]
    [InlineData("https://x.com:8443/a/status/1")]
    [InlineData("https://notyoutube.com/watch?v=jNQXAC9IVRw")]
    [InlineData("https://youtube.com.evil.example/watch?v=jNQXAC9IVRw")]
    [InlineData("file:///etc/passwd")]
    [InlineData("")]
    public void Unsupported_or_unsafe_links_are_refused(string input)
    {
        MediaUrl.TryParse(input, out var error).Should().BeNull();
        error.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [InlineData("https://www.youtube.com/playlist?list=PL123")]
    [InlineData("https://www.youtube.com/@mkbhd")]
    [InlineData("https://www.tiktok.com/@someone")]
    [InlineData("https://x.com/someone")]
    [InlineData("https://www.instagram.com/someone/")]
    [InlineData("https://soundcloud.com/ethmusic/sets/album")]
    public void Profiles_and_playlists_are_refused(string input)
    {
        MediaUrl.TryParse(input, out var error).Should().BeNull();
        error.Should().Contain("ingle");
    }
}

public class WebDownloadHelpersTests
{
    [Fact]
    public void Mp4_format_prefers_h264_and_caps_height()
    {
        var format = YtDlpRunner.BuildMp4Format(720);

        format.Should().StartWith("bv*[height<=720][vcodec^=avc1]+ba[ext=m4a]");
        format.Should().EndWith("/b");
    }

    [Theory]
    [InlineData("Me at the zoo", "Me at the zoo")]
    [InlineData("a/b\\c:d*e?f\"g<h>i|j", "a b c d e f g h i j")]
    [InlineData("...", "video")]
    public void File_names_are_safe(string title, string expected) =>
        DownloadJobService.SafeFileName(title).Should().Be(expected);

    [Theory]
    [InlineData("ERROR: [youtube] x: Sign in to confirm you're not a bot", "YouTube", "bot")]
    [InlineData("ERROR: [Reddit] x: Account authentication is required", "Reddit", "signed-in")]
    [InlineData("ERROR: [vimeo] 1: HTTP Error 404: Not Found", "Vimeo", "unavailable")]
    [InlineData("ERROR: [youtube] x: Private video", "YouTube", "private")]
    public void Failures_get_readable_messages(string raw, string platform, string expected) =>
        YtDlpRunner.DescribeFailure(raw, platform).Should().Contain(expected);

    [Theory]
    [InlineData("ERROR: [TikTok] 7718127640934206733: This post may not be comfortable for some audiences. Log in for access. Use --cookies-from-browser or --cookies for the authentication.", "TikTok")]
    [InlineData("ERROR: [youtube] abc: Sign in to confirm your age. This video may be inappropriate for some users. Use --cookies-from-browser or --cookies for the authentication.", "YouTube")]
    [InlineData("ERROR: [twitter] 123: NSFW tweet requires authentication. Use --cookies-from-browser or --cookies for the authentication.", "X (Twitter)")]
    [InlineData("ERROR: [Instagram] abc: This content may be inappropriate: it was flagged as sensitive content.", "Instagram")]
    [InlineData("ERROR: [Dailymotion] x7: This video is age restricted. Use --cookies for the authentication.", "Dailymotion")]
    [InlineData("ERROR: [Reddit] abc: This post is marked NSFW (over 18). Account authentication is required.", "Reddit")]
    public void Sensitive_or_age_restricted_posts_on_any_site_point_to_the_desktop_app(string raw, string platform)
    {
        var message = YtDlpRunner.DescribeFailure(raw, platform);

        message.Should().StartWith(platform).And.Contain("sensitive or age-restricted").And.Contain("desktop app");
    }

    [Fact]
    public void A_logged_in_warning_alone_is_not_an_adult_gate() =>
        YtDlpRunner.IsSignedInAdultsOnly(
            "WARNING: [BiliBili] Subtitles are only available when logged in. Use --cookies for 18+ content\nERROR: [BiliBili] x: Unsupported URL")
            .Should().BeFalse();

    [Fact]
    public void Rate_limits_get_a_try_again_message()
    {
        YtDlpRunner.DescribeFailure("ERROR: [Instagram] x: Unable to download webpage: HTTP Error 429: Too Many Requests", "Instagram")
            .Should().Contain("try again in a few minutes");
    }
}
