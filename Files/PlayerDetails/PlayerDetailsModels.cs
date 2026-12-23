using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails;

/// <summary>playerdetails: the details of one player.</summary>
public sealed record PlayerDetailsData
{
    /// <summary>Whether the player's team is playing a match right now (some data is then hidden).</summary>
    public bool? IsPlayingMatch { get; init; }

    /// <summary>The player.</summary>
    public required PlayerDetailsPlayer Player { get; init; }
}

/// <summary>The details of a player. Skills and private data are null when CHPP hides them (other teams).</summary>
public sealed record PlayerDetailsPlayer
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>First name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Nickname.</summary>
    public string? NickName { get; init; }

    /// <summary>Last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Shirt number (100 = none).</summary>
    public int? PlayerNumber { get; init; }

    /// <summary>The category the owner gave the player.</summary>
    public PlayerCategory? PlayerCategory { get; init; }

    /// <summary>The owner's notes on the player.</summary>
    public string? OwnerNotes { get; init; }

    /// <summary>Age in years.</summary>
    public int? Age { get; init; }

    /// <summary>Days since the last birthday.</summary>
    public int? AgeDays { get; init; }

    /// <summary>Next birthday.</summary>
    public DateTime? NextBirthDay { get; init; }

    /// <summary>Gender (1 = male).</summary>
    public int? GenderId { get; init; }

    /// <summary>When the player arrived at the team.</summary>
    public DateTime? ArrivalDate { get; init; }

    /// <summary>Form level.</summary>
    public int? PlayerForm { get; init; }

    /// <summary>Cards (yellow card count; 3 = suspended).</summary>
    public int? Cards { get; init; }

    /// <summary>
    /// Injury: 0 = bruised, a positive number = weeks out. Null when the player is not injured (CHPP sends -1)
    /// or when the element is missing.
    /// </summary>
    public int? InjuryLevel { get; init; }

    /// <summary>The player's statement.</summary>
    public string? Statement { get; init; }

    /// <summary>The player's language.</summary>
    public string? PlayerLanguage { get; init; }

    /// <summary>The player's language ID.</summary>
    public int? PlayerLanguageId { get; init; }

    /// <summary>Coach data, when the player is a coach.</summary>
    public PlayerDetailsTrainerData? TrainerData { get; init; }

    /// <summary>The team that owns the player.</summary>
    public PlayerDetailsOwningTeam? OwningTeam { get; init; }

    /// <summary>Weekly salary, in the user's currency.</summary>
    public decimal? Salary { get; init; }

    /// <summary>Whether the player plays abroad (salary bonus).</summary>
    public bool? IsAbroad { get; init; }

    /// <summary>Agreeability.</summary>
    public PlayerAgreeability? Agreeability { get; init; }

    /// <summary>Aggressiveness.</summary>
    public PlayerAggressiveness? Aggressiveness { get; init; }

    /// <summary>Honesty.</summary>
    public PlayerHonesty? Honesty { get; init; }

    /// <summary>Experience level.</summary>
    public int? Experience { get; init; }

    /// <summary>Loyalty level.</summary>
    public int? Loyalty { get; init; }

    /// <summary>Whether the player gets the home-grown bonus.</summary>
    public bool? MotherClubBonus { get; init; }

    /// <summary>The club the player comes from.</summary>
    public PlayerDetailsTeam? MotherClub { get; init; }

    /// <summary>Leadership level.</summary>
    public int? Leadership { get; init; }

    /// <summary>Specialty.</summary>
    public SpecialtyType? Specialty { get; init; }

    /// <summary>Native country ID.</summary>
    public int? NativeCountryId { get; init; }

    /// <summary>Native league ID.</summary>
    public int? NativeLeagueId { get; init; }

    /// <summary>Native league name.</summary>
    public string? NativeLeagueName { get; init; }

    /// <summary>Total skill index.</summary>
    public int? Tsi { get; init; }

    /// <summary>Skills, when visible.</summary>
    public PlayerDetailsSkills? PlayerSkills { get; init; }

    /// <summary>Senior national team caps.</summary>
    public int? Caps { get; init; }

    /// <summary>U21 national team caps.</summary>
    public int? CapsU20 { get; init; }

    /// <summary>Career goals.</summary>
    public int? CareerGoals { get; init; }

    /// <summary>Career hat-tricks.</summary>
    public int? CareerHattricks { get; init; }

    /// <summary>League goals this season.</summary>
    public int? LeagueGoals { get; init; }

    /// <summary>Cup goals this season.</summary>
    public int? CupGoals { get; init; }

    /// <summary>Friendly goals this season.</summary>
    public int? FriendliesGoals { get; init; }

    /// <summary>Matches for the current team.</summary>
    public int? MatchesCurrentTeam { get; init; }

    /// <summary>Goals for the current team.</summary>
    public int? GoalsCurrentTeam { get; init; }

    /// <summary>Assists for the current team.</summary>
    public int? AssistsCurrentTeam { get; init; }

    /// <summary>Career assists.</summary>
    public int? CareerAssists { get; init; }

    /// <summary>Whether the player is on the transfer list.</summary>
    public bool? TransferListed { get; init; }

    /// <summary>Transfer details, when the player is on the transfer list.</summary>
    public PlayerDetailsTransferDetails? TransferDetails { get; init; }

    /// <summary>Average price of comparable players sold recently.</summary>
    public decimal? TransferCompareAverage { get; init; }

    /// <summary>When <see cref="TransferCompareAverage"/> was computed.</summary>
    public DateTime? TransferCompareAverageDate { get; init; }

    /// <summary>The last match played (with <c>includeMatchInfo</c>).</summary>
    public PlayerDetailsLastMatch? LastMatch { get; init; }

    /// <summary>Trophies won by the player.</summary>
    public required IReadOnlyList<PlayerDetailsTrophy> Trophies { get; init; }
}

/// <summary>Coach data of a player.</summary>
/// <param name="TrainerType">Coach type (0 = defensive, 1 = offensive, 2 = balanced).</param>
/// <param name="TrainerSkillLevel">Coach skill level.</param>
public sealed record PlayerDetailsTrainerData(int? TrainerType, int? TrainerSkillLevel);

/// <summary>The team that owns a player.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
/// <param name="LeagueId">League (country) ID of the team.</param>
public sealed record PlayerDetailsOwningTeam(long TeamId, string? TeamName, int? LeagueId);

/// <summary>A team (ID and name).</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
public sealed record PlayerDetailsTeam(long TeamId, string? TeamName);

/// <summary>Skill levels of a player; each is null when hidden.</summary>
public sealed record PlayerDetailsSkills
{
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
}

/// <summary>Transfer details of a player on the transfer list.</summary>
public sealed record PlayerDetailsTransferDetails
{
    /// <summary>Asking price.</summary>
    public decimal? AskingPrice { get; init; }

    /// <summary>Deadline of the auction.</summary>
    public DateTime? Deadline { get; init; }

    /// <summary>Highest bid so far.</summary>
    public decimal? HighestBid { get; init; }

    /// <summary>The team with the highest bid, if any.</summary>
    public PlayerDetailsTeam? BidderTeam { get; init; }
}

/// <summary>The last match a player played.</summary>
public sealed record PlayerDetailsLastMatch
{
    /// <summary>Match date.</summary>
    public DateTime? Date { get; init; }

    /// <summary>Match ID.</summary>
    public long? MatchId { get; init; }

    /// <summary>Position code in the lineup.</summary>
    public int? PositionCode { get; init; }

    /// <summary>Minutes played.</summary>
    public int? PlayedMinutes { get; init; }

    /// <summary>Rating in stars.</summary>
    public decimal? Rating { get; init; }

    /// <summary>Rating in stars at the end of the match.</summary>
    public decimal? RatingEndOfGame { get; init; }
}

/// <summary>A trophy won by a player.</summary>
public sealed record PlayerDetailsTrophy
{
    /// <summary>Trophy type.</summary>
    public int? TrophyTypeId { get; init; }

    /// <summary>Season it was won.</summary>
    public int? TrophySeason { get; init; }

    /// <summary>League level.</summary>
    public int? LeagueLevel { get; init; }

    /// <summary>Series ID.</summary>
    public long? LeagueLevelUnitId { get; init; }

    /// <summary>Series name.</summary>
    public string? LeagueLevelUnitName { get; init; }

    /// <summary>When it was won.</summary>
    public DateTime? GainedDate { get; init; }

    /// <summary>Image URL.</summary>
    public string? ImageUrl { get; init; }

    /// <summary>Team that won it.</summary>
    public long? TeamId { get; init; }

    /// <summary>Name of the team that won it.</summary>
    public string? TeamName { get; init; }
}
