using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Club.V1_5;

/// <summary>Parser for club 1.5.</summary>
public sealed class ClubParser : ChppParser<ClubData>
{
    /// <inheritdoc/>
    public override string FileName => "club";

    /// <inheritdoc/>
    public override string Version => "1.5";

    /// <inheritdoc/>
    protected override ClubData Map(XElement root)
    {
        var team = root.Child("Team");
        return new ClubData
        {
            TeamId = team.Long("TeamID"),
            TeamName = team.OptStr("TeamName"),
            Staff = team.OptChild("Staff") is { } s
                ? new ClubStaff
                {
                    AssistantTrainerLevels = s.OptInt("AssistantTrainerLevels"),
                    FinancialDirectorLevels = s.OptInt("FinancialDirectorLevels"),
                    FormCoachLevels = s.OptInt("FormCoachLevels"),
                    MedicLevels = s.OptInt("MedicLevels"),
                    SpokespersonLevels = s.OptInt("SpokespersonLevels"),
                    SportPsychologistLevels = s.OptInt("SportPsychologistLevels"),
                    TacticalAssistantLevels = s.OptInt("TacticalAssistantLevels")
                }
                : null,
            YouthSquad = team.OptChild("YouthSquad") is { } y
                ? new ClubYouthSquad
                {
                    Investment = y.OptDecimal("Investment"),
                    HasPromoted = y.OptBool("HasPromoted"),
                    YouthLevel = y.OptInt("YouthLevel")
                }
                : null
        };
    }
}
