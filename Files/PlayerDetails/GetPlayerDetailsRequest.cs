namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails;

/// <summary>Request for the playerdetails file (reading, <c>actionType=view</c>): the details of one player.</summary>
public sealed record GetPlayerDetailsRequest : HattrickRequest
{
    internal override string FileName => "playerdetails";

    /// <summary>The CHPP action: always <c>view</c> for reading.</summary>
    [QueryParameter("actionType")]
    public string ActionType => "view";

    /// <summary>Player ID (mandatory for CHPP).</summary>
    [QueryParameter("playerID")]
    public long? PlayerId { get; init; }

    /// <summary>Whether to include the player's last match (<see cref="PlayerDetailsPlayer.LastMatch"/>).</summary>
    [QueryParameter("includeMatchInfo")]
    public bool? IncludeMatchInfo { get; init; }
}
