namespace i28511.Hattrick.ApiTrick.Files.LadderDetails;

/// <summary>ladderdetails: a page of the standings of a ladder.</summary>
public sealed record LadderDetailsData
{
    /// <summary>Ladder ID.</summary>
    public required long LadderId { get; init; }

    /// <summary>Ladder name.</summary>
    public string? Name { get; init; }

    /// <summary>Number of teams in the ladder.</summary>
    public int? NumOfTeams { get; init; }

    /// <summary>Number of teams per page.</summary>
    public int? PageSize { get; init; }

    /// <summary>Zero-based index of this page.</summary>
    public int? PageIndex { get; init; }

    /// <summary>The team at the top of the ladder.</summary>
    public long? KingTeamId { get; init; }

    /// <summary>Name of the team at the top of the ladder.</summary>
    public string? KingTeamName { get; init; }

    /// <summary>Since when the top team holds first place.</summary>
    public DateTime? KingSince { get; init; }

    /// <summary>The teams on this page, by position.</summary>
    public required IReadOnlyList<LadderDetailsTeam> Teams { get; init; }
}

/// <summary>A team in the ladder standings.</summary>
public sealed record LadderDetailsTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Position in the ladder.</summary>
    public int? Position { get; init; }

    /// <summary>Matches won.</summary>
    public int? Wins { get; init; }

    /// <summary>Matches lost.</summary>
    public int? Lost { get; init; }

    /// <summary>Current run of wins.</summary>
    public int? WinsInARow { get; init; }

    /// <summary>Current run of losses.</summary>
    public int? LostInARow { get; init; }
}
