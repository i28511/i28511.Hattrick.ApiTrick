using i28511.Hattrick.ApiTrick.Files.RegionDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the regiondetails file.</summary>
public static class RegionDetailsExtensions
{
    /// <summary>Adds the regiondetails provider (<see cref="IRegionDetailsProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddRegionDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IRegionDetailsProvider, RegionDetailsProvider, RegionDetailsData, i28511.Hattrick.ApiTrick.Files.RegionDetails.V1_2.RegionDetailsParser>();
}
