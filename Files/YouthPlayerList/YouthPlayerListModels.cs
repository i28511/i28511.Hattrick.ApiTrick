using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;

namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>youthplayerlist: the players of the user's youth academy.</summary>
public sealed record YouthPlayerListData
{
    /// <summary>The youth players.</summary>
    public required IReadOnlyList<YouthPlayerListPlayer> Players { get; init; }
}

/// <summary>
/// A youth player. With <c>actionType=list</c> only the ID, the names and the gender are set; the other
/// properties come with <c>actionType=details</c>.
/// </summary>
public sealed record YouthPlayerListPlayer
{
    /// <summary>Youth player ID.</summary>
    public required long YouthPlayerId { get; init; }

    /// <summary>First name.</summary>
    public required string FirstName { get; init; }

    /// <summary>Nickname.</summary>
    public string? NickName { get; init; }

    /// <summary>Last name.</summary>
    public required string LastName { get; init; }

    /// <summary>Gender ID (1 male, 2 female).</summary>
    public int? GenderId { get; init; }

    /// <summary>Age in years.</summary>
    public int? Age { get; init; }

    /// <summary>Days since the last birthday.</summary>
    public int? AgeDays { get; init; }

    /// <summary>When the player joined the youth academy.</summary>
    public DateTime? ArrivalDate { get; init; }

    /// <summary>Days until the player can be promoted (negative when already possible).</summary>
    public int? CanBePromotedIn { get; init; }

    /// <summary>Shirt number (100 when none).</summary>
    public int? PlayerNumber { get; init; }

    /// <summary>The player's statement.</summary>
    public string? Statement { get; init; }

    /// <summary>The owner's notes.</summary>
    public string? OwnerNotes { get; init; }

    /// <summary>Player category set by the owner.</summary>
    public PlayerCategory? PlayerCategory { get; init; }

    /// <summary>Native country ID.</summary>
    public int? NativeCountryId { get; init; }

    /// <summary>Yellow cards (3 means suspended).</summary>
    public int? Cards { get; init; }

    /// <summary>Injury level in weeks; -1 when healthy, 0 when bruised.</summary>
    public int? InjuryLevel { get; init; }

    /// <summary>Specialty (None when not revealed).</summary>
    public SpecialtyType? Specialty { get; init; }

    /// <summary>Career goals.</summary>
    public int? CareerGoals { get; init; }

    /// <summary>Career hattricks.</summary>
    public int? CareerHattricks { get; init; }

    /// <summary>League goals this season.</summary>
    public int? LeagueGoals { get; init; }

    /// <summary>Friendly goals this season.</summary>
    public int? FriendlyGoals { get; init; }

    /// <summary>Skills (details only).</summary>
    public YouthPlayerDetailsSkills? Skills { get; init; }

    /// <summary>Scout call (details with <c>showScoutCall</c>).</summary>
    public YouthPlayerDetailsScoutCall? ScoutCall { get; init; }

    /// <summary>Last youth match (details with <c>showLastMatch</c>).</summary>
    public YouthPlayerDetailsLastMatch? LastMatch { get; init; }
}
