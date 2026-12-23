namespace i28511.Hattrick.ApiTrick.Files.MatchesArchive;

/// <summary>Request for the matchesarchive file: a team's past matches.</summary>
public sealed record GetMatchesArchiveRequest : HattrickRequest
{
    internal override string FileName => "matchesarchive";

    /// <summary>Team ID (senior or youth). Null uses the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }

    /// <summary>Whether <see cref="TeamId"/> is a youth team. Default: false.</summary>
    [QueryParameter("isYouth")]
    public bool? IsYouth { get; init; }

    /// <summary>First date of the period. Ignored when <see cref="Season"/> is set.</summary>
    [QueryParameter("firstMatchDate")]
    public DateOnly? FirstMatchDate { get; init; }

    /// <summary>Last date of the period. Ignored when <see cref="Season"/> is set.</summary>
    [QueryParameter("lastMatchDate")]
    public DateOnly? LastMatchDate { get; init; }

    /// <summary>Season to list (the season of the team's league). Senior teams only.</summary>
    [QueryParameter("season")]
    public int? Season { get; init; }

    /// <summary>Whether to include HTO (tournament) matches. Default: false.</summary>
    [QueryParameter("includeHTO")]
    public bool? IncludeHto { get; init; }
}
