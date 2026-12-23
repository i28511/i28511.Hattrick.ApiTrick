using i28511.Hattrick.ApiTrick.Files.YouthTeamDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the youthteamdetails file.</summary>
public static class YouthTeamDetailsExtensions
{
    /// <summary>Adds the youthteamdetails provider (<see cref="IYouthTeamDetailsProvider"/>), version 1.5.</summary>
    public static IHattrickApiBuilder AddYouthTeamDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthTeamDetailsProvider, YouthTeamDetailsProvider, YouthTeamDetailsData, i28511.Hattrick.ApiTrick.Files.YouthTeamDetails.V1_5.YouthTeamDetailsParser>();
}
