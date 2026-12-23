namespace i28511.Hattrick.ApiTrick.Files.Search;

/// <summary>Default implementation of <see cref="ISearchProvider"/>.</summary>
public sealed class SearchProvider : ISearchProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public SearchProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<SearchData> GetSearchAsync(
        GetSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<SearchData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
