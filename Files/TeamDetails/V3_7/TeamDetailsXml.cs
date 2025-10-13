using System.Xml.Serialization;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace i28511.Hattrick.ApiTrick.Files.TeamDetails.V3_7;

[XmlRoot("HattrickData")]
public sealed class TeamDetailsXml
{
    [XmlElement("User")]
    public UserXml? User { get; set; }

    [XmlArray("Teams")]
    [XmlArrayItem("Team")]
    public TeamXml[] Teams { get; set; } = Array.Empty<TeamXml>();
}

public sealed class UserXml
{
    [XmlElement("UserID")]
    public int UserId { get; set; }

    [XmlElement("Language")]
    public LanguageXml? Language { get; set; }

    [XmlElement("SupporterTier")]
    public string SupporterTier { get; set; } = string.Empty;

    [XmlElement("Loginname")]
    public string? Loginname { get; set; }

    [XmlElement("Name")]
    public string? Name { get; set; }

    [XmlElement("ICQ")]
    public string? ICQ { get; set; }

    [XmlElement("SignupDate")]
    public string? SignupDate { get; set; }

    [XmlElement("ActivationDate")]
    public string? ActivationDate { get; set; }

    [XmlElement("LastLoginDate")]
    public string? LastLoginDate { get; set; }

    [XmlElement("HasManagerLicense")]
    public string HasManagerLicense { get; set; } = string.Empty;

    [XmlArray("NationalTeams")]
    [XmlArrayItem("NationalTeam")]
    public NationalTeamXml[]? NationalTeams { get; set; }
}

public sealed class LanguageXml
{
    [XmlElement("LanguageID")]
    public int LanguageId { get; set; }

    [XmlElement("LanguageName")]
    public string LanguageName { get; set; } = string.Empty;
}

public sealed class NationalTeamXml
{
    [XmlElement("NationalTeamStaffType")]
    public int NationalTeamStaffType { get; set; }

    [XmlElement("NationalTeamID")]
    public int NationalTeamId { get; set; }

    [XmlElement("NationalTeamName")]
    public string NationalTeamName { get; set; } = string.Empty;
}

public sealed class TeamXml
{
    [XmlElement("TeamID")]
    public int TeamId { get; set; }

    [XmlElement("TeamName")]
    public string TeamName { get; set; } = string.Empty;

    [XmlElement("ShortTeamName")]
    public string ShortTeamName { get; set; } = string.Empty;

    [XmlElement("IsPrimaryClub")]
    public string IsPrimaryClub { get; set; } = string.Empty;

    [XmlElement("FoundedDate")]
    public string FoundedDate { get; set; } = string.Empty;

    [XmlElement("IsDeactivated")]
    public string IsDeactivated { get; set; } = string.Empty;

    [XmlElement("Arena")]
    public ArenaXml? Arena { get; set; }

    [XmlElement("League")]
    public LeagueXml? League { get; set; }

    [XmlElement("Country")]
    public CountryXml? Country { get; set; }

    [XmlElement("Region")]
    public RegionXml? Region { get; set; }

    [XmlElement("Trainer")]
    public TrainerXml? Trainer { get; set; }

    [XmlElement("HomePage")]
    public string? HomePage { get; set; }

    [XmlElement("DressURI")]
    public string? DressUri { get; set; }

    [XmlElement("DressAlternateURI")]
    public string? DressAlternateUri { get; set; }

    [XmlElement("LeagueLevelUnit")]
    public LeagueLevelUnitXml? LeagueLevelUnit { get; set; }

    [XmlElement("BotStatus")]
    public BotStatusXml? BotStatus { get; set; }

    [XmlElement("Cup")]
    public CupXml? Cup { get; set; }

    [XmlElement("PowerRating")]
    public PowerRatingXml? PowerRating { get; set; }

    [XmlElement("FriendlyTeamID")]
    public string? FriendlyTeamId { get; set; }

    [XmlElement("NumberOfVictories")]
    public string? NumberOfVictories { get; set; }

    [XmlElement("NumberOfUndefeated")]
    public string? NumberOfUndefeated { get; set; }

    [XmlElement("TeamRank")]
    public string? TeamRank { get; set; }

    [XmlElement("Fanclub")]
    public FanclubXml? Fanclub { get; set; }

    [XmlElement("LogoURL")]
    public string? LogoUrl { get; set; }

    [XmlElement("YouthTeamID")]
    public int YouthTeamId { get; set; }

    [XmlElement("YouthTeamName")]
    public string? YouthTeamName { get; set; }

    [XmlElement("NumberOfVisits")]
    public int NumberOfVisits { get; set; }

    [XmlElement("Guestbook")]
    public GuestbookXml? Guestbook { get; set; }

    [XmlElement("PressAnnouncement")]
    public PressAnnouncementXml? PressAnnouncement { get; set; }

    [XmlElement("TeamColors")]
    public TeamColorsXml? TeamColors { get; set; }

    [XmlElement("Flags")]
    public FlagsXml? Flags { get; set; }

    [XmlElement("TrophyList")]
    public TrophyListXml? TrophyList { get; set; }

    [XmlElement("SupportedTeams")]
    public SupportedTeamsXml? SupportedTeams { get; set; }

    [XmlElement("MySupporters")]
    public MySupportersXml? MySupporters { get; set; }

    [XmlElement("PossibleToChallengeMidweek")]
    public string PossibleToChallengeMidweek { get; set; } = string.Empty;

    [XmlElement("PossibleToChallengeWeekend")]
    public string PossibleToChallengeWeekend { get; set; } = string.Empty;
}

public sealed class ArenaXml
{
    [XmlElement("ArenaID")]
    public int ArenaId { get; set; }

    [XmlElement("ArenaName")]
    public string ArenaName { get; set; } = string.Empty;
}

public sealed class LeagueXml
{
    [XmlElement("LeagueID")]
    public int LeagueId { get; set; }

    [XmlElement("LeagueName")]
    public string LeagueName { get; set; } = string.Empty;
}

public sealed class CountryXml
{
    [XmlElement("CountryID")]
    public int CountryId { get; set; }

    [XmlElement("CountryName")]
    public string CountryName { get; set; } = string.Empty;
}

public sealed class RegionXml
{
    [XmlElement("RegionID")]
    public int RegionId { get; set; }

    [XmlElement("RegionName")]
    public string RegionName { get; set; } = string.Empty;
}

public sealed class TrainerXml
{
    [XmlElement("PlayerID")]
    public int PlayerId { get; set; }
}

public sealed class LeagueLevelUnitXml
{
    [XmlElement("LeagueLevelUnitID")]
    public int LeagueLevelUnitId { get; set; }

    [XmlElement("LeagueLevelUnitName")]
    public string LeagueLevelUnitName { get; set; } = string.Empty;

    [XmlElement("LeagueLevel")]
    public int LeagueLevel { get; set; }
}

public sealed class BotStatusXml
{
    [XmlElement("IsBot")]
    public string IsBot { get; set; } = string.Empty;

    [XmlElement("BotSince")]
    public string? BotSince { get; set; }
}

public sealed class CupXml
{
    [XmlElement("StillInCup")]
    public string StillInCup { get; set; } = string.Empty;

    [XmlElement("CupID")]
    public string? CupId { get; set; }

    [XmlElement("CupName")]
    public string? CupName { get; set; }

    [XmlElement("CupLeagueLevel")]
    public string? CupLeagueLevel { get; set; }

    [XmlElement("CupLevel")]
    public string? CupLevel { get; set; }

    [XmlElement("CupLevelIndex")]
    public string? CupLevelIndex { get; set; }

    [XmlElement("MatchRound")]
    public string? MatchRound { get; set; }

    [XmlElement("MatchRoundsLeft")]
    public string? MatchRoundsLeft { get; set; }
}

public sealed class PowerRatingXml
{
    [XmlElement("GlobalRanking")]
    public int GlobalRanking { get; set; }

    [XmlElement("LeagueRanking")]
    public int LeagueRanking { get; set; }

    [XmlElement("RegionRanking")]
    public int RegionRanking { get; set; }

    [XmlElement("PowerRating")]
    public int PowerRating { get; set; }
}

public sealed class FanclubXml
{
    [XmlElement("FanclubID")]
    public int FanclubId { get; set; }

    [XmlElement("FanclubName")]
    public string? FanclubName { get; set; }

    [XmlElement("FanclubSize")]
    public int FanclubSize { get; set; }
}

public sealed class GuestbookXml
{
    [XmlElement("NumberOfGuestbookItems")]
    public int NumberOfGuestbookItems { get; set; }
}

public sealed class PressAnnouncementXml
{
    [XmlElement("Subject")]
    public string Subject { get; set; } = string.Empty;

    [XmlElement("Body")]
    public string Body { get; set; } = string.Empty;

    [XmlElement("SendDate")]
    public string SendDate { get; set; } = string.Empty;
}

public sealed class TeamColorsXml
{
    [XmlElement("BackgroundColor")]
    public string BackgroundColor { get; set; } = string.Empty;

    [XmlElement("Color")]
    public string Color { get; set; } = string.Empty;
}

public sealed class FlagsXml
{
    [XmlArray("HomeFlags")]
    [XmlArrayItem("Flag")]
    public FlagXml[]? HomeFlags { get; set; }

    [XmlArray("AwayFlags")]
    [XmlArrayItem("Flag")]
    public FlagXml[]? AwayFlags { get; set; }
}

public sealed class FlagXml
{
    [XmlElement("LeagueID")]
    public int LeagueId { get; set; }

    [XmlElement("LeagueName")]
    public string LeagueName { get; set; } = string.Empty;

    [XmlElement("CountryCode")]
    public string CountryCode { get; set; } = string.Empty;
}

public sealed class TrophyListXml
{
    [XmlElement("Trophy")]
    public TrophyXml[] Trophies { get; set; } = Array.Empty<TrophyXml>();
}

public sealed class TrophyXml
{
    [XmlElement("TrophyTypeId")]
    public int TrophyTypeId { get; set; }

    [XmlElement("TrophySeason")]
    public int TrophySeason { get; set; }

    [XmlElement("LeagueLevel")]
    public int LeagueLevel { get; set; }

    [XmlElement("LeagueLevelUnitId")]
    public string LeagueLevelUnitId { get; set; } = string.Empty;

    [XmlElement("LeagueLevelUnitName")]
    public string LeagueLevelUnitName { get; set; } = string.Empty;

    [XmlElement("GainedDate")]
    public string GainedDate { get; set; } = string.Empty;

    [XmlElement("ImageUrl")]
    public string ImageUrl { get; set; } = string.Empty;

    [XmlElement("CupLeagueLevel")]
    public string? CupLeagueLevel { get; set; }

    [XmlElement("CupLevel")]
    public string? CupLevel { get; set; }

    [XmlElement("CupLevelIndex")]
    public string? CupLevelIndex { get; set; }
}

public sealed class SupportedTeamsXml
{
    [XmlAttribute("TotalItems")]
    public int TotalItems { get; set; }

    [XmlAttribute("MaxItems")]
    public int MaxItems { get; set; }

    [XmlElement("SupportedTeam")]
    public SupportedTeamXml[] Teams { get; set; } = Array.Empty<SupportedTeamXml>();
}

public sealed class SupportedTeamXml
{
    [XmlElement("UserId")]
    public int UserId { get; set; }

    [XmlElement("LoginName")]
    public string LoginName { get; set; } = string.Empty;

    [XmlElement("TeamId")]
    public int TeamId { get; set; }

    [XmlElement("TeamName")]
    public string TeamName { get; set; } = string.Empty;

    [XmlElement("LeagueID")]
    public int LeagueId { get; set; }

    [XmlElement("LeagueName")]
    public string LeagueName { get; set; } = string.Empty;

    [XmlElement("LeagueLevelUnitID")]
    public int LeagueLevelUnitId { get; set; }

    [XmlElement("LeagueLevelUnitName")]
    public string LeagueLevelUnitName { get; set; } = string.Empty;

    [XmlElement("LastMatch")]
    public LastMatchXml? LastMatch { get; set; }

    [XmlElement("NextMatch")]
    public NextMatchXml? NextMatch { get; set; }

    [XmlElement("PressAnnouncement")]
    public PressAnnouncementSummaryXml? PressAnnouncement { get; set; }
}

public sealed class LastMatchXml
{
    [XmlElement("LastMatchId")]
    public int MatchId { get; set; }

    [XmlElement("LastMatchDate")]
    public string MatchDate { get; set; } = string.Empty;

    [XmlElement("LastMatchHomeTeamId")]
    public int HomeTeamId { get; set; }

    [XmlElement("LastMatchHomeTeamName")]
    public string HomeTeamName { get; set; } = string.Empty;

    [XmlElement("LastMatchHomeGoals")]
    public string? HomeGoals { get; set; }

    [XmlElement("LastMatchAwayTeamId")]
    public int AwayTeamId { get; set; }

    [XmlElement("LastMatchAwayTeamName")]
    public string AwayTeamName { get; set; } = string.Empty;

    [XmlElement("LastMatchAwayGoals")]
    public string? AwayGoals { get; set; }
}

public sealed class NextMatchXml
{
    [XmlElement("NextMatchId")]
    public int MatchId { get; set; }

    [XmlElement("NextMatchDate")]
    public string MatchDate { get; set; } = string.Empty;

    [XmlElement("NextMatchHomeTeamId")]
    public int HomeTeamId { get; set; }

    [XmlElement("NextMatchHomeTeamName")]
    public string HomeTeamName { get; set; } = string.Empty;

    [XmlElement("NextMatchAwayTeamId")]
    public int AwayTeamId { get; set; }

    [XmlElement("NextMatchAwayTeamName")]
    public string AwayTeamName { get; set; } = string.Empty;
}

public sealed class PressAnnouncementSummaryXml
{
    [XmlElement("PressAnnouncementSendDate")]
    public string SendDate { get; set; } = string.Empty;

    [XmlElement("PressAnnouncementSubject")]
    public string Subject { get; set; } = string.Empty;

    [XmlElement("PressAnnouncementBody")]
    public string Body { get; set; } = string.Empty;
}

public sealed class MySupportersXml
{
    [XmlAttribute("TotalItems")]
    public int TotalItems { get; set; }

    [XmlAttribute("MaxItems")]
    public int MaxItems { get; set; }

    [XmlElement("SupporterTeam")]
    public SupporterTeamXml[] Teams { get; set; } = Array.Empty<SupporterTeamXml>();
}

public sealed class SupporterTeamXml
{
    [XmlElement("UserId")]
    public int UserId { get; set; }

    [XmlElement("LoginName")]
    public string LoginName { get; set; } = string.Empty;

    [XmlElement("TeamId")]
    public int TeamId { get; set; }

    [XmlElement("TeamName")]
    public string TeamName { get; set; } = string.Empty;

    [XmlElement("LeagueID")]
    public int LeagueId { get; set; }

    [XmlElement("LeagueName")]
    public string LeagueName { get; set; } = string.Empty;

    [XmlElement("LeagueLevelUnitID")]
    public int LeagueLevelUnitId { get; set; }

    [XmlElement("LeagueLevelUnitName")]
    public string LeagueLevelUnitName { get; set; } = string.Empty;
}
