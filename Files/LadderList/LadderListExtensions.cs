using i28511.Hattrick.ApiTrick.Files.LadderList;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the ladderlist file.</summary>
public static class LadderListExtensions
{
    /// <summary>Adds the ladderlist provider (<see cref="ILadderListProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddLadderListFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILadderListProvider, LadderListProvider, LadderListData, i28511.Hattrick.ApiTrick.Files.LadderList.V1_0.LadderListParser>();
}
