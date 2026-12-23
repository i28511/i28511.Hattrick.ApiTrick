using i28511.Hattrick.ApiTrick.Files.NationalTeamDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the nationalteamdetails file.</summary>
public static class NationalTeamDetailsExtensions
{
    /// <summary>Adds the nationalteamdetails provider (<see cref="INationalTeamDetailsProvider"/>), version 2.0.</summary>
    public static IHattrickApiBuilder AddNationalTeamDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<INationalTeamDetailsProvider, NationalTeamDetailsProvider, NationalTeamDetailsData, i28511.Hattrick.ApiTrick.Files.NationalTeamDetails.V2_0.NationalTeamDetailsParser>();
}
