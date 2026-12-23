namespace i28511.Hattrick.ApiTrick.Files.Bookmarks;

/// <summary>Provider for the CHPP file <c>bookmarks</c>.</summary>
public interface IBookmarksProvider
{
    /// <summary>Reads <c>bookmarks</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<BookmarksData> GetBookmarksAsync(GetBookmarksRequest request, CancellationToken cancellationToken = default);
}
