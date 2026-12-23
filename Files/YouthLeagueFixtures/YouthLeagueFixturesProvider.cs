namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures;

/// <summary>Default implementation of <see cref="IYouthLeagueFixturesProvider"/>.</summary>
public sealed class YouthLeagueFixturesProvider : IYouthLeagueFixturesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public YouthLeagueFixturesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<YouthLeagueFixturesData> GetYouthLeagueFixturesAsync(
        GetYouthLeagueFixturesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<YouthLeagueFixturesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
