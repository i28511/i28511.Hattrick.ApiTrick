namespace i28511.Hattrick.ApiTrick.Files.RegionDetails;

/// <summary>
/// Request for region details data.
/// </summary>
public sealed record GetRegionDetailsRequest : HattrickRequest
{
    internal override string FileName => "regiondetails";

    /// <summary>
    /// Region ID. If null, returns the region of the authenticated user's team.
    /// </summary>
    [QueryParameter("regionID")]
    public long? RegionId { get; init; }
}
