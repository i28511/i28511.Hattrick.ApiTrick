namespace i28511.Hattrick.ApiTrick.Files.ArenaDetails;

/// <summary>arenadetails: an arena, its capacity and any expansion under way.</summary>
public sealed record ArenaDetailsData
{
    /// <summary>Arena ID.</summary>
    public required long ArenaId { get; init; }

    /// <summary>Arena name.</summary>
    public string? ArenaName { get; init; }

    /// <summary>Arena image (protocol-relative URL).</summary>
    public string? ArenaImage { get; init; }

    /// <summary>Fallback arena image (protocol-relative URL).</summary>
    public string? ArenaFallbackImage { get; init; }

    /// <summary>The team that owns the arena.</summary>
    public ArenaDetailsRef? Team { get; init; }

    /// <summary>The arena's league (country).</summary>
    public ArenaDetailsRef? League { get; init; }

    /// <summary>The arena's region.</summary>
    public ArenaDetailsRef? Region { get; init; }

    /// <summary>Current seats.</summary>
    public ArenaDetailsCapacity? CurrentCapacity { get; init; }

    /// <summary>Seats after the expansion under way, or null when there is none.</summary>
    public ArenaDetailsCapacity? ExpandedCapacity { get; init; }
}

/// <summary>An ID and a name.</summary>
/// <param name="Id">ID.</param>
/// <param name="Name">Name.</param>
public sealed record ArenaDetailsRef(long Id, string? Name);

/// <summary>Seats by type.</summary>
public sealed record ArenaDetailsCapacity
{
    /// <summary>When the arena was last rebuilt (current capacity only), or null.</summary>
    public DateTime? RebuiltDate { get; init; }

    /// <summary>When the expansion finishes (expanded capacity only), or null.</summary>
    public DateTime? ExpansionDate { get; init; }

    /// <summary>Terraces.</summary>
    public int? Terraces { get; init; }

    /// <summary>Basic seats.</summary>
    public int? Basic { get; init; }

    /// <summary>Seats under the roof.</summary>
    public int? Roof { get; init; }

    /// <summary>VIP boxes.</summary>
    public int? Vip { get; init; }

    /// <summary>Total seats.</summary>
    public int? Total { get; init; }
}
