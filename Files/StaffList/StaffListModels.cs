using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.StaffList;

/// <summary>stafflist: a team's trainer and staff. Money values are in the user's currency.</summary>
public sealed record StaffListData
{
    /// <summary>The trainer, or null.</summary>
    public StaffListTrainer? Trainer { get; init; }

    /// <summary>The staff members.</summary>
    public required IReadOnlyList<StaffListMember> Staff { get; init; }

    /// <summary>Total number of staff members (trainer included).</summary>
    public int? TotalStaffMembers { get; init; }

    /// <summary>Total weekly cost.</summary>
    public decimal? TotalCost { get; init; }
}

/// <summary>The trainer.</summary>
public sealed record StaffListTrainer
{
    /// <summary>Trainer ID (a player ID).</summary>
    public required long TrainerId { get; init; }

    /// <summary>Name.</summary>
    public string? Name { get; init; }

    /// <summary>Age in years.</summary>
    public int? Age { get; init; }

    /// <summary>Days since the last birthday.</summary>
    public int? AgeDays { get; init; }

    /// <summary>When the contract started.</summary>
    public DateTime? ContractDate { get; init; }

    /// <summary>Weekly cost.</summary>
    public decimal? Cost { get; init; }

    /// <summary>Country ID.</summary>
    public int? CountryId { get; init; }

    /// <summary>Trainer type.</summary>
    public StaffListTrainerType? TrainerType { get; init; }

    /// <summary>Leadership.</summary>
    public SkillLevel? Leadership { get; init; }

    /// <summary>Trainer skill level (1 to 5).</summary>
    public int? TrainerSkillLevel { get; init; }

    /// <summary>Trainer status code.</summary>
    public int? TrainerStatus { get; init; }
}

/// <summary>A staff member.</summary>
public sealed record StaffListMember
{
    /// <summary>Staff ID.</summary>
    public required long StaffId { get; init; }

    /// <summary>Name.</summary>
    public string? Name { get; init; }

    /// <summary>Kind of specialist.</summary>
    public StaffType? StaffType { get; init; }

    /// <summary>Level (1 to 5).</summary>
    public int? StaffLevel { get; init; }

    /// <summary>When the member was hired.</summary>
    public DateTime? HiredDate { get; init; }

    /// <summary>Weekly cost.</summary>
    public decimal? Cost { get; init; }

    /// <summary>The Hall of Fame player this member was, or null (CHPP sends 0 for none).</summary>
    public long? HofPlayerId { get; init; }

    /// <summary>When the contract expires.</summary>
    public DateTime? ContractExpires { get; init; }
}

/// <summary>Trainer types. Codes not listed are kept as numbers.</summary>
public enum StaffListTrainerType
{
    /// <summary>Defensive.</summary>
    Defensive = 0,

    /// <summary>Offensive.</summary>
    Offensive = 1,

    /// <summary>Balanced.</summary>
    Balanced = 2
}
