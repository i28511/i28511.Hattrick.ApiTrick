using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Achievements.V1_4;

/// <summary>Parser for achievements 1.4.</summary>
public sealed class AchievementsParser : ChppParser<AchievementsData>
{
    /// <inheritdoc/>
    public override string FileName => "achievements";

    /// <inheritdoc/>
    public override string Version => "1.4";

    /// <inheritdoc/>
    protected override AchievementsData Map(XElement root) => new()
    {
        UserId = root.Elements("UserID").Skip(1).FirstOrDefault() is { } user && long.TryParse(user.Value, out var id)
            ? id
            : root.OptLong("UserID"),
        MaxPoints = root.OptInt("MaxPoints"),
        Achievements = root.List("AchievementList", "Achievement", MapAchievement)
    };

    private static Achievement MapAchievement(XElement a) => new()
    {
        AchievementTypeId = a.Int("AchievementTypeID"),
        Title = a.OptStr("AchievementTitle"),
        Text = a.OptStr("AchievementText"),
        Category = a.OptEnum<AchievementCategory>("CategoryID"),
        CategoryGroupId = a.OptInt("CategoryGroupID"),
        EventDate = a.OptDate("EventDate"),
        Points = a.OptInt("Points"),
        MultiLevel = a.OptBool("MultiLevel"),
        Rank = a.OptInt("Rank"),
        NumberOfEvents = a.OptInt("NumberOfEvents"),
        Completed = a.OptBool("Completed"),
        MaxPoints = a.OptInt("MaxPoints"),
        ProgressValue = a.OptLong("ProgressValue"),
        ProgressValueDate = a.OptDate("ProgressValueDate"),
        CurrentVariation = Variation(a.OptChild("CurrentVariation")),
        NextVariation = Variation(a.OptChild("NextVariation"))
    };

    private static AchievementVariation? Variation(XElement? v) =>
        v is null ? null : new AchievementVariation(v.OptInt("Rank"), v.OptLong("ValueToAchieve"), v.OptInt("Points"));
}
