using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.StaffList.V1_3;

/// <summary>Parser for stafflist 1.3.</summary>
public sealed class StaffListParser : ChppParser<StaffListData>
{
    /// <inheritdoc/>
    public override string FileName => "stafflist";

    /// <inheritdoc/>
    public override string Version => "1.3";

    /// <inheritdoc/>
    protected override StaffListData Map(XElement root)
    {
        var list = root.Child("StaffList");
        return new StaffListData
        {
            Trainer = list.OptChild("Trainer") is { } t
                ? new StaffListTrainer
                {
                    TrainerId = t.Long("TrainerId"),
                    Name = t.OptStr("Name"),
                    Age = t.OptInt("Age"),
                    AgeDays = t.OptInt("AgeDays"),
                    ContractDate = t.OptDate("ContractDate"),
                    Cost = t.OptDecimal("Cost"),
                    CountryId = t.OptInt("CountryID"),
                    TrainerType = t.OptEnum<StaffListTrainerType>("TrainerType"),
                    Leadership = t.OptEnum<SkillLevel>("Leadership"),
                    TrainerSkillLevel = t.OptInt("TrainerSkillLevel"),
                    TrainerStatus = t.OptInt("TrainerStatus")
                }
                : null,
            Staff = list.List("StaffMembers", "Staff", s => new StaffListMember
            {
                StaffId = s.Long("StaffId"),
                Name = s.OptStr("Name"),
                StaffType = s.OptEnum<StaffType>("StaffType"),
                StaffLevel = s.OptInt("StaffLevel"),
                HiredDate = s.OptDate("HiredDate"),
                Cost = s.OptDecimal("Cost"),
                HofPlayerId = s.OptLong("HofPlayerId") is { } hof and > 0 ? hof : null,
                ContractExpires = s.OptDate("ContractExpires")
            }),
            TotalStaffMembers = list.OptInt("TotalStaffMembers"),
            TotalCost = list.OptDecimal("TotalCost")
        };
    }
}
