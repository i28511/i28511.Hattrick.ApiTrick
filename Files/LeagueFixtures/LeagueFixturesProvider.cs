namespace i28511.Hattrick.ApiTrick.Files.LeagueFixtures;

/// <summary>Default implementation of <see cref="ILeagueFixturesProvider"/>.</summary>
public sealed class LeagueFixturesProvider : ILeagueFixturesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public LeagueFixturesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<LeagueFixturesData> GetLeagueFixturesAsync(
        GetLeagueFixturesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LeagueFixturesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
