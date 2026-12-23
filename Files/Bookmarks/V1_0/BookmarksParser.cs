using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Bookmarks.V1_0;

/// <summary>Parser for bookmarks 1.0.</summary>
public sealed class BookmarksParser : ChppParser<BookmarksData>
{
    /// <inheritdoc/>
    public override string FileName => "bookmarks";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override BookmarksData Map(XElement root) => new()
    {
        Bookmarks = root.List("BookmarkList", "Bookmark", b => new BookmarksItem
        {
            BookmarkId = b.Str("BookmarkID"),
            BookmarkType = b.OptEnum<BookmarkType>("BookmarkTypeID"),
            Text = b.OptStr("Text"),
            Text2 = b.OptStr("Text2"),
            ObjectId = b.OptLong("ObjectID"),
            ObjectId2 = b.OptLong("ObjectID2"),
            ObjectId3 = b.OptLong("ObjectID3"),
            Comment = b.OptStr("Comment")
        })
    };
}
