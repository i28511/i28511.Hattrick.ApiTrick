using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Matches;

namespace i28511.Hattrick.ApiTrick.Files.MatchDetails;

/// <summary>Request for the matchdetails file: the details, ratings and (optionally) events of a match.</summary>
public sealed record GetMatchDetailsRequest : HattrickRequest
{
    internal override string FileName => "matchdetails";

    /// <summary>Match ID. Null uses the user's latest match.</summary>
    [QueryParameter("matchID")]
    public long? MatchId { get; init; }

    /// <summary>Whether to include the match events (<see cref="MatchDetailsMatch.Events"/>). Default: false.</summary>
    [QueryParameter("matchEvents")]
    public bool? MatchEvents { get; init; }

    /// <summary>The system the match belongs to. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it (from <see cref="SourceSystem"/>).</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);
}
