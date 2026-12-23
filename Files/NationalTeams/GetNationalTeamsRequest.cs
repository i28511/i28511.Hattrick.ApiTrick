namespace i28511.Hattrick.ApiTrick.Files.NationalTeams;

/// <summary>
/// Request for the list of national teams.
/// </summary>
public sealed record GetNationalTeamsRequest : HattrickRequest
{
    internal override string FileName => "nationalteams";

    /// <summary>
    /// Which national teams to list (senior or U21). If null, CHPP returns the senior national teams.
    /// </summary>
    [QueryParameter("LeagueOfficeTypeID")]
    public NationalTeamsLeagueOfficeType? LeagueOfficeType { get; init; }
}
