namespace i28511.Hattrick.ApiTrick.Files.Search;

/// <summary>search: one page of search results.</summary>
public sealed record SearchData
{
    /// <summary>The search parameters as the server understood them.</summary>
    public SearchParams? Params { get; init; }

    /// <summary>Zero-based index of this page.</summary>
    public int? PageIndex { get; init; }

    /// <summary>Number of result pages.</summary>
    public int? Pages { get; init; }

    /// <summary>The results of this page.</summary>
    public required IReadOnlyList<SearchResult> Results { get; init; }
}

/// <summary>The parameters of a search.</summary>
public sealed record SearchParams
{
    /// <summary>Search type code.</summary>
    public int? SearchType { get; init; }

    /// <summary>First search text.</summary>
    public string? SearchString { get; init; }

    /// <summary>Second search text.</summary>
    public string? SearchString2 { get; init; }

    /// <summary>Searched ID (0 when not used).</summary>
    public long? SearchId { get; init; }

    /// <summary>League (country) the search was restricted to.</summary>
    public long? SearchLeagueId { get; init; }
}

/// <summary>A search result.</summary>
public sealed record SearchResult(long ResultId, string? ResultName);
