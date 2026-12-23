using i28511.Hattrick.ApiTrick.Files.WorldCup;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the worldcup file.</summary>
public static class WorldCupExtensions
{
    /// <summary>Adds the worldcup provider (<see cref="IWorldCupProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddWorldCupFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IWorldCupProvider, WorldCupProvider, WorldCupData, i28511.Hattrick.ApiTrick.Files.WorldCup.V1_1.WorldCupParser>();
}
