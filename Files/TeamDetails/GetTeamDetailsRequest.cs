namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>
/// Request for team details data.
/// </summary>
public sealed record GetTeamDetailsRequest : HattrickRequest
{
    internal override string FileName => "teamdetails";

    /// <summary>
    /// Team ID to get details for. If null, returns details for the authenticated user's team.
    /// teamID and userID generate the same result, except that ownerless teams 
    /// can only be accessed if submitting a teamID.
    /// </summary>
    [QueryParameter("teamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// User ID to get details for. If null and TeamId is also null, 
    /// returns details for the authenticated user.
    /// </summary>
    [QueryParameter("userID")]
    public int? UserId { get; init; }

    /// <summary>
    /// Whether or not the team's own country should be included in the flag collections.
    /// Default: false
    /// </summary>
    [QueryParameter("includeDomesticFlags")]
    public bool? IncludeDomesticFlags { get; init; }

    /// <summary>
    /// Whether or not the flag collection should be provided.
    /// Default: false
    /// </summary>
    [QueryParameter("includeFlags")]
    public bool? IncludeFlags { get; init; }

    /// <summary>
    /// Whether or not the supported teams and the teams supporters should be included.
    /// Default: false
    /// </summary>
    [QueryParameter("includeSupporters")]
    public bool? IncludeSupporters { get; init; }
}
