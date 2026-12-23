namespace i28511.Hattrick.ApiTrick.Files.LeagueDetails;

/// <summary>
/// Request for league details data.
/// </summary>
public sealed record GetLeagueDetailsRequest : HattrickRequest
{
    internal override string FileName => "leaguedetails";

    /// <summary>
    /// League level unit (series) ID. If null, returns the series of the authenticated user's team.
    /// </summary>
    [QueryParameter("leagueLevelUnitID")]
    public long? LeagueLevelUnitId { get; init; }
}
