namespace i28511.Hattrick.ApiTrick.Files.LeagueFixtures;

/// <summary>Registration of the leaguefixtures file.</summary>
public static class LeagueFixturesExtensions
{
    /// <summary>Adds the leaguefixtures provider (<see cref="ILeagueFixturesProvider"/>), version 1.3.</summary>
    public static IHattrickApiBuilder AddLeagueFixturesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILeagueFixturesProvider, LeagueFixturesProvider, LeagueFixturesData, V1_3.LeagueFixturesParser>();
}
