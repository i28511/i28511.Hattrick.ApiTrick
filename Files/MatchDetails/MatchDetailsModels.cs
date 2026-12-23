using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Files.MatchDetails;

/// <summary>matchdetails: the details, ratings and events of a match.</summary>
public sealed record MatchDetailsData
{
    /// <summary>Supporter tier of the user (decides how much detail is shown).</summary>
    public string? UserSupporterTier { get; init; }

    /// <summary>The system the match belongs to.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The match.</summary>
    public required MatchDetailsMatch Match { get; init; }
}

/// <summary>The match.</summary>
public sealed record MatchDetailsMatch
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>Match type.</summary>
    public MatchType? MatchType { get; init; }

    /// <summary>Context of the match: the series, cup or tournament ID (0 when none).</summary>
    public long? MatchContextId { get; init; }

    /// <summary>Special rules of the match.</summary>
    public MatchRuleType? MatchRule { get; init; }

    /// <summary>Cup level, for cup matches.</summary>
    public CupLevel? CupLevel { get; init; }

    /// <summary>Cup level index, for challenger cups.</summary>
    public CupLevelIndex? CupLevelIndex { get; init; }

    /// <summary>Kick-off (Hattrick time).</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>When the match finished; null while it is not finished.</summary>
    public DateTime? FinishedDate { get; init; }

    /// <summary>Added time, in minutes.</summary>
    public int? AddedMinutes { get; init; }

    /// <summary>Home team.</summary>
    public required MatchDetailsTeam HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public required MatchDetailsTeam AwayTeam { get; init; }

    /// <summary>The arena, weather and attendance.</summary>
    public MatchDetailsArena? Arena { get; init; }

    /// <summary>The referee and assistants.</summary>
    public MatchDetailsOfficials? MatchOfficials { get; init; }

    /// <summary>Goals, in order.</summary>
    public required IReadOnlyList<MatchDetailsGoal> Scorers { get; init; }

    /// <summary>Cards.</summary>
    public required IReadOnlyList<MatchDetailsBooking> Bookings { get; init; }

    /// <summary>Injuries.</summary>
    public required IReadOnlyList<MatchDetailsInjury> Injuries { get; init; }

    /// <summary>Home possession in the first half (%).</summary>
    public int? PossessionFirstHalfHome { get; init; }

    /// <summary>Away possession in the first half (%).</summary>
    public int? PossessionFirstHalfAway { get; init; }

    /// <summary>Home possession in the second half (%).</summary>
    public int? PossessionSecondHalfHome { get; init; }

    /// <summary>Away possession in the second half (%).</summary>
    public int? PossessionSecondHalfAway { get; init; }

    /// <summary>Match events (only when requested with <c>matchEvents=true</c>).</summary>
    public required IReadOnlyList<MatchDetailsEvent> Events { get; init; }
}

/// <summary>A team in the match, with its ratings and chances.</summary>
public sealed record MatchDetailsTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>URL of the team's kit image (protocol-relative).</summary>
    public string? DressUri { get; init; }

    /// <summary>Formation (for example 5-2-3).</summary>
    public string? Formation { get; init; }

    /// <summary>Goals scored.</summary>
    public int? Goals { get; init; }

    /// <summary>Tactic.</summary>
    public MatchTacticType? TacticType { get; init; }

    /// <summary>Tactic skill level.</summary>
    public int? TacticSkill { get; init; }

    /// <summary>Midfield rating.</summary>
    public int? RatingMidfield { get; init; }

    /// <summary>Right defence rating.</summary>
    public int? RatingRightDef { get; init; }

    /// <summary>Central defence rating.</summary>
    public int? RatingMidDef { get; init; }

    /// <summary>Left defence rating.</summary>
    public int? RatingLeftDef { get; init; }

    /// <summary>Right attack rating.</summary>
    public int? RatingRightAtt { get; init; }

    /// <summary>Central attack rating.</summary>
    public int? RatingMidAtt { get; init; }

    /// <summary>Left attack rating.</summary>
    public int? RatingLeftAtt { get; init; }

    /// <summary>Indirect set pieces defence rating.</summary>
    public int? RatingIndirectSetPiecesDef { get; init; }

    /// <summary>Indirect set pieces attack rating.</summary>
    public int? RatingIndirectSetPiecesAtt { get; init; }

    /// <summary>Team attitude (shown only for the user's own team).</summary>
    public MatchTeamAttitude? TeamAttitude { get; init; }

    /// <summary>Chances on the left.</summary>
    public int? NrOfChancesLeft { get; init; }

    /// <summary>Chances in the centre.</summary>
    public int? NrOfChancesCenter { get; init; }

    /// <summary>Chances on the right.</summary>
    public int? NrOfChancesRight { get; init; }

    /// <summary>Chances from special events.</summary>
    public int? NrOfChancesSpecialEvents { get; init; }

    /// <summary>Other chances.</summary>
    public int? NrOfChancesOther { get; init; }

    /// <summary>Whether the team has a replay of the match.</summary>
    public bool? HasReplay { get; init; }

    /// <summary>Number of replays.</summary>
    public int? NrOfReplays { get; init; }
}

/// <summary>The arena, weather and attendance.</summary>
public sealed record MatchDetailsArena
{
    /// <summary>Arena ID.</summary>
    public required long ArenaId { get; init; }

    /// <summary>Arena name.</summary>
    public string? ArenaName { get; init; }

    /// <summary>Weather.</summary>
    public MatchDetailsWeather? Weather { get; init; }

    /// <summary>Total spectators.</summary>
    public int? SoldTotal { get; init; }

    /// <summary>Terrace spectators.</summary>
    public int? SoldTerraces { get; init; }

    /// <summary>Basic seat spectators.</summary>
    public int? SoldBasic { get; init; }

    /// <summary>Spectators under the roof.</summary>
    public int? SoldRoof { get; init; }

    /// <summary>VIP box spectators.</summary>
    public int? SoldVip { get; init; }
}

/// <summary>The referee and the assistants.</summary>
/// <param name="Referee">The referee.</param>
/// <param name="Assistant1">The first assistant referee.</param>
/// <param name="Assistant2">The second assistant referee.</param>
public sealed record MatchDetailsOfficials(MatchDetailsReferee? Referee, MatchDetailsReferee? Assistant1, MatchDetailsReferee? Assistant2);

/// <summary>A match official.</summary>
public sealed record MatchDetailsReferee
{
    /// <summary>Official's ID (a player ID).</summary>
    public required long RefereeId { get; init; }

    /// <summary>Name.</summary>
    public string? RefereeName { get; init; }

    /// <summary>Country ID.</summary>
    public int? CountryId { get; init; }

    /// <summary>Country name.</summary>
    public string? CountryName { get; init; }

    /// <summary>Team ID of the official.</summary>
    public long? TeamId { get; init; }

    /// <summary>Team name of the official.</summary>
    public string? TeamName { get; init; }
}

/// <summary>A goal.</summary>
public sealed record MatchDetailsGoal
{
    /// <summary>Position in the list.</summary>
    public int? Index { get; init; }

    /// <summary>Scorer's player ID.</summary>
    public required long ScorerPlayerId { get; init; }

    /// <summary>Scorer's name.</summary>
    public string? ScorerPlayerName { get; init; }

    /// <summary>Scoring team ID.</summary>
    public long? ScorerTeamId { get; init; }

    /// <summary>Home goals after this goal.</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals after this goal.</summary>
    public int? AwayGoals { get; init; }

    /// <summary>Minute.</summary>
    public int? Minute { get; init; }

    /// <summary>Part of the match.</summary>
    public MatchPart? MatchPart { get; init; }
}

/// <summary>A card.</summary>
public sealed record MatchDetailsBooking
{
    /// <summary>Position in the list.</summary>
    public int? Index { get; init; }

    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>Player name.</summary>
    public string? PlayerName { get; init; }

    /// <summary>Team ID.</summary>
    public long? TeamId { get; init; }

    /// <summary>Card type.</summary>
    public MatchDetailsBookingType? BookingType { get; init; }

    /// <summary>Minute.</summary>
    public int? Minute { get; init; }

    /// <summary>Part of the match.</summary>
    public MatchPart? MatchPart { get; init; }
}

/// <summary>An injury.</summary>
public sealed record MatchDetailsInjury
{
    /// <summary>Position in the list.</summary>
    public int? Index { get; init; }

    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>Player name.</summary>
    public string? PlayerName { get; init; }

    /// <summary>Team ID.</summary>
    public long? TeamId { get; init; }

    /// <summary>Injury type.</summary>
    public MatchDetailsInjuryType? InjuryType { get; init; }

    /// <summary>Minute.</summary>
    public int? Minute { get; init; }

    /// <summary>Part of the match.</summary>
    public MatchPart? MatchPart { get; init; }
}

/// <summary>A match event.</summary>
public sealed record MatchDetailsEvent
{
    /// <summary>Position in the list.</summary>
    public int? Index { get; init; }

    /// <summary>Minute.</summary>
    public int? Minute { get; init; }

    /// <summary>Subject player ID (0 when none; some events use it for other values).</summary>
    public long? SubjectPlayerId { get; init; }

    /// <summary>Subject team ID (0 when none).</summary>
    public long? SubjectTeamId { get; init; }

    /// <summary>Object player ID (0 when none; some events use it for other values).</summary>
    public long? ObjectPlayerId { get; init; }

    /// <summary>Part of the match.</summary>
    public MatchPart? MatchPart { get; init; }

    /// <summary>Event type ID (see the CHPP match event list).</summary>
    public required int EventTypeId { get; init; }

    /// <summary>Variation of the event text.</summary>
    public int? EventVariation { get; init; }

    /// <summary>Event text (HTML with links to players and teams).</summary>
    public string? EventText { get; init; }
}
