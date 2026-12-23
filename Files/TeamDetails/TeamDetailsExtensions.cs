using i28511.Hattrick.ApiTrick.Files.TeamDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the teamdetails file.</summary>
public static class TeamDetailsExtensions
{
    /// <summary>Adds the teamdetails provider (<see cref="ITeamDetailsProvider"/>), version 4.0.</summary>
    public static IHattrickApiBuilder AddTeamDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITeamDetailsProvider, TeamDetailsProvider, TeamDetailsData, i28511.Hattrick.ApiTrick.Files.TeamDetails.V4_0.TeamDetailsParser>();
}
