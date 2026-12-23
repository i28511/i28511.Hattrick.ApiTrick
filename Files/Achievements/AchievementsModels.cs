namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>achievements: a user's achievements.</summary>
public sealed record AchievementsData
{
    /// <summary>The user the achievements belong to.</summary>
    public long? UserId { get; init; }

    /// <summary>Maximum points the user can reach with all achievements.</summary>
    public int? MaxPoints { get; init; }

    /// <summary>The achievements.</summary>
    public required IReadOnlyList<Achievement> Achievements { get; init; }
}

/// <summary>One achievement.</summary>
public sealed record Achievement
{
    /// <summary>Achievement type.</summary>
    public required int AchievementTypeId { get; init; }

    /// <summary>Title, in the user's language.</summary>
    public string? Title { get; init; }

    /// <summary>Description, in the user's language (may contain HTML).</summary>
    public string? Text { get; init; }

    /// <summary>Category.</summary>
    public AchievementCategory? Category { get; init; }

    /// <summary>Category group.</summary>
    public int? CategoryGroupId { get; init; }

    /// <summary>When it was achieved.</summary>
    public DateTime? EventDate { get; init; }

    /// <summary>Points earned.</summary>
    public int? Points { get; init; }

    /// <summary>Whether the achievement has several levels.</summary>
    public bool? MultiLevel { get; init; }

    /// <summary>Level reached.</summary>
    public int? Rank { get; init; }

    /// <summary>How many users have it.</summary>
    public int? NumberOfEvents { get; init; }

    /// <summary>Whether every level is completed.</summary>
    public bool? Completed { get; init; }

    /// <summary>Maximum points of this achievement.</summary>
    public int? MaxPoints { get; init; }

    /// <summary>Current progress value, for progressive achievements.</summary>
    public long? ProgressValue { get; init; }

    /// <summary>When the progress value was measured.</summary>
    public DateTime? ProgressValueDate { get; init; }

    /// <summary>The level reached.</summary>
    public AchievementVariation? CurrentVariation { get; init; }

    /// <summary>The next level.</summary>
    public AchievementVariation? NextVariation { get; init; }
}

/// <summary>A level of a multi-level achievement.</summary>
public sealed record AchievementVariation(int? Rank, long? ValueToAchieve, int? Points);

/// <summary>Achievement categories. Codes not listed are kept as numbers.</summary>
public enum AchievementCategory
{
    /// <summary>Hidden or special.</summary>
    Hidden = 0,

    /// <summary>Ranking.</summary>
    Ranking = 1,

    /// <summary>Team.</summary>
    Team = 2,

    /// <summary>Matches.</summary>
    Matches = 3,

    /// <summary>Community.</summary>
    Community = 4,

    /// <summary>Supporters.</summary>
    Supporters = 5,

    /// <summary>Other.</summary>
    Other = 6
}
