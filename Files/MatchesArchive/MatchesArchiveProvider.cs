namespace i28511.Hattrick.ApiTrick.Files.MatchesArchive;

/// <summary>Default implementation of <see cref="IMatchesArchiveProvider"/>.</summary>
public sealed class MatchesArchiveProvider : IMatchesArchiveProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public MatchesArchiveProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<MatchesArchiveData> GetMatchesArchiveAsync(GetMatchesArchiveRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<MatchesArchiveData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
