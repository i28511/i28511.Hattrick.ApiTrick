namespace i28511.Hattrick.ApiTrick.Files.TournamentFixtures;

/// <summary>Registration of the tournamentfixtures file.</summary>
public static class TournamentFixturesExtensions
{
    /// <summary>Adds the tournamentfixtures provider (<see cref="ITournamentFixturesProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddTournamentFixturesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITournamentFixturesProvider, TournamentFixturesProvider, TournamentFixturesData, V1_1.TournamentFixturesParser>();
}
