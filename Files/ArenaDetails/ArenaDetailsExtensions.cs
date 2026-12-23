using i28511.Hattrick.ApiTrick.Files.ArenaDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the arenadetails file.</summary>
public static class ArenaDetailsExtensions
{
    /// <summary>Adds the arenadetails provider (<see cref="IArenaDetailsProvider"/>), version 1.7.</summary>
    public static IHattrickApiBuilder AddArenaDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IArenaDetailsProvider, ArenaDetailsProvider, ArenaDetailsData, i28511.Hattrick.ApiTrick.Files.ArenaDetails.V1_7.ArenaDetailsParser>();
}
