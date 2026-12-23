using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Matches;

namespace i28511.Hattrick.ApiTrick.Files.Live;

/// <summary>Which matches the live request reads.</summary>
public enum LiveViewAction
{
    /// <summary>All matches on the user's live list (<c>viewAll</c>).</summary>
    ViewAll = 0,

    /// <summary>One match of the live list (<c>view</c>, with <see cref="GetLiveRequest.MatchId"/>).</summary>
    View = 1
}

/// <summary>Request for the live file (reading: actionType <c>viewAll</c> or <c>view</c>).</summary>
public sealed record GetLiveRequest : HattrickRequest
{
    internal override string FileName => "live";

    /// <summary>Which matches to read. Default: <see cref="LiveViewAction.ViewAll"/>.</summary>
    public LiveViewAction Action { get; init; } = LiveViewAction.ViewAll;

    /// <summary>The <c>actionType</c> parameter (from <see cref="Action"/>).</summary>
    [QueryParameter("actionType")]
    public string ActionType => Action == LiveViewAction.View ? "view" : "viewAll";

    /// <summary>Match ID, for <see cref="LiveViewAction.View"/>.</summary>
    [QueryParameter("matchID")]
    public long? MatchId { get; init; }

    /// <summary>The system of <see cref="MatchId"/>. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it (from <see cref="SourceSystem"/>).</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);
}
