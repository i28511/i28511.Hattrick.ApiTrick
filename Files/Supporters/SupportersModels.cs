namespace i28511.Hattrick.ApiTrick.Files.Supporters;

/// <summary>supporters: the teams a user supports, or the supporters of a team, depending on the action.</summary>
public sealed record SupportersData
{
    /// <summary>The teams the user supports (action <c>supportedteams</c>), or null.</summary>
    public SupportersPage? SupportedTeams { get; init; }

    /// <summary>The supporters of the team (action <c>mysupporters</c>), or null.</summary>
    public SupportersPage? MySupporters { get; init; }
}

/// <summary>A page of supporter teams.</summary>
public sealed record SupportersPage
{
    /// <summary>Total number of items across all pages.</summary>
    public int? TotalItems { get; init; }

    /// <summary>Maximum number of items allowed.</summary>
    public int? MaxItems { get; init; }

    /// <summary>Zero-based index of this page.</summary>
    public int? PageIndex { get; init; }

    /// <summary>Number of pages.</summary>
    public int? Pages { get; init; }

    /// <summary>The teams on this page.</summary>
    public required IReadOnlyList<SupportersTeam> Teams { get; init; }
}

/// <summary>A supported or supporting team.</summary>
public sealed record SupportersTeam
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

    /// <summary>League level unit (series) ID.</summary>
    public long? LeagueLevelUnitId { get; init; }

    /// <summary>League level unit (series) name.</summary>
    public string? LeagueLevelUnitName { get; init; }

    /// <summary>The team's last match (supported teams only).</summary>
    public SupportersMatch? LastMatch { get; init; }

    /// <summary>The team's next match (supported teams only).</summary>
    public SupportersMatch? NextMatch { get; init; }

    /// <summary>The team's latest press announcement (supported teams only).</summary>
    public SupportersPressAnnouncement? PressAnnouncement { get; init; }
}

/// <summary>A match of a supported team.</summary>
public sealed record SupportersMatch
{
    /// <summary>Match ID.</summary>
    public long? MatchId { get; init; }

    /// <summary>Match date.</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Home team ID.</summary>
    public long? HomeTeamId { get; init; }

    /// <summary>Home team name.</summary>
    public string? HomeTeamName { get; init; }

    /// <summary>Away team ID.</summary>
    public long? AwayTeamId { get; init; }

    /// <summary>Away team name.</summary>
    public string? AwayTeamName { get; init; }

    /// <summary>Home goals (last match only).</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals (last match only).</summary>
    public int? AwayGoals { get; init; }
}

/// <summary>A press announcement of a supported team.</summary>
public sealed record SupportersPressAnnouncement
{
    /// <summary>When it was published.</summary>
    public DateTime? SendDate { get; init; }

    /// <summary>Subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Body (may contain HT-ML).</summary>
    public string? Body { get; init; }
}
