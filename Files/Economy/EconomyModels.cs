using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.Economy;

/// <summary>economy: finances of a team. Money values are in the user's currency.</summary>
public sealed record EconomyData
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Current cash.</summary>
    public decimal? Cash { get; init; }

    /// <summary>Expected cash after the next economic update.</summary>
    public decimal? ExpectedCash { get; init; }

    /// <summary>Sponsors' mood (null when not available).</summary>
    public int? SponsorsPopularity { get; init; }

    /// <summary>Supporters' mood (null when not available).</summary>
    public SupportersPopularity? SupportersPopularity { get; init; }

    /// <summary>Number of fan club members.</summary>
    public int? FanClubSize { get; init; }

    /// <summary>Income and costs of the current week so far.</summary>
    public required EconomyWeek CurrentWeek { get; init; }

    /// <summary>Income and costs of the last week.</summary>
    public required EconomyWeek LastWeek { get; init; }
}

/// <summary>Income and costs of one week.</summary>
public sealed record EconomyWeek
{
    /// <summary>Income from spectators.</summary>
    public decimal? IncomeSpectators { get; init; }

    /// <summary>Income from sponsors.</summary>
    public decimal? IncomeSponsors { get; init; }

    /// <summary>Sponsor bonuses.</summary>
    public decimal? IncomeSponsorBonuses { get; init; }

    /// <summary>Financial income (interest).</summary>
    public decimal? IncomeFinancial { get; init; }

    /// <summary>Income from sold players.</summary>
    public decimal? IncomeSoldPlayers { get; init; }

    /// <summary>Commission from players sold by former clubs.</summary>
    public decimal? IncomeSoldPlayersCommission { get; init; }

    /// <summary>Temporary (other) income.</summary>
    public decimal? IncomeTemporary { get; init; }

    /// <summary>Total income.</summary>
    public decimal? IncomeSum { get; init; }

    /// <summary>Arena maintenance costs.</summary>
    public decimal? CostsArena { get; init; }

    /// <summary>Player wages.</summary>
    public decimal? CostsPlayers { get; init; }

    /// <summary>Financial costs (interest).</summary>
    public decimal? CostsFinancial { get; init; }

    /// <summary>Staff costs.</summary>
    public decimal? CostsStaff { get; init; }

    /// <summary>Costs of bought players.</summary>
    public decimal? CostsBoughtPlayers { get; init; }

    /// <summary>Arena building costs.</summary>
    public decimal? CostsArenaBuilding { get; init; }

    /// <summary>Temporary (other) costs.</summary>
    public decimal? CostsTemporary { get; init; }

    /// <summary>Youth academy costs.</summary>
    public decimal? CostsYouth { get; init; }

    /// <summary>Total costs.</summary>
    public decimal? CostsSum { get; init; }

    /// <summary>Result of the week (income minus costs).</summary>
    public decimal? WeeksTotal { get; init; }
}
