namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>Request for youthplayerlist: the players of one of the user's youth academies (the primary club's by default).</summary>
public sealed record GetYouthPlayerListRequest : HattrickRequest
{
    /// <summary>The <c>actionType</c> that returns IDs and names only (the CHPP default).</summary>
    public const string ListAction = "list";

    /// <summary>The <c>actionType</c> that returns every player with details and skills.</summary>
    public const string DetailsAction = "details";

    internal override string FileName => "youthplayerlist";

    /// <summary>
    /// <see cref="ListAction"/> (default) or <see cref="DetailsAction"/>. With details each player carries
    /// age, skills and, when asked, the scout call and the last match.
    /// </summary>
    [QueryParameter("actionType")]
    public string? ActionType { get; init; }

    /// <summary>
    /// Youth team ID of the academy to read. Null uses the youth team of the user's primary club; set it to read
    /// the academy of a supporter's extra club. Only the user's own academies are accepted.
    /// </summary>
    [QueryParameter("youthTeamID")]
    public long? YouthTeamId { get; init; }

    /// <summary>Whether to include the scout call of each player (details only). Default: false.</summary>
    [QueryParameter("showScoutCall")]
    public bool? ShowScoutCall { get; init; }

    /// <summary>Whether to include the last match of each player (details only). Default: false.</summary>
    [QueryParameter("showLastMatch")]
    public bool? ShowLastMatch { get; init; }
}
