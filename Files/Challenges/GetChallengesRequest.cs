namespace i28511.Hattrick.ApiTrick.Files.Challenges;

/// <summary>Request for the challenges file (actionType <c>view</c>): friendly challenges sent and received.</summary>
public sealed record GetChallengesRequest : HattrickRequest
{
    internal override string FileName => "challenges";

    /// <summary>The action: always <c>view</c> for reading.</summary>
    [QueryParameter("actionType")]
    public string ActionType => "view";

    /// <summary>Team ID, for users with more than one team. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>Whether to show weekend friendlies instead of midweek ones. Default: false.</summary>
    [QueryParameter("isWeekendFriendly")]
    public bool? IsWeekendFriendly { get; init; }
}
