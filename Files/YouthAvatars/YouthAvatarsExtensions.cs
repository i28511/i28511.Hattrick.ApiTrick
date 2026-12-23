namespace i28511.Hattrick.ApiTrick.Files.YouthAvatars;

/// <summary>Registration of the youthavatars file.</summary>
public static class YouthAvatarsExtensions
{
    /// <summary>Adds the youthavatars provider (<see cref="IYouthAvatarsProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddYouthAvatarsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthAvatarsProvider, YouthAvatarsProvider, YouthAvatarsData, V1_2.YouthAvatarsParser>();
}
