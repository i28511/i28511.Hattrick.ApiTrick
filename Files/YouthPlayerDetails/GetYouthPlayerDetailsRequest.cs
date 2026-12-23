namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;

/// <summary>Request for youthplayerdetails: one youth player (reading only).</summary>
public sealed record GetYouthPlayerDetailsRequest : HattrickRequest
{
    internal override string FileName => "youthplayerdetails";

    /// <summary>Youth player ID.</summary>
    [QueryParameter("youthPlayerId")]
    public long? YouthPlayerId { get; init; }

    /// <summary>Whether to include the scout call (the scout's comments when the player was found). Default: false.</summary>
    [QueryParameter("showScoutCall")]
    public bool? ShowScoutCall { get; init; }

    /// <summary>Whether to include the player's last youth match. Default: false.</summary>
    [QueryParameter("showLastMatch")]
    public bool? ShowLastMatch { get; init; }
}
