namespace i28511.Hattrick.ApiTrick.Files.LeagueLevels;

/// <summary>Registration of the leaguelevels file.</summary>
public static class LeagueLevelsExtensions
{
    /// <summary>Adds the leaguelevels provider (<see cref="ILeagueLevelsProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddLeagueLevelsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILeagueLevelsProvider, LeagueLevelsProvider, LeagueLevelsData, V1_0.LeagueLevelsParser>();
}
