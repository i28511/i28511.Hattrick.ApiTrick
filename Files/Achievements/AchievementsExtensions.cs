namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>
/// Extension methods for registering Achievements file support.
/// </summary>
public static class AchievementsExtensions
{
    /// <summary>
    /// Adds Achievements file support to the Hattrick API builder.
    /// </summary>
    public static IHattrickApiBuilder AddAchievementsFile(this IHattrickApiBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Register file versions (newest first)
        builder.RegisterFileVersion("achievements", "1.2");

        // Register parsers for each version
        builder.AddParser<AchievementsData, V1_2.AchievementsParser>();

        // Register the provider
        builder.AddFileProvider<IAchievementsProvider, AchievementsProvider>();

        return builder;
    }
}
