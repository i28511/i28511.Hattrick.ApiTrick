using i28511.Hattrick.ApiTrick.Files.Fans;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the fans file.</summary>
public static class FansExtensions
{
    /// <summary>Adds the fans provider (<see cref="IFansProvider"/>), version 1.3.</summary>
    public static IHattrickApiBuilder AddFansFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IFansProvider, FansProvider, FansData, i28511.Hattrick.ApiTrick.Files.Fans.V1_3.FansParser>();
}
