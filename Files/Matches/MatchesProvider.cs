namespace i28511.Hattrick.ApiTrick.Files.Matches;

/// <summary>Default implementation of <see cref="IMatchesProvider"/>.</summary>
public sealed class MatchesProvider : IMatchesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public MatchesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<MatchesData> GetMatchesAsync(GetMatchesRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<MatchesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
