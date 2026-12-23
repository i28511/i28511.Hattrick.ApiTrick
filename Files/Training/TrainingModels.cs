using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.Training;

/// <summary>training: the training settings of a team.</summary>
public sealed record TrainingData
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Training intensity (percent).</summary>
    public int? TrainingLevel { get; init; }

    /// <summary>Training intensity set for the next training, when available.</summary>
    public int? NewTrainingLevel { get; init; }

    /// <summary>Training type.</summary>
    public TrainingType? TrainingType { get; init; }

    /// <summary>Share of the training spent on stamina (percent).</summary>
    public int? StaminaTrainingPart { get; init; }

    /// <summary>Training type at the last training.</summary>
    public TrainingType? LastTrainingTrainingType { get; init; }

    /// <summary>Training intensity at the last training (percent).</summary>
    public int? LastTrainingTrainingLevel { get; init; }

    /// <summary>Stamina share at the last training (percent).</summary>
    public int? LastTrainingStaminaTrainingPart { get; init; }

    /// <summary>The team's coach.</summary>
    public TrainingTrainer? Trainer { get; init; }

    /// <summary>Team spirit, when available.</summary>
    public TeamSpirit? Morale { get; init; }

    /// <summary>Self-confidence, when available.</summary>
    public SelfConfidence? SelfConfidence { get; init; }

    /// <summary>Experience with the 4-4-2 formation.</summary>
    public int? Experience442 { get; init; }

    /// <summary>Experience with the 4-3-3 formation.</summary>
    public int? Experience433 { get; init; }

    /// <summary>Experience with the 4-5-1 formation.</summary>
    public int? Experience451 { get; init; }

    /// <summary>Experience with the 3-5-2 formation.</summary>
    public int? Experience352 { get; init; }

    /// <summary>Experience with the 5-3-2 formation.</summary>
    public int? Experience532 { get; init; }

    /// <summary>Experience with the 3-4-3 formation.</summary>
    public int? Experience343 { get; init; }

    /// <summary>Experience with the 5-4-1 formation.</summary>
    public int? Experience541 { get; init; }

    /// <summary>Experience with the 5-2-3 formation.</summary>
    public int? Experience523 { get; init; }

    /// <summary>Experience with the 5-5-0 formation.</summary>
    public int? Experience550 { get; init; }

    /// <summary>Experience with the 2-5-3 formation.</summary>
    public int? Experience253 { get; init; }
}

/// <summary>The coach of a team.</summary>
/// <param name="TrainerId">Player ID of the coach.</param>
/// <param name="TrainerName">Name of the coach.</param>
/// <param name="ArrivalDate">When the coach arrived.</param>
public sealed record TrainingTrainer(long TrainerId, string? TrainerName, DateTime? ArrivalDate);
