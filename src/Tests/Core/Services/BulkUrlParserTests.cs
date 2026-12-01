using EnhancedYoutubeDownloader.Core.Utils;
using FluentAssertions;
using Xunit;

namespace EnhancedYoutubeDownloader.Tests.Core.Services;

public class BulkUrlParserTests
{
    private const string Zoo = "https://www.youtube.com/watch?v=jNQXAC9IVRw";
    private const string Bunny = "https://www.youtube.com/watch?v=aqz-KE-bpKQ";
    private const string TikTok = "https://www.tiktok.com/@scout2015/video/6718335390845095173";
    private const string Tweet = "https://x.com/NASA/status/1234567890123456789";
    private const string Insta = "https://www.instagram.com/reel/C0abcdEFGhi/";

    [Fact]
    public void CommaSeparated_SplitsIntoUrls()
    {
        var r = BulkUrlParser.Parse($"{Zoo},{Bunny},{TikTok}");
        r.Urls.Should().Equal(Zoo, Bunny, TikTok);
        r.IsBulk.Should().BeTrue();
    }

    [Fact]
    public void CommaAndSpaces_AreTrimmed()
    {
        var r = BulkUrlParser.Parse($"  {Zoo} ,   {Bunny} ,{TikTok}  ");
        r.Urls.Should().Equal(Zoo, Bunny, TikTok);
    }

    [Fact]
    public void LineBreaks_AsFromAPastedList()
    {
        var r = BulkUrlParser.Parse($"{Zoo}\r\n{Bunny}\n\n{Tweet}\r\n");
        r.Urls.Should().Equal(Zoo, Bunny, Tweet);
    }

    [Fact]
    public void SpacesAndMixedSeparators()
    {
        var r = BulkUrlParser.Parse($"{Zoo} {Bunny}\t{TikTok},\n{Insta}");
        r.Urls.Should().HaveCount(4);
    }

    [Fact]
    public void EmptyEntries_AreIgnored()
    {
        var r = BulkUrlParser.Parse($"{Zoo}, , ,,{Bunny},");
        r.Urls.Should().Equal(Zoo, Bunny);
        r.Flagged.Should().BeEmpty();
    }

    [Fact]
    public void Duplicates_AreRemoved_IncludingShortYouTubeLinks()
    {
        var r = BulkUrlParser.Parse($"{Zoo}, https://youtu.be/jNQXAC9IVRw, youtube.com/watch?v=jNQXAC9IVRw, {Bunny}, {Bunny}");
        r.Urls.Should().Equal(Zoo, Bunny);
        r.DuplicatesRemoved.Should().Be(3);
    }

    [Fact]
    public void YouTubeIds_AreCaseSensitive()
    {
        var r = BulkUrlParser.Parse("https://youtu.be/abcdefghijk https://youtu.be/ABCDEFGHIJK");
        r.Urls.Should().HaveCount(2);
    }

    [Fact]
    public void Words_AreFlaggedAsNotALink_AndDoNotFailTheBatch()
    {
        var r = BulkUrlParser.Parse($"{Zoo}, hello, {TikTok}");
        r.Urls.Should().Equal(Zoo, TikTok);
        r.Flagged.Should().ContainSingle(f => f.Text == "hello" && f.Reason == BulkParseResult.NotALink);
        r.IsBulk.Should().BeTrue();
    }

    [Fact]
    public void DrmSites_AreFlaggedAsUnsupported()
    {
        var r = BulkUrlParser.Parse($"{Zoo}, https://www.netflix.com/watch/80100172");
        r.Urls.Should().Equal(Zoo);
        r.Flagged.Should().ContainSingle(f => f.Reason.StartsWith("Not supported"));
    }

    [Fact]
    public void BareDomainsWithPath_GetHttps()
    {
        var r = BulkUrlParser.Parse("tiktok.com/@a/video/1, x.com/NASA/status/2");
        r.Urls.Should().Equal("https://tiktok.com/@a/video/1", "https://x.com/NASA/status/2");
    }

    [Fact]
    public void SingleUrl_IsNotBulk() => BulkUrlParser.Parse(Zoo).IsBulk.Should().BeFalse();

    [Fact]
    public void SearchText_IsNotBulk() =>
        BulkUrlParser.Parse("lofi study music 2024").IsBulk.Should().BeFalse();

    [Fact]
    public void MixedSources_KeepOrder()
    {
        var r = BulkUrlParser.Parse($"{TikTok}, {Zoo}, {Tweet}, {Insta}");
        r.Urls.Should().Equal(TikTok, Zoo, Tweet, Insta);
    }

    [Fact]
    public void PlaylistLinks_AreKept()
    {
        const string list = "https://www.youtube.com/playlist?list=PLx0sYbCqOb8TBPRdmBHs5Iftvv9TPboYG";
        BulkUrlParser.Parse($"{Zoo}, {list}").Urls.Should().Equal(Zoo, list);
    }
}
