using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.Matches;

/// <summary>Request for the matches file: a team's recent and upcoming matches.</summary>
public sealed record GetMatchesRequest : HattrickRequest
{
    internal override string FileName => "matches";

    /// <summary>Team ID (senior or youth). Null uses the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }

    /// <summary>Whether <see cref="TeamId"/> is a youth team. Default: false.</summary>
    [QueryParameter("isYouth")]
    public bool? IsYouth { get; init; }

    /// <summary>The last match date to include (the list ends at this date). Null uses the default window.</summary>
    [QueryParameter("lastMatchDate")]
    public DateOnly? LastMatchDate { get; init; }
}
