namespace i28511.Hattrick.ApiTrick.Files.Translations;

/// <summary>Registration of the translations file.</summary>
public static class TranslationsExtensions
{
    /// <summary>Adds the translations provider (<see cref="ITranslationsProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddTranslationsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITranslationsProvider, TranslationsProvider, TranslationsData, V1_2.TranslationsParser>();
}
