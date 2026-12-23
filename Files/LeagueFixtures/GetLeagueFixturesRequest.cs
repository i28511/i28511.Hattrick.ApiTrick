namespace i28511.Hattrick.ApiTrick.Files.LeagueFixtures;

/// <summary>
/// Request for league fixtures data.
/// </summary>
public sealed record GetLeagueFixturesRequest : HattrickRequest
{
    internal override string FileName => "leaguefixtures";

    /// <summary>
    /// League level unit (series) ID. If null, returns the series of the authenticated user's team.
    /// </summary>
    [QueryParameter("leagueLevelUnitID")]
    public long? LeagueLevelUnitId { get; init; }

    /// <summary>
    /// Season. If null, returns the current season.
    /// </summary>
    [QueryParameter("season")]
    public int? Season { get; init; }
}
