namespace i28511.Hattrick.ApiTrick.Files.Bookmarks;

/// <summary>Default implementation of <see cref="IBookmarksProvider"/>.</summary>
public sealed class BookmarksProvider : IBookmarksProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public BookmarksProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<BookmarksData> GetBookmarksAsync(GetBookmarksRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<BookmarksData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
