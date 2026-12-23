using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TrainingEvents.V1_3;

/// <summary>Parser for trainingevents 1.3.</summary>
public sealed class TrainingEventsParser : ChppParser<TrainingEventsData>
{
    /// <inheritdoc/>
    public override string FileName => "trainingevents";

    /// <inheritdoc/>
    public override string Version => "1.3";

    /// <inheritdoc/>
    protected override TrainingEventsData Map(XElement root)
    {
        var player = root.Child("Player");
        var events = player.OptChild("TrainingEvents");
        return new TrainingEventsData
        {
            PlayerId = player.Long("PlayerID"),
            Events = events is not null && !events.IsAvailable()
                ? null
                : player.List("TrainingEvents", "TrainingEvent", e => new TrainingEventsEvent
                {
                    Index = e.OptIntAttr("Index"),
                    EventDate = e.OptDate("EventDate"),
                    Skill = e.OptEnum<SkillType>("SkillID"),
                    OldLevel = e.OptInt("OldLevel"),
                    NewLevel = e.OptInt("NewLevel"),
                    Season = e.OptInt("Season"),
                    MatchRound = e.OptInt("MatchRound"),
                    DayNumber = e.OptInt("DayNumber")
                })
        };
    }
}
