using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Training.V2_3;

/// <summary>Parser for training 2.3.</summary>
public sealed class TrainingParser : ChppParser<TrainingData>
{
    /// <inheritdoc/>
    public override string FileName => "training";

    /// <inheritdoc/>
    public override string Version => "2.3";

    /// <inheritdoc/>
    protected override TrainingData Map(XElement root)
    {
        var team = root.Child("Team");
        return new TrainingData
        {
            TeamId = team.Long("TeamID"),
            TeamName = team.OptStr("TeamName"),
            TrainingLevel = team.OptInt("TrainingLevel"),
            NewTrainingLevel = Available(team, "NewTrainingLevel")?.OptInt("NewTrainingLevel"),
            TrainingType = team.OptEnum<TrainingType>("TrainingType"),
            StaminaTrainingPart = team.OptInt("StaminaTrainingPart"),
            LastTrainingTrainingType = team.OptEnum<TrainingType>("LastTrainingTrainingType"),
            LastTrainingTrainingLevel = team.OptInt("LastTrainingTrainingLevel"),
            LastTrainingStaminaTrainingPart = team.OptInt("LastTrainingStaminaTrainingPart"),
            Trainer = team.OptChild("Trainer") is { } t && t.OptLong("TrainerID") is { } trainerId
                ? new TrainingTrainer(trainerId, t.OptStr("TrainerName"), t.OptDate("ArrivalDate"))
                : null,
            Morale = Available(team, "Morale")?.OptEnum<TeamSpirit>("Morale"),
            SelfConfidence = Available(team, "SelfConfidence")?.OptEnum<SelfConfidence>("SelfConfidence"),
            Experience442 = team.OptInt("Experience442"),
            Experience433 = team.OptInt("Experience433"),
            Experience451 = team.OptInt("Experience451"),
            Experience352 = team.OptInt("Experience352"),
            Experience532 = team.OptInt("Experience532"),
            Experience343 = team.OptInt("Experience343"),
            Experience541 = team.OptInt("Experience541"),
            Experience523 = team.OptInt("Experience523"),
            Experience550 = team.OptInt("Experience550"),
            Experience253 = team.OptInt("Experience253")
        };
    }

    /// <summary>The parent, when its child <paramref name="name"/> is not marked unavailable; otherwise null.</summary>
    private static XElement? Available(XElement parent, string name) =>
        parent.OptChild(name) is { } child && child.IsAvailable() ? parent : null;
}
