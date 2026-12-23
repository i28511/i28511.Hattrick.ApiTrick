namespace i28511.Hattrick.ApiTrick.Files.Club;

/// <summary>club: staff levels and youth squad of a team.</summary>
public sealed record ClubData
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Levels of the club's specialists.</summary>
    public ClubStaff? Staff { get; init; }

    /// <summary>The youth squad (old youth system).</summary>
    public ClubYouthSquad? YouthSquad { get; init; }
}

/// <summary>Sum of the levels of each kind of specialist.</summary>
public sealed record ClubStaff
{
    /// <summary>Assistant trainer levels.</summary>
    public int? AssistantTrainerLevels { get; init; }

    /// <summary>Financial director levels.</summary>
    public int? FinancialDirectorLevels { get; init; }

    /// <summary>Form coach levels.</summary>
    public int? FormCoachLevels { get; init; }

    /// <summary>Medic levels.</summary>
    public int? MedicLevels { get; init; }

    /// <summary>Spokesperson levels.</summary>
    public int? SpokespersonLevels { get; init; }

    /// <summary>Sport psychologist levels.</summary>
    public int? SportPsychologistLevels { get; init; }

    /// <summary>Tactical assistant levels.</summary>
    public int? TacticalAssistantLevels { get; init; }
}

/// <summary>Youth squad of the old youth system.</summary>
public sealed record ClubYouthSquad
{
    /// <summary>Weekly investment, in the user's currency.</summary>
    public decimal? Investment { get; init; }

    /// <summary>Whether a youth player was promoted this season.</summary>
    public bool? HasPromoted { get; init; }

    /// <summary>Youth squad level.</summary>
    public int? YouthLevel { get; init; }
}
