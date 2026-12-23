using i28511.Hattrick.ApiTrick.Files.YouthAvatars;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the youthavatars file.</summary>
public static class YouthAvatarsExtensions
{
    /// <summary>Adds the youthavatars provider (<see cref="IYouthAvatarsProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddYouthAvatarsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthAvatarsProvider, YouthAvatarsProvider, YouthAvatarsData, i28511.Hattrick.ApiTrick.Files.YouthAvatars.V1_2.YouthAvatarsParser>();
}
