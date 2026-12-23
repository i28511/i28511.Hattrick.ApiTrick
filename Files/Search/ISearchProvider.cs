namespace i28511.Hattrick.ApiTrick.Files.Search;

/// <summary>
/// Provider for search data.
/// </summary>
public interface ISearchProvider
{
    /// <summary>
    /// Gets the results of a search.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The search data.</returns>
    Task<SearchData> GetSearchAsync(
        GetSearchRequest request,
        CancellationToken cancellationToken = default);
}
