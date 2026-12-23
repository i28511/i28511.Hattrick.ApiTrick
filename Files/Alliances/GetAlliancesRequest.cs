namespace i28511.Hattrick.ApiTrick.Files.Alliances;

/// <summary>Request for the alliances file: a search for alliances (federations).</summary>
public sealed record GetAlliancesRequest : HattrickRequest
{
    internal override string FileName => "alliances";

    /// <summary>Kind of search, as a CHPP code (<c>1</c> searches by the start of the alliance name).</summary>
    [QueryParameter("searchType")]
    public int? SearchType { get; init; }

    /// <summary>The text to search for.</summary>
    [QueryParameter("searchFor")]
    public string? SearchFor { get; init; }

    /// <summary>Restricts the search to alliances using this language.</summary>
    [QueryParameter("searchLanguageID")]
    public int? SearchLanguageId { get; init; }

    /// <summary>Zero-based page of results.</summary>
    [QueryParameter("pageIndex")]
    public int? PageIndex { get; init; }
}
