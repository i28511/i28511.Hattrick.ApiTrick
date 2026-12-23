using i28511.Hattrick.ApiTrick.Files.CurrentBids;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the currentbids file.</summary>
public static class CurrentBidsExtensions
{
    /// <summary>Adds the currentbids provider (<see cref="ICurrentBidsProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddCurrentBidsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ICurrentBidsProvider, CurrentBidsProvider, CurrentBidsData, i28511.Hattrick.ApiTrick.Files.CurrentBids.V1_0.CurrentBidsParser>();
}
