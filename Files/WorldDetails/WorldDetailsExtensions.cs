using i28511.Hattrick.ApiTrick.Files.WorldDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the worlddetails file.</summary>
public static class WorldDetailsExtensions
{
    /// <summary>Adds the worlddetails provider (<see cref="IWorldDetailsProvider"/>), version 2.1.</summary>
    public static IHattrickApiBuilder AddWorldDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IWorldDetailsProvider, WorldDetailsProvider, WorldDetailsData, i28511.Hattrick.ApiTrick.Files.WorldDetails.V2_1.WorldDetailsParser>();
}
