namespace i28511.Hattrick.ApiTrick.Files.WorldDetails;

/// <summary>
/// Request for world details data.
/// </summary>
public sealed record GetWorldDetailsRequest : HattrickRequest
{
    internal override string FileName => "worlddetails";

    /// <summary>
    /// League ID to get. If null (and <see cref="CountryId"/> is null), all leagues are returned.
    /// </summary>
    [QueryParameter("leagueID")]
    public long? LeagueId { get; init; }

    /// <summary>
    /// Country ID to get, as an alternative to <see cref="LeagueId"/>.
    /// </summary>
    [QueryParameter("countryID")]
    public long? CountryId { get; init; }

    /// <summary>
    /// Whether to include the list of regions of each country. Only honoured together with a league or country.
    /// Default: false
    /// </summary>
    [QueryParameter("includeRegions")]
    public bool? IncludeRegions { get; init; }
}
