namespace i28511.Hattrick.ApiTrick.Files.NationalTeamDetails;

/// <summary>Registration of the nationalteamdetails file.</summary>
public static class NationalTeamDetailsExtensions
{
    /// <summary>Adds the nationalteamdetails provider (<see cref="INationalTeamDetailsProvider"/>), version 2.0.</summary>
    public static IHattrickApiBuilder AddNationalTeamDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<INationalTeamDetailsProvider, NationalTeamDetailsProvider, NationalTeamDetailsData, V2_0.NationalTeamDetailsParser>();
}
