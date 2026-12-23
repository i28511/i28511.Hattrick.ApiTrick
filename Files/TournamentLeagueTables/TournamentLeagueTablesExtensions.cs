using i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the tournamentleaguetables file.</summary>
public static class TournamentLeagueTablesExtensions
{
    /// <summary>Adds the tournamentleaguetables provider (<see cref="ITournamentLeagueTablesProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddTournamentLeagueTablesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITournamentLeagueTablesProvider, TournamentLeagueTablesProvider, TournamentLeagueTablesData, i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables.V1_1.TournamentLeagueTablesParser>();
}
