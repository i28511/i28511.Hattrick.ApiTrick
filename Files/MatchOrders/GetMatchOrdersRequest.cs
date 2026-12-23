using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Matches;

namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>Request for the matchorders file (actionType <c>view</c>): the orders of an upcoming match.</summary>
public sealed record GetMatchOrdersRequest : HattrickRequest
{
    internal override string FileName => "matchorders";

    /// <summary>The action: always <c>view</c> for reading.</summary>
    [QueryParameter("actionType")]
    public string ActionType => "view";

    /// <summary>Match ID. Null returns no match (<see cref="MatchOrdersData.MatchData"/> is null).</summary>
    [QueryParameter("matchID")]
    public long? MatchId { get; init; }

    /// <summary>Team ID, for users with more than one team. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>The system the match belongs to. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it (from <see cref="SourceSystem"/>).</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);
}
