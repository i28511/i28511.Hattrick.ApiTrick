namespace i28511.Hattrick.ApiTrick.Files.Avatars;

/// <summary>Registration of the avatars file.</summary>
public static class AvatarsExtensions
{
    /// <summary>Adds the avatars provider (<see cref="IAvatarsProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddAvatarsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IAvatarsProvider, AvatarsProvider, AvatarsData, V1_2.AvatarsParser>();
}
