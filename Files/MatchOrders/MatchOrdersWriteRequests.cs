using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>
/// Write action <c>matchorders/setmatchorder</c>: sends the lineup and orders of an upcoming match in the body
/// of a signed POST. Needs the extended permission <c>set_matchorder</c> (<see cref="ChppWriteActions.SetMatchOrder"/>).
/// </summary>
public sealed record SetMatchOrderRequest : HattrickRequest
{
    internal override string FileName => "matchorders";

    internal override OAuthScope? RequiredScope => ChppWriteActions.SetMatchOrder.RequiredScope;

    /// <summary>The CHPP action: <c>setmatchorder</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.SetMatchOrder.ActionType;

    /// <summary>The match.</summary>
    [QueryParameter("matchID")]
    public required long MatchId { get; init; }

    /// <summary>Team ID, for users with more than one team. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>The system the match belongs to. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it.</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);

    /// <summary>The lineup and orders to send.</summary>
    public required MatchOrdersLineupInput Lineup { get; init; }

    /// <summary>The <c>lineup</c> form parameter (JSON).</summary>
    [FormParameter("lineup")]
    public string LineupJson => Lineup.ToJson();
}

/// <summary>
/// Action <c>matchorders/predictratings</c>: the ratings a lineup would get, without saving it. With a
/// <see cref="Lineup"/> it is a signed POST with the lineup in the body; without one, Hattrick predicts the
/// orders already saved. No extended permission is needed (<see cref="ChppWriteActions.PredictRatings"/>).
/// </summary>
public sealed record PredictRatingsRequest : HattrickRequest
{
    internal override string FileName => "matchorders";

    /// <summary>The CHPP action: <c>predictratings</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.PredictRatings.ActionType;

    /// <summary>The match.</summary>
    [QueryParameter("matchID")]
    public required long MatchId { get; init; }

    /// <summary>Team ID, for users with more than one team. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>The system the match belongs to. Null means Hattrick.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The <c>sourceSystem</c> parameter as CHPP expects it.</summary>
    [QueryParameter("sourceSystem")]
    public string? SourceSystemParameter => MatchSourceSystems.Format(SourceSystem);

    /// <summary>The lineup to evaluate, or null for the saved orders.</summary>
    public MatchOrdersLineupInput? Lineup { get; init; }

    /// <summary>The <c>lineup</c> form parameter (JSON), or null.</summary>
    [FormParameter("lineup")]
    public string? LineupJson => Lineup?.ToJson();
}
