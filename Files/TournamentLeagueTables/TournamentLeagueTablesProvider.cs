namespace i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables;

/// <summary>Default implementation of <see cref="ITournamentLeagueTablesProvider"/>.</summary>
public sealed class TournamentLeagueTablesProvider : ITournamentLeagueTablesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TournamentLeagueTablesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TournamentLeagueTablesData> GetTournamentLeagueTablesAsync(
        GetTournamentLeagueTablesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TournamentLeagueTablesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
