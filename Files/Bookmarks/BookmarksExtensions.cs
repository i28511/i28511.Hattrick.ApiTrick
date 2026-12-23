using i28511.Hattrick.ApiTrick.Files.Bookmarks;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the bookmarks file.</summary>
public static class BookmarksExtensions
{
    /// <summary>Adds the bookmarks provider (<see cref="IBookmarksProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddBookmarksFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IBookmarksProvider, BookmarksProvider, BookmarksData, i28511.Hattrick.ApiTrick.Files.Bookmarks.V1_0.BookmarksParser>();
}
