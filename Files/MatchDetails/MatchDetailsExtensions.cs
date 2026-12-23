using i28511.Hattrick.ApiTrick.Files.MatchDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the matchdetails file.</summary>
public static class MatchDetailsExtensions
{
    /// <summary>Adds the matchdetails provider (<see cref="IMatchDetailsProvider"/>), version 3.2.</summary>
    public static IHattrickApiBuilder AddMatchDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchDetailsProvider, MatchDetailsProvider, MatchDetailsData, i28511.Hattrick.ApiTrick.Files.MatchDetails.V3_2.MatchDetailsParser>();
}
