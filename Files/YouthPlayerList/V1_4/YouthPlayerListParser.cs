using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails.V1_4;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList.V1_4;

/// <summary>Parser for youthplayerlist 1.4.</summary>
public sealed class YouthPlayerListParser : ChppParser<YouthPlayerListData>
{
    /// <inheritdoc/>
    public override string FileName => "youthplayerlist";

    /// <inheritdoc/>
    public override string Version => "1.4";

    /// <inheritdoc/>
    protected override YouthPlayerListData Map(XElement root) => new()
    {
        Players = root.List("PlayerList", "YouthPlayer", MapPlayer)
    };

    private static YouthPlayerListPlayer MapPlayer(XElement p) => new()
    {
        YouthPlayerId = p.Long("YouthPlayerID"),
        FirstName = p.Str("FirstName"),
        NickName = p.OptStr("NickName"),
        LastName = p.Str("LastName"),
        GenderId = p.OptInt("GenderID"),
        Age = p.OptInt("Age"),
        AgeDays = p.OptInt("AgeDays"),
        ArrivalDate = p.OptDate("ArrivalDate"),
        CanBePromotedIn = p.OptInt("CanBePromotedIn"),
        PlayerNumber = p.OptInt("PlayerNumber"),
        Statement = p.OptStr("Statement"),
        OwnerNotes = p.OptStr("OwnerNotes"),
        PlayerCategory = p.OptEnum<PlayerCategory>("PlayerCategoryID"),
        NativeCountryId = p.OptInt("NativeCountryID"),
        Cards = p.OptInt("Cards"),
        InjuryLevel = p.OptInt("InjuryLevel"),
        Specialty = p.OptEnum<SpecialtyType>("Specialty"),
        CareerGoals = p.OptInt("CareerGoals"),
        CareerHattricks = p.OptInt("CareerHattricks"),
        LeagueGoals = p.OptInt("LeagueGoals"),
        FriendlyGoals = p.OptInt("FriendlyGoals"),
        Skills = YouthPlayerMapping.Skills(p.OptChild("PlayerSkills")),
        ScoutCall = YouthPlayerMapping.ScoutCall(p.OptChild("ScoutCall")),
        LastMatch = YouthPlayerMapping.LastMatch(p.OptChild("LastMatch"))
    };
}
