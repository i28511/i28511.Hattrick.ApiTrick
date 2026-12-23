using i28511.Hattrick.ApiTrick.Files.Live;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the live file.</summary>
public static class LiveExtensions
{
    /// <summary>Adds the live provider (<see cref="ILiveProvider"/>), version 2.4.</summary>
    public static IHattrickApiBuilder AddLiveFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ILiveProvider, LiveProvider, LiveData, i28511.Hattrick.ApiTrick.Files.Live.V2_4.LiveParser>();
}
