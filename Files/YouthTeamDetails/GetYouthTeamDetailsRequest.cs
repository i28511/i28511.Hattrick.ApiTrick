namespace i28511.Hattrick.ApiTrick.Files.YouthTeamDetails;

/// <summary>Request for youthteamdetails: a youth academy.</summary>
public sealed record GetYouthTeamDetailsRequest : HattrickRequest
{
    internal override string FileName => "youthteamdetails";

    /// <summary>Youth team ID. If null, returns the authenticated user's youth team.</summary>
    [QueryParameter("youthTeamId")]
    public long? YouthTeamId { get; init; }

    /// <summary>Whether to include the youth scouts (only for the user's own youth team). Default: false.</summary>
    [QueryParameter("showScouts")]
    public bool? ShowScouts { get; init; }
}
