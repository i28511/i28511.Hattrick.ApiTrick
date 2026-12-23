namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>teamdetails: the user and their teams.</summary>
public sealed record TeamDetailsData
{
    /// <summary>The team owner.</summary>
    public required TeamDetailsUser User { get; init; }

    /// <summary>The user's teams (primary club first, then any secondary clubs).</summary>
    public required IReadOnlyList<TeamDetailsTeam> Teams { get; init; }
}

/// <summary>The owner of the teams.</summary>
public sealed record TeamDetailsUser
{
    /// <summary>User ID.</summary>
    public required long UserId { get; init; }

    /// <summary>Language ID.</summary>
    public int? LanguageId { get; init; }

    /// <summary>Language name.</summary>
    public string? LanguageName { get; init; }

    /// <summary>Currency name (for example €).</summary>
    public string? CurrencyName { get; init; }

    /// <summary>Currency rate against the Swedish krona used internally by Hattrick.</summary>
    public decimal? CurrencyRate { get; init; }

    /// <summary>Supporter tier as Hattrick names it (<c>none</c>, <c>silver</c>, <c>gold</c>, <c>platinum</c>, <c>diamond</c>).</summary>
    public string? SupporterTier { get; init; }

    /// <summary>Login name.</summary>
    public string? LoginName { get; init; }

    /// <summary>Real name, or <c>HIDDEN</c>.</summary>
    public string? Name { get; init; }

    /// <summary>ICQ number, when published.</summary>
    public string? Icq { get; init; }

    /// <summary>When the user signed up.</summary>
    public DateTime? SignupDate { get; init; }

    /// <summary>When the user activated the account.</summary>
    public DateTime? ActivationDate { get; init; }

    /// <summary>Last login.</summary>
    public DateTime? LastLoginDate { get; init; }

    /// <summary>Whether the user holds the manager license.</summary>
    public bool? HasManagerLicense { get; init; }

    /// <summary>National teams the user coaches.</summary>
    public required IReadOnlyList<TeamDetailsNationalTeam> NationalTeams { get; init; }
}

/// <summary>A national team coached by the user.</summary>
public sealed record TeamDetailsNationalTeam(int NationalTeamId, string? NationalTeamName);

/// <summary>One of the user's teams.</summary>
public sealed record TeamDetailsTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public required string TeamName { get; init; }

    /// <summary>Short team name.</summary>
    public string? ShortTeamName { get; init; }

    /// <summary>Whether this is the user's primary club.</summary>
    public bool? IsPrimaryClub { get; init; }

    /// <summary>When the team was founded.</summary>
    public DateTime? FoundedDate { get; init; }

    /// <summary>Whether the team is deactivated.</summary>
    public bool? IsDeactivated { get; init; }

    /// <summary>Gender of the team (1 = men).</summary>
    public int? GenderId { get; init; }

    /// <summary>League system ID.</summary>
    public int? LeagueSystemId { get; init; }

    /// <summary>The team's arena.</summary>
    public TeamDetailsIdName? Arena { get; init; }

    /// <summary>The league (country league system).</summary>
    public TeamDetailsIdName? League { get; init; }

    /// <summary>The country.</summary>
    public TeamDetailsIdName? Country { get; init; }

    /// <summary>The region.</summary>
    public TeamDetailsIdName? Region { get; init; }

    /// <summary>Player ID of the trainer.</summary>
    public long? TrainerPlayerId { get; init; }

    /// <summary>Home page URL.</summary>
    public string? HomePage { get; init; }

    /// <summary>Kit image URI.</summary>
    public string? DressUri { get; init; }

    /// <summary>Alternate kit image URI.</summary>
    public string? DressAlternateUri { get; init; }

    /// <summary>The series the team plays in, when available.</summary>
    public TeamDetailsLeagueLevelUnit? LeagueLevelUnit { get; init; }

    /// <summary>Whether the team is a bot.</summary>
    public bool? IsBot { get; init; }

    /// <summary>When the team became a bot, if it is one.</summary>
    public DateTime? BotSince { get; init; }

    /// <summary>Cup status, when available.</summary>
    public TeamDetailsCup? Cup { get; init; }

    /// <summary>Power rating and rankings.</summary>
    public TeamDetailsPowerRating? PowerRating { get; init; }

    /// <summary>The team booked for a friendly, or 0.</summary>
    public long? FriendlyTeamId { get; init; }

    /// <summary>Current winning streak.</summary>
    public int? NumberOfVictories { get; init; }

    /// <summary>Current unbeaten streak.</summary>
    public int? NumberOfUndefeated { get; init; }

    /// <summary>Team rank.</summary>
    public int? TeamRank { get; init; }

    /// <summary>Fan club.</summary>
    public TeamDetailsFanclub? Fanclub { get; init; }

    /// <summary>Logo URL.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Youth team ID, when the team has one.</summary>
    public long? YouthTeamId { get; init; }

    /// <summary>Youth team name.</summary>
    public string? YouthTeamName { get; init; }

    /// <summary>Number of visits to the team page.</summary>
    public int? NumberOfVisits { get; init; }

    /// <summary>Flags collected away (with <c>includeFlags</c>).</summary>
    public required IReadOnlyList<TeamDetailsFlag> AwayFlags { get; init; }

    /// <summary>Flags collected at home (with <c>includeFlags</c>).</summary>
    public required IReadOnlyList<TeamDetailsFlag> HomeFlags { get; init; }

    /// <summary>Trophies.</summary>
    public required IReadOnlyList<TeamDetailsTrophy> Trophies { get; init; }

    /// <summary>Teams this team supports (with <c>includeSupporters</c>).</summary>
    public required IReadOnlyList<TeamDetailsSupportedTeam> SupportedTeams { get; init; }

    /// <summary>Whether the team can be challenged for a midweek friendly.</summary>
    public bool? PossibleToChallengeMidweek { get; init; }

    /// <summary>Whether the team can be challenged for a weekend friendly.</summary>
    public bool? PossibleToChallengeWeekend { get; init; }
}

/// <summary>An ID and a name.</summary>
public sealed record TeamDetailsIdName(long Id, string? Name);

/// <summary>The series a team plays in.</summary>
public sealed record TeamDetailsLeagueLevelUnit(long LeagueLevelUnitId, string? LeagueLevelUnitName, int? LeagueLevel);

/// <summary>Cup status of a team.</summary>
public sealed record TeamDetailsCup
{
    /// <summary>Whether the team is still in the cup.</summary>
    public bool? StillInCup { get; init; }

    /// <summary>Cup ID.</summary>
    public long? CupId { get; init; }

    /// <summary>Cup name.</summary>
    public string? CupName { get; init; }

    /// <summary>League level of the cup (0 = national cup).</summary>
    public int? CupLeagueLevel { get; init; }

    /// <summary>Cup level (1 = national, 2 = challenger, 3 = consolation).</summary>
    public int? CupLevel { get; init; }

    /// <summary>Cup level index.</summary>
    public int? CupLevelIndex { get; init; }

    /// <summary>Current round.</summary>
    public int? MatchRound { get; init; }

    /// <summary>Rounds left.</summary>
    public int? MatchRoundsLeft { get; init; }
}

/// <summary>Power rating and rankings.</summary>
public sealed record TeamDetailsPowerRating(int? GlobalRanking, int? LeagueRanking, int? RegionRanking, int? PowerRating);

/// <summary>Fan club of a team.</summary>
public sealed record TeamDetailsFanclub(long? FanclubId, string? FanclubName, int? FanclubSize);

/// <summary>A collected flag.</summary>
public sealed record TeamDetailsFlag(int LeagueId, string? LeagueName, string? CountryCode);

/// <summary>A trophy won by the team.</summary>
public sealed record TeamDetailsTrophy
{
    /// <summary>Trophy type.</summary>
    public required int TrophyTypeId { get; init; }

    /// <summary>Season it was won.</summary>
    public int? TrophySeason { get; init; }

    /// <summary>League level.</summary>
    public int? LeagueLevel { get; init; }

    /// <summary>Series ID.</summary>
    public long? LeagueLevelUnitId { get; init; }

    /// <summary>Series name.</summary>
    public string? LeagueLevelUnitName { get; init; }

    /// <summary>When it was won.</summary>
    public DateTime? GainedDate { get; init; }

    /// <summary>Image URL.</summary>
    public string? ImageUrl { get; init; }

    /// <summary>Cup league level, for cup trophies.</summary>
    public int? CupLeagueLevel { get; init; }

    /// <summary>Cup level, for cup trophies.</summary>
    public int? CupLevel { get; init; }

    /// <summary>Cup level index, for cup trophies.</summary>
    public int? CupLevelIndex { get; init; }
}

/// <summary>A team supported by this team's owner.</summary>
public sealed record TeamDetailsSupportedTeam
{
    /// <summary>Owner's user ID.</summary>
    public long? UserId { get; init; }

    /// <summary>Owner's login name.</summary>
    public string? LoginName { get; init; }

    /// <summary>Team ID.</summary>
    public long? TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>League ID.</summary>
    public int? LeagueId { get; init; }

    /// <summary>League name.</summary>
    public string? LeagueName { get; init; }

    /// <summary>Series ID.</summary>
    public long? LeagueLevelUnitId { get; init; }

    /// <summary>Series name.</summary>
    public string? LeagueLevelUnitName { get; init; }
}
