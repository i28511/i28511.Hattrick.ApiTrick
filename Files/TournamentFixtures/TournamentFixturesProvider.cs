namespace i28511.Hattrick.ApiTrick.Files.TournamentFixtures;

/// <summary>Default implementation of <see cref="ITournamentFixturesProvider"/>.</summary>
public sealed class TournamentFixturesProvider : ITournamentFixturesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TournamentFixturesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TournamentFixturesData> GetTournamentFixturesAsync(
        GetTournamentFixturesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TournamentFixturesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
