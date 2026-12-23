using i28511.Hattrick.ApiTrick.Files.WorldLanguages;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the worldlanguages file.</summary>
public static class WorldLanguagesExtensions
{
    /// <summary>Adds the worldlanguages provider (<see cref="IWorldLanguagesProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddWorldLanguagesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IWorldLanguagesProvider, WorldLanguagesProvider, WorldLanguagesData, i28511.Hattrick.ApiTrick.Files.WorldLanguages.V1_2.WorldLanguagesParser>();
}
