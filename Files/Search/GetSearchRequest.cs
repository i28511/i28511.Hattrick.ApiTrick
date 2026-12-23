namespace i28511.Hattrick.ApiTrick.Files.Search;

/// <summary>
/// Request for a Hattrick search (players, teams, users, series, arenas, regions, matches).
/// </summary>
public sealed record GetSearchRequest : HattrickRequest
{
    internal override string FileName => "search";

    /// <summary>
    /// What to search for, as the CHPP <c>searchType</c> code (for example 4 for teams by name).
    /// </summary>
    [QueryParameter("searchType")]
    public int? SearchType { get; init; }

    /// <summary>
    /// Text to search for (for example a name, or a player's first name).
    /// </summary>
    [QueryParameter("searchString")]
    public string? SearchString { get; init; }

    /// <summary>
    /// Second text to search for (for example a player's last name).
    /// </summary>
    [QueryParameter("searchString2")]
    public string? SearchString2 { get; init; }

    /// <summary>
    /// ID to search for, for the search types that look up by ID.
    /// </summary>
    [QueryParameter("searchID")]
    public long? SearchId { get; init; }

    /// <summary>
    /// League (country) to restrict the search to.
    /// </summary>
    [QueryParameter("searchLeagueID")]
    public long? SearchLeagueId { get; init; }

    /// <summary>
    /// Zero-based page of the results.
    /// </summary>
    [QueryParameter("pageIndex")]
    public int? PageIndex { get; init; }
}
