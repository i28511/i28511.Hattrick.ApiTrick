namespace i28511.Hattrick.ApiTrick.Files.TransfersPlayer;

/// <summary>transfersplayer: the transfer history of a player.</summary>
public sealed record TransfersPlayerData
{
    /// <summary>Date of the oldest transfer listed.</summary>
    public DateTime? StartDate { get; init; }

    /// <summary>Date of the most recent transfer listed.</summary>
    public DateTime? EndDate { get; init; }

    /// <summary>The player.</summary>
    public required TransfersPlayerPlayer Player { get; init; }

    /// <summary>The transfers, most recent first.</summary>
    public required IReadOnlyList<TransfersPlayerTransfer> Transfers { get; init; }
}

/// <summary>The player whose transfers are listed.</summary>
/// <param name="PlayerId">Player ID.</param>
/// <param name="PlayerName">Player name.</param>
/// <param name="TeamId">The player's current team.</param>
public sealed record TransfersPlayerPlayer(long PlayerId, string? PlayerName, long? TeamId);

/// <summary>A transfer of the player.</summary>
public sealed record TransfersPlayerTransfer
{
    /// <summary>Transfer ID.</summary>
    public required long TransferId { get; init; }

    /// <summary>When the transfer happened.</summary>
    public DateTime? Deadline { get; init; }

    /// <summary>The buying team.</summary>
    public TransfersPlayerTeam? Buyer { get; init; }

    /// <summary>The selling team.</summary>
    public TransfersPlayerTeam? Seller { get; init; }

    /// <summary>Price paid, in the user's currency.</summary>
    public decimal? Price { get; init; }

    /// <summary>The player's TSI at the time.</summary>
    public int? Tsi { get; init; }
}

/// <summary>A team in a transfer.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
public sealed record TransfersPlayerTeam(long TeamId, string? TeamName);
