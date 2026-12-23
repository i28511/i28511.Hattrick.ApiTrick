using i28511.Hattrick.ApiTrick.Files.LeagueDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the leaguedetails file.</summary>
public static class LeagueDetailsExtensions
{
    /// <summary>Adds the leaguedetails provider (<see cref="ILeagueDetailsProvider"/>), version 1.6.</summary>
    public static IHattrickApiBuilder AddLeagueDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILeagueDetailsProvider, LeagueDetailsProvider, LeagueDetailsData, i28511.Hattrick.ApiTrick.Files.LeagueDetails.V1_6.LeagueDetailsParser>();
}
