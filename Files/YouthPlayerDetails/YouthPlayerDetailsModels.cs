using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;

/// <summary>youthplayerdetails: one youth player.</summary>
public sealed record YouthPlayerDetailsData
{
    /// <summary>The youth player.</summary>
    public required YouthPlayerDetailsPlayer YouthPlayer { get; init; }
}

/// <summary>A youth player.</summary>
public sealed record YouthPlayerDetailsPlayer
{
    /// <summary>Youth player ID.</summary>
    public required long YouthPlayerId { get; init; }

    /// <summary>First name.</summary>
    public required string FirstName { get; init; }

    /// <summary>Nickname.</summary>
    public string? NickName { get; init; }

    /// <summary>Last name.</summary>
    public required string LastName { get; init; }

    /// <summary>Age in years.</summary>
    public int? Age { get; init; }

    /// <summary>Days since the last birthday.</summary>
    public int? AgeDays { get; init; }

    /// <summary>Gender ID (1 male, 2 female).</summary>
    public int? GenderId { get; init; }

    /// <summary>When the player joined the youth academy.</summary>
    public DateTime? ArrivalDate { get; init; }

    /// <summary>Days until the player can be promoted (negative when already possible).</summary>
    public int? CanBePromotedIn { get; init; }

    /// <summary>Shirt number (100 when none).</summary>
    public int? PlayerNumber { get; init; }

    /// <summary>The player's statement.</summary>
    public string? Statement { get; init; }

    /// <summary>The owner's notes (own players only).</summary>
    public string? OwnerNotes { get; init; }

    /// <summary>Player category set by the owner.</summary>
    public PlayerCategory? PlayerCategory { get; init; }

    /// <summary>Native country ID.</summary>
    public int? NativeCountryId { get; init; }

    /// <summary>Native country name.</summary>
    public string? NativeCountryName { get; init; }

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

    /// <summary>Youth team that owns the player.</summary>
    public YouthPlayerDetailsOwningTeam? OwningYouthTeam { get; init; }

    /// <summary>Skills, or null when not provided.</summary>
    public YouthPlayerDetailsSkills? Skills { get; init; }

    /// <summary>Scout call (with <c>showScoutCall</c>).</summary>
    public YouthPlayerDetailsScoutCall? ScoutCall { get; init; }

    /// <summary>Last youth match (with <c>showLastMatch</c>).</summary>
    public YouthPlayerDetailsLastMatch? LastMatch { get; init; }
}

/// <summary>The youth team that owns a player.</summary>
public sealed record YouthPlayerDetailsOwningTeam
{
    /// <summary>Youth team ID.</summary>
    public required long YouthTeamId { get; init; }

    /// <summary>Youth team name.</summary>
    public string? YouthTeamName { get; init; }

    /// <summary>Youth league ID of the youth team.</summary>
    public long? YouthTeamLeagueId { get; init; }

    /// <summary>Owner user ID.</summary>
    public long? UserId { get; init; }

    /// <summary>Senior team ID.</summary>
    public long? SeniorTeamId { get; init; }

    /// <summary>Senior team name.</summary>
    public string? SeniorTeamName { get; init; }
}

/// <summary>The skills of a youth player; a skill is null when its elements are missing.</summary>
public sealed record YouthPlayerDetailsSkills
{
    /// <summary>Keeper.</summary>
    public YouthPlayerDetailsSkill? Keeper { get; init; }

    /// <summary>Defending.</summary>
    public YouthPlayerDetailsSkill? Defender { get; init; }

    /// <summary>Playmaking.</summary>
    public YouthPlayerDetailsSkill? Playmaker { get; init; }

    /// <summary>Winger.</summary>
    public YouthPlayerDetailsSkill? Winger { get; init; }

    /// <summary>Passing.</summary>
    public YouthPlayerDetailsSkill? Passing { get; init; }

    /// <summary>Scoring.</summary>
    public YouthPlayerDetailsSkill? Scorer { get; init; }

    /// <summary>Set pieces.</summary>
    public YouthPlayerDetailsSkill? SetPieces { get; init; }
}

/// <summary>
/// One youth skill: the current level and the potential (max), each known only when available.
/// </summary>
public sealed record YouthPlayerDetailsSkill
{
    /// <summary>Current level, or null when unknown.</summary>
    public int? Value { get; init; }

    /// <summary>Whether the current level is known.</summary>
    public bool IsAvailable { get; init; }

    /// <summary>Whether the current level has reached the max.</summary>
    public bool IsMaxReached { get; init; }

    /// <summary>Whether the current level may be unlocked.</summary>
    public bool MayUnlock { get; init; }

    /// <summary>Maximum (potential) level, or null when unknown.</summary>
    public int? Max { get; init; }

    /// <summary>Whether the max is known.</summary>
    public bool IsMaxAvailable { get; init; }

    /// <summary>Whether the max may be unlocked.</summary>
    public bool MayUnlockMax { get; init; }
}

/// <summary>The scout call: who found the player and what the scout said.</summary>
public sealed record YouthPlayerDetailsScoutCall
{
    /// <summary>Scout ID.</summary>
    public long? ScoutId { get; init; }

    /// <summary>Scout name.</summary>
    public string? ScoutName { get; init; }

    /// <summary>Region where the scout was searching.</summary>
    public int? ScoutingRegionId { get; init; }

    /// <summary>The scout's comments.</summary>
    public required IReadOnlyList<YouthPlayerDetailsScoutComment> Comments { get; init; }
}

/// <summary>A scout comment.</summary>
/// <param name="CommentText">The text.</param>
/// <param name="CommentType">Comment type code.</param>
/// <param name="CommentSkillType">Skill type code the comment is about.</param>
/// <param name="CommentSkillLevel">Skill level mentioned.</param>
public sealed record YouthPlayerDetailsScoutComment(string? CommentText, int? CommentType, int? CommentSkillType, int? CommentSkillLevel);

/// <summary>The player's last youth match.</summary>
/// <param name="Date">Match date.</param>
/// <param name="YouthMatchId">Youth match ID.</param>
/// <param name="PositionCode">Position code (role ID).</param>
/// <param name="PlayedMinutes">Minutes played.</param>
/// <param name="Rating">Rating in stars.</param>
public sealed record YouthPlayerDetailsLastMatch(DateTime? Date, long? YouthMatchId, int? PositionCode, int? PlayedMinutes, decimal? Rating);
