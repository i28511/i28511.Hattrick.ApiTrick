using i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the youthleaguefixtures file.</summary>
public static class YouthLeagueFixturesExtensions
{
    /// <summary>Adds the youthleaguefixtures provider (<see cref="IYouthLeagueFixturesProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddYouthLeagueFixturesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthLeagueFixturesProvider, YouthLeagueFixturesProvider, YouthLeagueFixturesData, i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures.V1_0.YouthLeagueFixturesParser>();
}
