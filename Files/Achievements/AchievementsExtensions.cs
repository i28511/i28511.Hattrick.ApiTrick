namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>Registration of the achievements file.</summary>
public static class AchievementsExtensions
{
    /// <summary>Adds the achievements provider (<see cref="IAchievementsProvider"/>), version 1.4.</summary>
    public static IHattrickApiBuilder AddAchievementsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IAchievementsProvider, AchievementsProvider, AchievementsData, V1_4.AchievementsParser>();
}
