using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>
/// Complete team details data including user and team information.
/// </summary>
public sealed record TeamDetailsData
{
    /// <summary>User information.</summary>
    public required UserInfo User { get; init; }
    
    /// <summary>List of teams owned by the user.</summary>
    public required IReadOnlyList<TeamInfo> Teams { get; init; }
}

/// <summary>
/// User information including login details and manager status.
/// </summary>
public sealed record UserInfo
{
    /// <summary>The globally unique user ID.</summary>
    public required int UserId { get; init; }
    
    /// <summary>User's language preference.</summary>
    public required LanguageInfo Language { get; init; }
    
    /// <summary>Current supporter tier level.</summary>
    public SupporterTier? SupporterTier { get; init; }
    
    /// <summary>Username or nickname used in forums.</summary>
    public string? Loginname { get; init; }
    
    /// <summary>User's personal name or 'HIDDEN'.</summary>
    public string? Name { get; init; }
    
    /// <summary>User's ICQ number if any.</summary>
    public string? ICQ { get; init; }
    
    /// <summary>Date when the user signed up for Hattrick.</summary>
    public DateTime? SignupDate { get; init; }
    
    /// <summary>Date when the user gained control of this team.</summary>
    public DateTime? ActivationDate { get; init; }
    
    /// <summary>Date when the user last logged in.</summary>
    public DateTime? LastLoginDate { get; init; }
    
    /// <summary>Whether the user has received the manager license.</summary>
    public required bool HasManagerLicense { get; init; }
    
    /// <summary>National teams the user is involved with.</summary>
    public IReadOnlyList<NationalTeamInfo>? NationalTeams { get; init; }
}

/// <summary>
/// Language information.
/// </summary>
public sealed record LanguageInfo
{
    /// <summary>The globally unique language ID.</summary>
    public required int LanguageId { get; init; }
    
    /// <summary>The language name.</summary>
    public required string LanguageName { get; init; }
}

/// <summary>
/// National team information.
/// </summary>
public sealed record NationalTeamInfo
{
    /// <summary>The staff type ID from the position the user has in the national team.</summary>
    public required int NationalTeamStaffType { get; init; }
    
    /// <summary>The globally unique identifier of the national team.</summary>
    public required int NationalTeamId { get; init; }
    
    /// <summary>The name of the national team.</summary>
    public required string NationalTeamName { get; init; }
}

/// <summary>
/// Complete team information including arena, league, and statistics.
/// </summary>
public sealed record TeamInfo
{
    /// <summary>The globally unique team ID.</summary>
    public required int TeamId { get; init; }
    
    /// <summary>The full team name.</summary>
    public required string TeamName { get; init; }
    
    /// <summary>The short team name.</summary>
    public required string ShortTeamName { get; init; }
    
    /// <summary>Whether this is the user's primary team.</summary>
    public required bool IsPrimaryClub { get; init; }
    
    /// <summary>Date when club was founded.</summary>
    public required DateTime FoundedDate { get; init; }
    
    /// <summary>Whether the team is deactivated and not part of the league system.</summary>
    public required bool IsDeactivated { get; init; }
    
    /// <summary>Arena information.</summary>
    public required ArenaInfo Arena { get; init; }
    
    /// <summary>League information.</summary>
    public required LeagueInfo League { get; init; }
    
    /// <summary>Country information.</summary>
    public required CountryInfo Country { get; init; }
    
    /// <summary>Region information.</summary>
    public required RegionInfo Region { get; init; }
    
    /// <summary>Trainer (coach) information.</summary>
    public required TrainerInfo Trainer { get; init; }
    
    /// <summary>The home page URL that the team has specified.</summary>
    public string? HomePage { get; init; }
    
    /// <summary>URI to an image representing the dress of the team.</summary>
    public string? DressUri { get; init; }
    
    /// <summary>URI to the alternate dress image.</summary>
    public string? DressAlternateUri { get; init; }
    
    /// <summary>League level unit (series) information.</summary>
    public required LeagueLevelUnitInfo LeagueLevelUnit { get; init; }
    
    /// <summary>Bot status information.</summary>
    public required BotStatusInfo BotStatus { get; init; }
    
    /// <summary>Cup status information if team is in a cup.</summary>
    public CupInfo? Cup { get; init; }
    
    /// <summary>Power rating and rankings.</summary>
    public PowerRatingInfo? PowerRating { get; init; }
    
    /// <summary>Opponent's team ID if a friendly is booked, 0 if not.</summary>
    public int? FriendlyTeamId { get; init; }
    
    /// <summary>Number of victories in a row (minimum 2).</summary>
    public int? NumberOfVictories { get; init; }
    
    /// <summary>Number of undefeated matches in a row (minimum 2).</summary>
    public int? NumberOfUndefeated { get; init; }
    
    /// <summary>League rank based on level and position.</summary>
    public int? TeamRank { get; init; }
    
    /// <summary>Fan club information.</summary>
    public required FanclubInfo Fanclub { get; init; }
    
    /// <summary>The logo URL that the team has specified.</summary>
    public string? LogoUrl { get; init; }
    
    /// <summary>Youth team ID (0 if none).</summary>
    public int YouthTeamId { get; init; }
    
    /// <summary>Youth team name.</summary>
    public string? YouthTeamName { get; init; }
    
    /// <summary>Number of visits in the latest day with at least one visit.</summary>
    public int NumberOfVisits { get; init; }
    
    /// <summary>Guestbook information (supporter only).</summary>
    public GuestbookInfo? Guestbook { get; init; }
    
    /// <summary>Most recent press announcement (supporter only).</summary>
    public PressAnnouncementInfo? PressAnnouncement { get; init; }
    
    /// <summary>Team colors (supporter only).</summary>
    public TeamColorsInfo? TeamColors { get; init; }
    
    /// <summary>Acquired team flags.</summary>
    public FlagsInfo? Flags { get; init; }
    
    /// <summary>List of trophies won.</summary>
    public IReadOnlyList<TrophyInfo>? Trophies { get; init; }
    
    /// <summary>Teams that this user supports.</summary>
    public SupportedTeamsInfo? SupportedTeams { get; init; }
    
    /// <summary>Teams that support this user.</summary>
    public MySupportersInfo? MySupporters { get; init; }
    
    /// <summary>Whether the team is possible to challenge for a mid-week friendly.</summary>
    public bool PossibleToChallengeMidweek { get; init; }
    
    /// <summary>Whether the team is possible to challenge for a weekend friendly.</summary>
    public bool PossibleToChallengeWeekend { get; init; }
}

/// <summary>Arena information.</summary>
public sealed record ArenaInfo
{
    /// <summary>The globally unique arena ID.</summary>
    public required int ArenaId { get; init; }
    
    /// <summary>The arena name.</summary>
    public required string ArenaName { get; init; }
}

/// <summary>League information.</summary>
public sealed record LeagueInfo
{
    /// <summary>The globally unique league ID.</summary>
    public required int LeagueId { get; init; }
    
    /// <summary>The league name.</summary>
    public required string LeagueName { get; init; }
}

/// <summary>Country information.</summary>
public sealed record CountryInfo
{
    /// <summary>The globally unique country ID.</summary>
    public required int CountryId { get; init; }
    
    /// <summary>The country name.</summary>
    public required string CountryName { get; init; }
}

/// <summary>Region information.</summary>
public sealed record RegionInfo
{
    /// <summary>The globally unique region ID.</summary>
    public required int RegionId { get; init; }
    
    /// <summary>The region name.</summary>
    public required string RegionName { get; init; }
}

/// <summary>Trainer (coach) information.</summary>
public sealed record TrainerInfo
{
    /// <summary>The globally unique player ID of the trainer.</summary>
    public required int PlayerId { get; init; }
}

/// <summary>League level unit (series) information.</summary>
public sealed record LeagueLevelUnitInfo
{
    /// <summary>The globally unique league level unit ID.</summary>
    public required int LeagueLevelUnitId { get; init; }
    
    /// <summary>The name of the league level unit.</summary>
    public required string LeagueLevelUnitName { get; init; }
    
    /// <summary>The relative level, with 1 being the top series.</summary>
    public required int LeagueLevel { get; init; }
}

/// <summary>Bot status information.</summary>
public sealed record BotStatusInfo
{
    /// <summary>Whether the team is currently a bot.</summary>
    public required bool IsBot { get; init; }
    
    /// <summary>Date when the team was made a bot.</summary>
    public DateTime? BotSince { get; init; }
}

/// <summary>Cup status information.</summary>
public sealed record CupInfo
{
    /// <summary>Whether the team is still in the cup.</summary>
    public required bool StillInCup { get; init; }
    
    /// <summary>The globally unique cup ID.</summary>
    public int? CupId { get; init; }
    
    /// <summary>The name of the cup.</summary>
    public string? CupName { get; init; }
    
    /// <summary>League level for the cup (0 = National).</summary>
    public int? CupLeagueLevel { get; init; }
    
    /// <summary>Level of the cup (1 = National/Divisional, 2 = Challenger, 3 = Consolation).</summary>
    public CupLevel? CupLevel { get; init; }
    
    /// <summary>Index of the cup (1 = Emerald, 2 = Ruby, 3 = Sapphire for Challenger).</summary>
    public CupLevelIndex? CupLevelIndex { get; init; }
    
    /// <summary>Next round (or current if matches are ongoing).</summary>
    public int? MatchRound { get; init; }
    
    /// <summary>How many rounds are left in this cup.</summary>
    public int? MatchRoundsLeft { get; init; }
}

/// <summary>Power rating and rankings information.</summary>
public sealed record PowerRatingInfo
{
    /// <summary>Global power rating ranking.</summary>
    public required int GlobalRanking { get; init; }
    
    /// <summary>League power rating ranking.</summary>
    public required int LeagueRanking { get; init; }
    
    /// <summary>Region power rating ranking.</summary>
    public required int RegionRanking { get; init; }
    
    /// <summary>The power rating value.</summary>
    public required int PowerRating { get; init; }
}

/// <summary>Fan club information.</summary>
public sealed record FanclubInfo
{
    /// <summary>The globally unique fan club ID.</summary>
    public required int FanclubId { get; init; }
    
    /// <summary>The name of the fan club.</summary>
    public string? FanclubName { get; init; }
    
    /// <summary>The number of members in the fan club.</summary>
    public required int FanclubSize { get; init; }
}

/// <summary>Guestbook information.</summary>
public sealed record GuestbookInfo
{
    /// <summary>The number of postings in the team's guestbook.</summary>
    public required int NumberOfGuestbookItems { get; init; }
}

/// <summary>Press announcement information.</summary>
public sealed record PressAnnouncementInfo
{
    /// <summary>The subject text of the press announcement.</summary>
    public required string Subject { get; init; }
    
    /// <summary>The body of the press announcement.</summary>
    public required string Body { get; init; }
    
    /// <summary>When the press announcement was submitted.</summary>
    public required DateTime SendDate { get; init; }
}

/// <summary>Team colors information.</summary>
public sealed record TeamColorsInfo
{
    /// <summary>The background color from the club theme.</summary>
    public required string BackgroundColor { get; init; }
    
    /// <summary>The matching text color.</summary>
    public required string Color { get; init; }
}

/// <summary>Flags information.</summary>
public sealed record FlagsInfo
{
    /// <summary>Acquired home flags.</summary>
    public IReadOnlyList<FlagInfo>? HomeFlags { get; init; }
    
    /// <summary>Acquired away flags.</summary>
    public IReadOnlyList<FlagInfo>? AwayFlags { get; init; }
}

/// <summary>Flag information.</summary>
public sealed record FlagInfo
{
    /// <summary>The league ID for this flag.</summary>
    public required int LeagueId { get; init; }
    
    /// <summary>The league name for this flag.</summary>
    public required string LeagueName { get; init; }
    
    /// <summary>The country code for this flag.</summary>
    public required string CountryCode { get; init; }
}

/// <summary>Trophy information.</summary>
public sealed record TrophyInfo
{
    /// <summary>Type ID for the trophy.</summary>
    public required int TrophyTypeId { get; init; }
    
    /// <summary>The season the trophy was won.</summary>
    public required int TrophySeason { get; init; }
    
    /// <summary>The league level won.</summary>
    public required int LeagueLevel { get; init; }
    
    /// <summary>The league level unit ID.</summary>
    public required string LeagueLevelUnitId { get; init; }
    
    /// <summary>The name of the league level unit.</summary>
    public required string LeagueLevelUnitName { get; init; }
    
    /// <summary>Date when the trophy was gained.</summary>
    public required DateTime GainedDate { get; init; }
    
    /// <summary>URL to the trophy image.</summary>
    public required string ImageUrl { get; init; }
    
    /// <summary>League level of the cup (0 for main cups).</summary>
    public int? CupLeagueLevel { get; init; }
    
    /// <summary>Level of the cup.</summary>
    public CupLevel? CupLevel { get; init; }
    
    /// <summary>Index of the cup.</summary>
    public CupLevelIndex? CupLevelIndex { get; init; }
}

/// <summary>Supported teams information.</summary>
public sealed record SupportedTeamsInfo
{
    /// <summary>Total number of supported teams.</summary>
    public required int TotalItems { get; init; }
    
    /// <summary>Maximum items that can be shown.</summary>
    public required int MaxItems { get; init; }
    
    /// <summary>List of supported teams.</summary>
    public required IReadOnlyList<SupportedTeamInfo> Teams { get; init; }
}

/// <summary>Supported team information.</summary>
public sealed record SupportedTeamInfo
{
    /// <summary>User ID of the supported team owner.</summary>
    public required int UserId { get; init; }
    
    /// <summary>Login name of the supported team owner.</summary>
    public required string LoginName { get; init; }
    
    /// <summary>Team ID of the supported team.</summary>
    public required int TeamId { get; init; }
    
    /// <summary>Name of the supported team.</summary>
    public required string TeamName { get; init; }
    
    /// <summary>League ID of the supported team.</summary>
    public required int LeagueId { get; init; }
    
    /// <summary>League name of the supported team.</summary>
    public required string LeagueName { get; init; }
    
    /// <summary>League level unit ID of the supported team.</summary>
    public required int LeagueLevelUnitId { get; init; }
    
    /// <summary>League level unit name of the supported team.</summary>
    public required string LeagueLevelUnitName { get; init; }
    
    /// <summary>Last match information.</summary>
    public MatchSummaryInfo? LastMatch { get; init; }
    
    /// <summary>Next match information.</summary>
    public MatchSummaryInfo? NextMatch { get; init; }
    
    /// <summary>Most recent press announcement.</summary>
    public PressAnnouncementSummaryInfo? PressAnnouncement { get; init; }
}

/// <summary>Match summary information.</summary>
public sealed record MatchSummaryInfo
{
    /// <summary>The globally unique match ID.</summary>
    public required int MatchId { get; init; }
    
    /// <summary>The match date.</summary>
    public required DateTime MatchDate { get; init; }
    
    /// <summary>Home team ID.</summary>
    public required int HomeTeamId { get; init; }
    
    /// <summary>Home team name.</summary>
    public required string HomeTeamName { get; init; }
    
    /// <summary>Home team goals scored.</summary>
    public int? HomeGoals { get; init; }
    
    /// <summary>Away team ID.</summary>
    public required int AwayTeamId { get; init; }
    
    /// <summary>Away team name.</summary>
    public required string AwayTeamName { get; init; }
    
    /// <summary>Away team goals scored.</summary>
    public int? AwayGoals { get; init; }
}

/// <summary>Press announcement summary information.</summary>
public sealed record PressAnnouncementSummaryInfo
{
    /// <summary>When the press announcement was sent.</summary>
    public required DateTime SendDate { get; init; }
    
    /// <summary>The subject of the press announcement.</summary>
    public required string Subject { get; init; }
    
    /// <summary>The body of the press announcement.</summary>
    public required string Body { get; init; }
}

/// <summary>My supporters information.</summary>
public sealed record MySupportersInfo
{
    /// <summary>Total number of supporters.</summary>
    public required int TotalItems { get; init; }
    
    /// <summary>Maximum items that can be shown.</summary>
    public required int MaxItems { get; init; }
    
    /// <summary>List of supporter teams.</summary>
    public required IReadOnlyList<SupporterTeamInfo> Teams { get; init; }
}

/// <summary>Supporter team information.</summary>
public sealed record SupporterTeamInfo
{
    /// <summary>User ID of the supporter.</summary>
    public required int UserId { get; init; }
    
    /// <summary>Login name of the supporter.</summary>
    public required string LoginName { get; init; }
    
    /// <summary>Team ID of the supporter.</summary>
    public required int TeamId { get; init; }
    
    /// <summary>Team name of the supporter.</summary>
    public required string TeamName { get; init; }
    
    /// <summary>League ID of the supporter.</summary>
    public required int LeagueId { get; init; }
    
    /// <summary>League name of the supporter.</summary>
    public required string LeagueName { get; init; }
    
    /// <summary>League level unit ID of the supporter.</summary>
    public required int LeagueLevelUnitId { get; init; }
    
    /// <summary>League level unit name of the supporter.</summary>
    public required string LeagueLevelUnitName { get; init; }
}
