using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.Bookmarks;

/// <summary>bookmarks: the user's bookmarks.</summary>
public sealed record BookmarksData
{
    /// <summary>The bookmarks.</summary>
    public required IReadOnlyList<BookmarksItem> Bookmarks { get; init; }
}

/// <summary>One bookmark. The meaning of the texts and object IDs depends on the bookmark type.</summary>
public sealed record BookmarksItem
{
    /// <summary>Bookmark ID. Not always numeric (forum bookmarks look like <c>c1609164</c>).</summary>
    public required string BookmarkId { get; init; }

    /// <summary>Bookmark type.</summary>
    public BookmarkType? BookmarkType { get; init; }

    /// <summary>Main text (for example the team, player or thread name).</summary>
    public string? Text { get; init; }

    /// <summary>Secondary text (for example the author of a forum post).</summary>
    public string? Text2 { get; init; }

    /// <summary>Main object ID (team, player, match, league unit, forum thread, ...).</summary>
    public long? ObjectId { get; init; }

    /// <summary>Secondary object ID (for example the post number in a thread).</summary>
    public long? ObjectId2 { get; init; }

    /// <summary>Third object ID (for example the author of a forum post).</summary>
    public long? ObjectId3 { get; init; }

    /// <summary>The user's comment.</summary>
    public string? Comment { get; init; }
}
