using System.Xml.Serialization;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace i28511.Hattrick.ApiTrick.Files.Achievements.V1_2;

/// <summary>
/// XML root for achievements data (version 1.2).
/// </summary>
[XmlRoot("HattrickData")]
public sealed class AchievementsXml
{
    [XmlElement("MaxPoints")]
    public int MaxPoints { get; set; }

    [XmlElement("AchievementList")]
    public AchievementListXml? AchievementList { get; set; }
}

/// <summary>
/// Container for achievement list.
/// </summary>
public sealed class AchievementListXml
{
    [XmlElement("Achievement")]
    public AchievementXml[] Achievements { get; set; } = Array.Empty<AchievementXml>();
}

/// <summary>
/// XML model for a single achievement.
/// </summary>
public sealed class AchievementXml
{
    [XmlElement("AchievementTypeID")]
    public int AchievementTypeId { get; set; }

    [XmlElement("AchievementTitle")]
    public string AchievementTitle { get; set; } = string.Empty;

    [XmlElement("AchievementText")]
    public string AchievementText { get; set; } = string.Empty;

    [XmlElement("CategoryID")]
    public int CategoryId { get; set; }

    [XmlElement("EventDate")]
    public string EventDate { get; set; } = string.Empty;

    [XmlElement("Points")]
    public int Points { get; set; }

    [XmlElement("MultiLevel")]
    public string MultiLevel { get; set; } = string.Empty;

    [XmlElement("Rank")]
    public int Rank { get; set; }

    [XmlElement("NumberOfEvents")]
    public int NumberOfEvents { get; set; }
}
