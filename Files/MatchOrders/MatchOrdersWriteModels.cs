using System.Text.Json;
using System.Text.Json.Serialization;

namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>
/// A lineup to send with <c>setmatchorder</c> or <c>predictratings</c>. It is serialized to the JSON CHPP
/// expects in the <c>lineup</c> form parameter (<see cref="ToJson"/>).
/// </summary>
public sealed record MatchOrdersLineupInput
{
    /// <summary>
    /// The 14 field positions in role order (100 keeper, 101 right back, 102 right central defender,
    /// 103 middle central defender, 104 left central defender, 105 left back, 106 right winger, 107 right
    /// inner midfield, 108 central inner midfield, 109 left inner midfield, 110 left winger, 111 right
    /// forward, 112 central forward, 113 left forward). Use player ID 0 for an empty position.
    /// </summary>
    public required IReadOnlyList<MatchOrdersPositionInput> Positions { get; init; }

    /// <summary>
    /// The bench in CHPP order (keeper, central defender, wing back, inner midfield, forward, winger,
    /// extra; then the same seven again for the second substitutes). Player ID 0 leaves the place empty.
    /// </summary>
    public IReadOnlyList<MatchOrdersPositionInput> Bench { get; init; } = [];

    /// <summary>Penalty takers, in order (up to 11).</summary>
    public IReadOnlyList<MatchOrdersPositionInput> Kickers { get; init; } = [];

    /// <summary>Captain's player ID (0 = none).</summary>
    public long CaptainPlayerId { get; init; }

    /// <summary>Set pieces taker's player ID (0 = none).</summary>
    public long SetPiecesPlayerId { get; init; }

    /// <summary>Team attitude (speech level): -1 play it cool, 0 normal, 1 match of the season.</summary>
    public int Attitude { get; init; }

    /// <summary>Tactic: 0 normal, 1 pressing, 2 counter-attacks, 3 attack in the middle, 4 attack on wings, 7 play creatively, 8 long shots.</summary>
    public int Tactic { get; init; }

    /// <summary>Coach modifier (style of play), -10 (defensive) to 10 (offensive); 0 neutral.</summary>
    public int CoachModifier { get; init; }

    /// <summary>Substitutions, behaviour changes and position swaps.</summary>
    public IReadOnlyList<MatchOrdersSubstitutionInput> Substitutions { get; init; } = [];

    /// <summary>The JSON CHPP expects in the <c>lineup</c> form parameter.</summary>
    public string ToJson() => JsonSerializer.Serialize(new LineupJson
    {
        Positions = Positions.Select(PositionJson.From).ToList(),
        Bench = Bench.Select(PositionJson.From).ToList(),
        Kickers = Kickers.Select(PositionJson.From).ToList(),
        Captain = CaptainPlayerId,
        SetPieces = SetPiecesPlayerId,
        Settings = new SettingsJson { SpeechLevel = Attitude, Tactic = Tactic, CoachModifier = CoachModifier },
        Substitutions = Substitutions.Select(SubstitutionJson.From).ToList()
    });

    private sealed class LineupJson
    {
        [JsonPropertyName("positions")] public required List<PositionJson> Positions { get; init; }
        [JsonPropertyName("bench")] public required List<PositionJson> Bench { get; init; }
        [JsonPropertyName("kickers")] public required List<PositionJson> Kickers { get; init; }
        [JsonPropertyName("captain")] public long Captain { get; init; }
        [JsonPropertyName("setPieces")] public long SetPieces { get; init; }
        [JsonPropertyName("settings")] public required SettingsJson Settings { get; init; }
        [JsonPropertyName("substitutions")] public required List<SubstitutionJson> Substitutions { get; init; }
    }

    private sealed class PositionJson
    {
        [JsonPropertyName("id")] public long Id { get; init; }
        [JsonPropertyName("behaviour")] public int Behaviour { get; init; }

        public static PositionJson From(MatchOrdersPositionInput p) => new() { Id = p.PlayerId, Behaviour = p.Behaviour };
    }

    private sealed class SettingsJson
    {
        [JsonPropertyName("speechLevel")] public int SpeechLevel { get; init; }
        [JsonPropertyName("tactic")] public int Tactic { get; init; }
        [JsonPropertyName("coachModifier")] public int CoachModifier { get; init; }

        // Required by Hattrick even though it is always empty.
        [JsonPropertyName("newLineup")] public string NewLineup { get; init; } = "";
    }

    private sealed class SubstitutionJson
    {
        [JsonPropertyName("playerin")] public long PlayerIn { get; init; }
        [JsonPropertyName("playerout")] public long PlayerOut { get; init; }
        [JsonPropertyName("orderType")] public int OrderType { get; init; }
        [JsonPropertyName("min")] public int Minute { get; init; }
        [JsonPropertyName("pos")] public int Position { get; init; }
        [JsonPropertyName("beh")] public int Behaviour { get; init; }
        [JsonPropertyName("card")] public int RedCard { get; init; }
        [JsonPropertyName("standing")] public int Standing { get; init; }

        public static SubstitutionJson From(MatchOrdersSubstitutionInput s) => new()
        {
            PlayerIn = s.PlayerInId,
            PlayerOut = s.PlayerOutId,
            OrderType = s.OrderType,
            Minute = s.Minute,
            Position = s.Position,
            Behaviour = s.Behaviour,
            RedCard = s.RedCardCriteria,
            Standing = s.GoalDiffCriteria
        };
    }
}

/// <summary>A player in a position of <see cref="MatchOrdersLineupInput"/>.</summary>
/// <param name="PlayerId">Player ID, or 0 for an empty position.</param>
/// <param name="Behaviour">Individual order: 0 normal, 1 offensive, 2 defensive, 3 towards middle, 4 towards wing.</param>
public sealed record MatchOrdersPositionInput(long PlayerId, int Behaviour = 0);

/// <summary>A substitution or order of <see cref="MatchOrdersLineupInput"/>.</summary>
/// <param name="PlayerOutId">The player the order is about (who leaves, for a substitution).</param>
/// <param name="PlayerInId">The other player (who enters, or swaps), or 0.</param>
/// <param name="OrderType">1 substitution, 2 behaviour change, 3 position swap.</param>
/// <param name="Minute">Minute from which the order applies.</param>
/// <param name="Position">New position, 0 to 13 (role minus 100), or -1 to keep it.</param>
/// <param name="Behaviour">New behaviour, or -1 to keep it.</param>
/// <param name="RedCardCriteria">Red card condition (0 ignore).</param>
/// <param name="GoalDiffCriteria">Goal difference condition (-1 any standing).</param>
public sealed record MatchOrdersSubstitutionInput(
    long PlayerOutId,
    long PlayerInId,
    int OrderType,
    int Minute,
    int Position = -1,
    int Behaviour = -1,
    int RedCardCriteria = 0,
    int GoalDiffCriteria = -1);

/// <summary>Result of <c>setmatchorder</c>.</summary>
public sealed record MatchOrdersSetResult
{
    /// <summary>The match.</summary>
    public long? MatchId { get; init; }

    /// <summary>Whether Hattrick accepted and saved the orders.</summary>
    public bool? OrdersSet { get; init; }

    /// <summary>Hattrick's explanation when the orders were not saved.</summary>
    public string? Reason { get; init; }
}

/// <summary>Result of <c>predictratings</c>: the ratings the lineup would get.</summary>
public sealed record MatchOrdersRatingsPrediction
{
    /// <summary>The match.</summary>
    public long? MatchId { get; init; }

    /// <summary>Tactic type.</summary>
    public int? TacticType { get; init; }

    /// <summary>Tactic skill.</summary>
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
}
