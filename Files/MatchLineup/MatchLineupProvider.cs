namespace i28511.Hattrick.ApiTrick.Files.MatchLineup;

/// <summary>Default implementation of <see cref="IMatchLineupProvider"/>.</summary>
public sealed class MatchLineupProvider : IMatchLineupProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public MatchLineupProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<MatchLineupData> GetMatchLineupAsync(GetMatchLineupRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<MatchLineupData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
