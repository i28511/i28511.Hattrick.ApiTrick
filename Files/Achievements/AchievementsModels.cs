using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>
/// Represents a Hattrick achievement.
/// </summary>
public sealed record Achievement
{
    /// <summary>
    /// The unique achievement type identifier.
    /// </summary>
    public required int AchievementTypeId { get; init; }

    /// <summary>
    /// The title of the achievement.
    /// </summary>
    public required string AchievementTitle { get; init; }

    /// <summary>
    /// The description of the achievement.
    /// </summary>
    public required string AchievementText { get; init; }

    /// <summary>
    /// The category this achievement belongs to.
    /// </summary>
    public required AchievementCategoryType CategoryId { get; init; }

    /// <summary>
    /// The date when the achievement was awarded.
    /// </summary>
    public required DateTime EventDate { get; init; }

    /// <summary>
    /// Points awarded for this achievement.
    /// </summary>
    public required int Points { get; init; }

    /// <summary>
    /// Whether this achievement has multiple levels.
    /// </summary>
    public required bool MultiLevel { get; init; }

    /// <summary>
    /// The user's current rank in this achievement (1 = best possible).
    /// </summary>
    public required int Rank { get; init; }

    /// <summary>
    /// Global number of users who have been awarded this achievement.
    /// </summary>
    public required int NumberOfEvents { get; init; }
}

/// <summary>
/// Container for user achievements data.
/// </summary>
public sealed record AchievementsData
{
    /// <summary>
    /// The maximum number of points a user can currently achieve.
    /// </summary>
    public required int MaxPoints { get; init; }

    /// <summary>
    /// The list of achievements.
    /// </summary>
    public required IReadOnlyList<Achievement> Achievements { get; init; }
}

/// <summary>
/// Achievement category types.
/// </summary>
public enum AchievementCategoryType
{
    /// <summary>
    /// Hidden or special category
    /// </summary>
    Hidden = 0,

    /// <summary>
    /// Ranking achievements
    /// </summary>
    Ranking = 1,

    /// <summary>
    /// Team achievements
    /// </summary>
    Team = 2,

    /// <summary>
    /// Match achievements
    /// </summary>
    Matches = 3,

    /// <summary>
    /// Manager achievements
    /// </summary>
    Manager = 4,

    /// <summary>
    /// Special awards
    /// </summary>
    SpecialAwards = 5,

    /// <summary>
    /// Continental achievements
    /// </summary>
    Continental = 6,

    /// <summary>
    /// Arena/Tournament achievements
    /// </summary>
    Arena = 7
}
