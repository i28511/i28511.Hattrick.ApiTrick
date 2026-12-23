using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Bookmarks;
using i28511.Hattrick.ApiTrick.Files.Bookmarks.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class BookmarksTests
{
    private const string Sample = "bookmarks-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<BookmarksParser, BookmarksData>(Sample);

        data.Bookmarks.Should().HaveCount(3);
        var first = data.Bookmarks[0];
        first.BookmarkId.Should().Be("172149136");
        first.BookmarkType.Should().Be(BookmarkType.LeagueUnits);
        first.Text.Should().Be("VI.1017");
        first.Text2.Should().BeNull();
        first.ObjectId.Should().Be(11039);
        first.ObjectId2.Should().BeNull();
        first.Comment.Should().BeNull();
        data.Bookmarks[1].BookmarkId.Should().Be("c1609164");
        var post = data.Bookmarks[2];
        post.BookmarkType.Should().Be(BookmarkType.ForumPosts);
        post.Text2.Should().Be("example_user");
        post.ObjectId.Should().Be(17361593);
        post.ObjectId2.Should().Be(1);
        post.ObjectId3.Should().Be(1000001);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<BookmarksParser, BookmarksData>(Sample, "Text", "ObjectID", "BookmarkTypeID", "Comment");

        data.Bookmarks.Should().HaveCount(3).And.OnlyContain(b => b.Text == null && b.ObjectId == null && b.BookmarkType == null);
        Samples.ParseWithout<BookmarksParser, BookmarksData>(Sample, "BookmarkList").Bookmarks.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddBookmarksFile());
        var provider = sp.GetRequiredService<IBookmarksProvider>();

        await provider.GetBookmarksAsync(new GetBookmarksRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, BookmarkType = BookmarkType.Players });
        chpp.Last.Query.Should().Contain("file", "bookmarks").And.Contain("version", "1.0").And.Contain("bookmarkTypeID", "2");

        await provider.GetBookmarksAsync(new GetBookmarksRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().Contain("file", "bookmarks").And.NotContainKey("bookmarkTypeID");
    }
}
