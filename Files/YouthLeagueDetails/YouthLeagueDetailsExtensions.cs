using i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the youthleaguedetails file.</summary>
public static class YouthLeagueDetailsExtensions
{
    /// <summary>Adds the youthleaguedetails provider (<see cref="IYouthLeagueDetailsProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddYouthLeagueDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthLeagueDetailsProvider, YouthLeagueDetailsProvider, YouthLeagueDetailsData, i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails.V1_1.YouthLeagueDetailsParser>();
}
