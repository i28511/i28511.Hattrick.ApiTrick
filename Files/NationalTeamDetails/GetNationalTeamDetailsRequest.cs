namespace i28511.Hattrick.ApiTrick.Files.NationalTeamDetails;

/// <summary>
/// Request for national team details data.
/// </summary>
public sealed record GetNationalTeamDetailsRequest : HattrickRequest
{
    internal override string FileName => "nationalteamdetails";

    /// <summary>
    /// National team ID (senior or U21).
    /// </summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
