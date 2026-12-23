namespace i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables;

/// <summary>Provider for the tournamentleaguetables file.</summary>
public interface ITournamentLeagueTablesProvider
{
    /// <summary>Gets the tournamentleaguetables data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tournamentleaguetables data.</returns>
    Task<TournamentLeagueTablesData> GetTournamentLeagueTablesAsync(GetTournamentLeagueTablesRequest request, CancellationToken cancellationToken = default);
}
