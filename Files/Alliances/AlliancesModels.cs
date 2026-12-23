namespace i28511.Hattrick.ApiTrick.Files.Alliances;

/// <summary>alliances: a page of alliance search results.</summary>
public sealed record AlliancesData
{
    /// <summary>The user's supporter tier as Hattrick names it (for example <c>none</c>).</summary>
    public string? UserSupporterTier { get; init; }

    /// <summary>Zero-based index of this page.</summary>
    public int? PageIndex { get; init; }

    /// <summary>Number of pages of results.</summary>
    public int? Pages { get; init; }

    /// <summary>The alliances found.</summary>
    public required IReadOnlyList<AlliancesAlliance> Alliances { get; init; }
}

/// <summary>One alliance in the search results.</summary>
public sealed record AlliancesAlliance
{
    /// <summary>Alliance ID.</summary>
    public required long AllianceId { get; init; }

    /// <summary>Alliance name (HTML entities decoded).</summary>
    public string? AllianceName { get; init; }

    /// <summary>Alliance description (HTML entities decoded).</summary>
    public string? AllianceDescription { get; init; }
}
