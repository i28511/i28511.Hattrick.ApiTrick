namespace i28511.Hattrick.ApiTrick.Files.LeagueLevels;

/// <summary>
/// Request for league levels data.
/// </summary>
public sealed record GetLeagueLevelsRequest : HattrickRequest
{
    internal override string FileName => "leaguelevels";

    /// <summary>
    /// League (country) ID. If null, returns the league of the authenticated user's team.
    /// </summary>
    [QueryParameter("leagueID")]
    public long? LeagueId { get; init; }
}
