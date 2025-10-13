using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Achievements.V1_2;

/// <summary>
/// Parser for achievements XML version 1.2.
/// </summary>
public sealed class AchievementsParser : BaseXmlParser<AchievementsXml, AchievementsData>
{    /// <inheritdoc/>
    public override string Version => "1.2";    /// <inheritdoc/>

    protected override AchievementsData MapToDomain(AchievementsXml xmlModel)
    {
        var achievements = xmlModel.AchievementList?.Achievements
            .Select(MapAchievement)
            .ToList() ?? new List<Achievement>();

        return new AchievementsData
        {
            MaxPoints = xmlModel.MaxPoints,
            Achievements = achievements
        };
    }

    private static Achievement MapAchievement(AchievementXml xml)
    {
        return new Achievement
        {
            AchievementTypeId = xml.AchievementTypeId,
            AchievementTitle = xml.AchievementTitle,
            AchievementText = xml.AchievementText,
            CategoryId = xml.CategoryId.ToEnum<AchievementCategoryType>(),
            EventDate = xml.EventDate.ToDateTime(),
            Points = xml.Points,
            MultiLevel = xml.MultiLevel.ToBoolean(),
            Rank = xml.Rank,
            NumberOfEvents = xml.NumberOfEvents
        };
    }
}
