namespace i28511.Hattrick.ApiTrick.Files.Bookmarks;

/// <summary>Request for the CHPP file <c>bookmarks</c>.</summary>
public sealed record GetBookmarksRequest : HattrickRequest
{
    internal override string FileName => "bookmarks";

    /// <summary>Only bookmarks of this type. Null reads all bookmarks.</summary>
    [QueryParameter("bookmarkTypeID")]
    public Enums.BookmarkType? BookmarkType { get; init; }
}
