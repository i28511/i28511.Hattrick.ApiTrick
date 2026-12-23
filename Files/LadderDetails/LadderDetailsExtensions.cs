namespace i28511.Hattrick.ApiTrick.Files.LadderDetails;

/// <summary>Registration of the ladderdetails file.</summary>
public static class LadderDetailsExtensions
{
    /// <summary>Adds the ladderdetails provider (<see cref="ILadderDetailsProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddLadderDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILadderDetailsProvider, LadderDetailsProvider, LadderDetailsData, V1_0.LadderDetailsParser>();
}
