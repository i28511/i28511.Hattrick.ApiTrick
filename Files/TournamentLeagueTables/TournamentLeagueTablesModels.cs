namespace i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables;

/// <summary>tournamentleaguetables: the group tables of a tournament.</summary>
public sealed record TournamentLeagueTablesData
{
    /// <summary>Tournament ID.</summary>
    public long? TournamentId { get; init; }

    /// <summary>Tournament season.</summary>
    public int? Season { get; init; }

    /// <summary>One table per group.</summary>
    public required IReadOnlyList<TournamentLeagueTablesTable> Tables { get; init; }
}

/// <summary>The table of one group.</summary>
public sealed record TournamentLeagueTablesTable
{
    /// <summary>Group number.</summary>
    public required int GroupId { get; init; }

    /// <summary>The teams of the group (empty before the group has a table).</summary>
    public required IReadOnlyList<TournamentLeagueTablesTeam> Teams { get; init; }
}

/// <summary>A team in a group table.</summary>
public sealed record TournamentLeagueTablesTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Position in the group.</summary>
    public int? Position { get; init; }

    /// <summary>Points.</summary>
    public int? Points { get; init; }

    /// <summary>Matches played.</summary>
    public int? MatchesPlayed { get; init; }

    /// <summary>Goals scored.</summary>
    public int? GoalsFor { get; init; }

    /// <summary>Goals conceded.</summary>
    public int? GoalsAgainst { get; init; }

    /// <summary>Matches won.</summary>
    public int? Won { get; init; }

    /// <summary>Matches drawn.</summary>
    public int? Draws { get; init; }

    /// <summary>Matches lost.</summary>
    public int? Lost { get; init; }
}
