namespace i28511.Hattrick.ApiTrick.Files.YouthTeamDetails;

/// <summary>Registration of the youthteamdetails file.</summary>
public static class YouthTeamDetailsExtensions
{
    /// <summary>Adds the youthteamdetails provider (<see cref="IYouthTeamDetailsProvider"/>), version 1.5.</summary>
    public static IHattrickApiBuilder AddYouthTeamDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthTeamDetailsProvider, YouthTeamDetailsProvider, YouthTeamDetailsData, V1_5.YouthTeamDetailsParser>();
}
