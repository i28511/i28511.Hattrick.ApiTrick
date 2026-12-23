using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.TournamentList;

/// <summary>tournamentlist: the tournaments the user's team takes part in.</summary>
public sealed record TournamentListData
{
    /// <summary>The tournaments.</summary>
    public required IReadOnlyList<TournamentListTournament> Tournaments { get; init; }
}

/// <summary>A tournament.</summary>
public sealed record TournamentListTournament
{
    /// <summary>Tournament ID.</summary>
    public required long TournamentId { get; init; }

    /// <summary>Tournament name.</summary>
    public string? Name { get; init; }

    /// <summary>Tournament type.</summary>
    public TournamentType? TournamentType { get; init; }

    /// <summary>Tournament season.</summary>
    public int? Season { get; init; }

    /// <summary>Logo address.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Trophy type code.</summary>
    public int? TrophyType { get; init; }

    /// <summary>Number of teams.</summary>
    public int? NumberOfTeams { get; init; }

    /// <summary>Number of groups.</summary>
    public int? NumberOfGroups { get; init; }

    /// <summary>Last match round played.</summary>
    public int? LastMatchRound { get; init; }

    /// <summary>When the first match round was played.</summary>
    public DateTime? FirstMatchRoundDate { get; init; }

    /// <summary>When the next match round is played.</summary>
    public DateTime? NextMatchRoundDate { get; init; }

    /// <summary>Whether matches are being played now.</summary>
    public bool? IsMatchesOngoing { get; init; }

    /// <summary>User who created the tournament (0 for tournaments created by Hattrick).</summary>
    public long? CreatorUserId { get; init; }

    /// <summary>Login name of the creator.</summary>
    public string? CreatorLoginName { get; init; }
}
