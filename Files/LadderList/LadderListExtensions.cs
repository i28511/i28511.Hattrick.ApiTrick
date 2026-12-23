namespace i28511.Hattrick.ApiTrick.Files.LadderList;

/// <summary>Registration of the ladderlist file.</summary>
public static class LadderListExtensions
{
    /// <summary>Adds the ladderlist provider (<see cref="ILadderListProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddLadderListFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILadderListProvider, LadderListProvider, LadderListData, V1_0.LadderListParser>();
}
