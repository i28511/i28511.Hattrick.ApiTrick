using i28511.Hattrick.ApiTrick.Files.TournamentFixtures;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the tournamentfixtures file.</summary>
public static class TournamentFixturesExtensions
{
    /// <summary>Adds the tournamentfixtures provider (<see cref="ITournamentFixturesProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddTournamentFixturesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITournamentFixturesProvider, TournamentFixturesProvider, TournamentFixturesData, i28511.Hattrick.ApiTrick.Files.TournamentFixtures.V1_1.TournamentFixturesParser>();
}
