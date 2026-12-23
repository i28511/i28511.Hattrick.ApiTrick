namespace i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables;

/// <summary>Registration of the tournamentleaguetables file.</summary>
public static class TournamentLeagueTablesExtensions
{
    /// <summary>Adds the tournamentleaguetables provider (<see cref="ITournamentLeagueTablesProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddTournamentLeagueTablesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITournamentLeagueTablesProvider, TournamentLeagueTablesProvider, TournamentLeagueTablesData, V1_1.TournamentLeagueTablesParser>();
}
