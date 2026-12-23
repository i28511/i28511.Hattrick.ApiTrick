namespace i28511.Hattrick.ApiTrick.Files.TransfersTeam;

/// <summary>transfersteam: the transfer history of a team.</summary>
public sealed record TransfersTeamData
{
    /// <summary>The team.</summary>
    public required TransfersTeamTeam Team { get; init; }

    /// <summary>Totals of the team's transfers.</summary>
    public TransfersTeamStats? Stats { get; init; }

    /// <summary>Current page (starting at 1).</summary>
    public int? PageIndex { get; init; }

    /// <summary>Number of pages.</summary>
    public int? Pages { get; init; }

    /// <summary>Date of the oldest transfer on the page.</summary>
    public DateTime? StartDate { get; init; }

    /// <summary>Date of the most recent transfer on the page.</summary>
    public DateTime? EndDate { get; init; }

    /// <summary>The transfers on this page, most recent first.</summary>
    public required IReadOnlyList<TransfersTeamTransfer> Transfers { get; init; }
}

/// <summary>The team whose transfers are listed.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
/// <param name="ActivatedDate">When the current owner took over the team.</param>
public sealed record TransfersTeamTeam(long TeamId, string? TeamName, DateTime? ActivatedDate);

/// <summary>Totals of a team's transfers.</summary>
public sealed record TransfersTeamStats
{
    /// <summary>Total spent on buys.</summary>
    public decimal? TotalSumOfBuys { get; init; }

    /// <summary>Total earned on sales.</summary>
    public decimal? TotalSumOfSales { get; init; }

    /// <summary>Number of buys.</summary>
    public int? NumberOfBuys { get; init; }

    /// <summary>Number of sales.</summary>
    public int? NumberOfSales { get; init; }
}

/// <summary>A transfer of the team.</summary>
public sealed record TransfersTeamTransfer
{
    /// <summary>Transfer ID.</summary>
    public required long TransferId { get; init; }

    /// <summary>When the transfer happened.</summary>
    public DateTime? Deadline { get; init; }

    /// <summary>Transfer type as CHPP sends it: <c>S</c> (sale) or <c>B</c> (buy).</summary>
    public string? TransferType { get; init; }

    /// <summary>Price, in the user's currency.</summary>
    public decimal? Price { get; init; }

    /// <summary>The player transferred.</summary>
    public TransfersTeamPlayer? Player { get; init; }

    /// <summary>The buying team.</summary>
    public TransfersTeamOtherTeam? Buyer { get; init; }

    /// <summary>The selling team.</summary>
    public TransfersTeamOtherTeam? Seller { get; init; }
}

/// <summary>A player in a transfer.</summary>
/// <param name="PlayerId">Player ID.</param>
/// <param name="PlayerName">Player name.</param>
/// <param name="Tsi">TSI at the time of the transfer.</param>
public sealed record TransfersTeamPlayer(long PlayerId, string? PlayerName, int? Tsi);

/// <summary>A team in a transfer.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
public sealed record TransfersTeamOtherTeam(long TeamId, string? TeamName);
