namespace i28511.Hattrick.ApiTrick.Files.WorldLanguages;

/// <summary>Registration of the worldlanguages file.</summary>
public static class WorldLanguagesExtensions
{
    /// <summary>Adds the worldlanguages provider (<see cref="IWorldLanguagesProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddWorldLanguagesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IWorldLanguagesProvider, WorldLanguagesProvider, WorldLanguagesData, V1_2.WorldLanguagesParser>();
}
