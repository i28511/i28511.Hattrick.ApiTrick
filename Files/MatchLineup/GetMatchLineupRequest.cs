using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Matches;

namespace i28511.Hattrick.ApiTrick.Files.MatchLineup;

/// <summary>Request for the matchlineup file: one team's lineup and ratings in a match.</summary>
public sealed record GetMatchLineupRequest : HattrickRequest
{
    internal override string FileName => "matchlineup";

    /// <summary>Match ID. Null uses the team's latest match.</summary>
    [QueryParameter("matchID")]
    public long? MatchId { get; init; }

    /// <summary>Team ID (one of the two teams). Null uses the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }

    /// <summary>The system the match belongs to. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it (from <see cref="SourceSystem"/>).</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);
}
