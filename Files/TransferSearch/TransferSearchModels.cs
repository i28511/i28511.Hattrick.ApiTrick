using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.TransferSearch;

/// <summary>transfersearch: players on the transfer market matching the search.</summary>
public sealed record TransferSearchData
{
    /// <summary>Total number of results (-1 when CHPP does not count them).</summary>
    public int? ItemCount { get; init; }

    /// <summary>Results per page.</summary>
    public int? PageSize { get; init; }

    /// <summary>Current page, starting at 0.</summary>
    public int? PageIndex { get; init; }

    /// <summary>The results on this page.</summary>
    public required IReadOnlyList<TransferSearchResult> Results { get; init; }
}

/// <summary>A player on the transfer market.</summary>
public sealed record TransferSearchResult
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>First name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Nickname.</summary>
    public string? NickName { get; init; }

    /// <summary>Last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Native country ID.</summary>
    public int? NativeCountryId { get; init; }

    /// <summary>Asking price, in the user's currency.</summary>
    public decimal? AskingPrice { get; init; }

    /// <summary>Deadline of the auction.</summary>
    public DateTime? Deadline { get; init; }

    /// <summary>Highest bid so far (0 = none).</summary>
    public decimal? HighestBid { get; init; }

    /// <summary>The team with the highest bid; null when there is no bid.</summary>
    public TransferSearchTeam? BidderTeam { get; init; }

    /// <summary>Player details.</summary>
    public TransferSearchDetails? Details { get; init; }
}

/// <summary>Details of a player on the transfer market.</summary>
public sealed record TransferSearchDetails
{
    /// <summary>Age in years.</summary>
    public int? Age { get; init; }

    /// <summary>Days since the last birthday.</summary>
    public int? AgeDays { get; init; }

    /// <summary>Weekly salary, in the user's currency.</summary>
    public decimal? Salary { get; init; }

    /// <summary>Total skill index.</summary>
    public int? Tsi { get; init; }

    /// <summary>Form level.</summary>
    public int? PlayerForm { get; init; }

    /// <summary>Experience level.</summary>
    public int? Experience { get; init; }

    /// <summary>Leadership level.</summary>
    public int? Leadership { get; init; }

    /// <summary>Specialty.</summary>
    public SpecialtyType? Specialty { get; init; }

    /// <summary>Cards, when sent.</summary>
    public int? Cards { get; init; }

    /// <summary>
    /// Injury: 0 = bruised, a positive number = weeks out. Null when the player is not injured (CHPP sends -1)
    /// or when the element is missing.
    /// </summary>
    public int? InjuryLevel { get; init; }

    /// <summary>Stamina level.</summary>
    public int? StaminaSkill { get; init; }

    /// <summary>Keeper level.</summary>
    public int? KeeperSkill { get; init; }

    /// <summary>Playmaking level.</summary>
    public int? PlaymakerSkill { get; init; }

    /// <summary>Scoring level.</summary>
    public int? ScorerSkill { get; init; }

    /// <summary>Passing level.</summary>
    public int? PassingSkill { get; init; }

    /// <summary>Winger level.</summary>
    public int? WingerSkill { get; init; }

    /// <summary>Defending level.</summary>
    public int? DefenderSkill { get; init; }

    /// <summary>Set pieces level.</summary>
    public int? SetPiecesSkill { get; init; }

    /// <summary>The selling team.</summary>
    public TransferSearchSellerTeam? SellerTeam { get; init; }
}

/// <summary>A team (ID and name).</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
public sealed record TransferSearchTeam(long TeamId, string? TeamName);

/// <summary>The team selling a player.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
/// <param name="LeagueId">League (country) ID of the team.</param>
public sealed record TransferSearchSellerTeam(long TeamId, string? TeamName, int? LeagueId);
