namespace i28511.Hattrick.ApiTrick.Files.CurrentBids;

/// <summary>currentbids: transfers the team is bidding on or tracking. Money values are in the user's currency.</summary>
public sealed record CurrentBidsData
{
    /// <summary>Team ID.</summary>
    public long? TeamId { get; init; }

    /// <summary>The tracked transfers, grouped by tracking type.</summary>
    public required IReadOnlyList<CurrentBidsGroup> Groups { get; init; }
}

/// <summary>Transfers of one tracking type.</summary>
public sealed record CurrentBidsGroup
{
    /// <summary>Tracking type code (the <c>TrackingTypeID</c> attribute).</summary>
    public int? TrackingTypeId { get; init; }

    /// <summary>The transfers.</summary>
    public required IReadOnlyList<CurrentBidsItem> Items { get; init; }
}

/// <summary>A tracked transfer.</summary>
public sealed record CurrentBidsItem
{
    /// <summary>Transfer ID.</summary>
    public required long TransferId { get; init; }

    /// <summary>Player ID.</summary>
    public long? PlayerId { get; init; }

    /// <summary>Player name.</summary>
    public string? PlayerName { get; init; }

    /// <summary>The highest bid, or null when nobody has bid.</summary>
    public CurrentBidsBid? HighestBid { get; init; }

    /// <summary>Deadline of the transfer.</summary>
    public DateTime? Deadline { get; init; }
}

/// <summary>A bid.</summary>
public sealed record CurrentBidsBid
{
    /// <summary>Amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Bidding team ID.</summary>
    public long? TeamId { get; init; }

    /// <summary>Bidding team name.</summary>
    public string? TeamName { get; init; }
}
