namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>Registration of the teamdetails file.</summary>
public static class TeamDetailsExtensions
{
    /// <summary>Adds the teamdetails provider (<see cref="ITeamDetailsProvider"/>), version 4.0.</summary>
    public static IHattrickApiBuilder AddTeamDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITeamDetailsProvider, TeamDetailsProvider, TeamDetailsData, V4_0.TeamDetailsParser>();
}
