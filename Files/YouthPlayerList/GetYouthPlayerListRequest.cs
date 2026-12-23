namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>Request for youthplayerlist: the players of the user's youth academy.</summary>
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

    /// <summary>Whether to include the scout call of each player (details only). Default: false.</summary>
    [QueryParameter("showScoutCall")]
    public bool? ShowScoutCall { get; init; }

    /// <summary>Whether to include the last match of each player (details only). Default: false.</summary>
    [QueryParameter("showLastMatch")]
    public bool? ShowLastMatch { get; init; }
}
