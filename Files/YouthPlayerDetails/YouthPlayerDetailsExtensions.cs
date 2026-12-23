using i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the youthplayerdetails file.</summary>
public static class YouthPlayerDetailsExtensions
{
    /// <summary>Adds the youthplayerdetails provider (<see cref="IYouthPlayerDetailsProvider"/>), version 1.4.</summary>
    public static IHattrickApiBuilder AddYouthPlayerDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthPlayerDetailsProvider, YouthPlayerDetailsProvider, YouthPlayerDetailsData, i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails.V1_4.YouthPlayerDetailsParser>();
}
