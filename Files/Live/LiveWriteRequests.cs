using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Matches;

namespace i28511.Hattrick.ApiTrick.Files.Live;

/// <summary>
/// Action <c>live/addMatch</c>: adds a match to the user's live list and returns the list. No extended
/// permission is needed (<see cref="ChppWriteActions.AddLiveMatch"/>).
/// </summary>
public sealed record AddLiveMatchRequest : HattrickRequest
{
    internal override string FileName => "live";

    /// <summary>The CHPP action: <c>addMatch</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.AddLiveMatch.ActionType;

    /// <summary>The match to add.</summary>
    [QueryParameter("matchID")]
    public required long MatchId { get; init; }

    /// <summary>The system the match belongs to. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it.</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);
}

/// <summary>
/// Action <c>live/deleteMatch</c>: removes a match from the user's live list and returns the list. No
/// extended permission is needed (<see cref="ChppWriteActions.DeleteLiveMatch"/>).
/// </summary>
public sealed record DeleteLiveMatchRequest : HattrickRequest
{
    internal override string FileName => "live";

    /// <summary>The CHPP action: <c>deleteMatch</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.DeleteLiveMatch.ActionType;

    /// <summary>The match to remove.</summary>
    [QueryParameter("matchID")]
    public required long MatchId { get; init; }

    /// <summary>The system the match belongs to. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it.</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);
}
