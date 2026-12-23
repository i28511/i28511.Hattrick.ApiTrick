namespace i28511.Hattrick.ApiTrick.Files.Bookmarks;

/// <summary>Registration of the bookmarks file.</summary>
public static class BookmarksExtensions
{
    /// <summary>Adds the bookmarks provider (<see cref="IBookmarksProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddBookmarksFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IBookmarksProvider, BookmarksProvider, BookmarksData, V1_0.BookmarksParser>();
}
