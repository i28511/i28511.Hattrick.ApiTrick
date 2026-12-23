using i28511.Hattrick.ApiTrick.Files.LadderDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the ladderdetails file.</summary>
public static class LadderDetailsExtensions
{
    /// <summary>Adds the ladderdetails provider (<see cref="ILadderDetailsProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddLadderDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILadderDetailsProvider, LadderDetailsProvider, LadderDetailsData, i28511.Hattrick.ApiTrick.Files.LadderDetails.V1_0.LadderDetailsParser>();
}
