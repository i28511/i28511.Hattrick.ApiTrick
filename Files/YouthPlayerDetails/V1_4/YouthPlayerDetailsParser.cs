using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails.V1_4;

/// <summary>Parser for youthplayerdetails 1.4.</summary>
public sealed class YouthPlayerDetailsParser : ChppParser<YouthPlayerDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "youthplayerdetails";

    /// <inheritdoc/>
    public override string Version => "1.4";

    /// <inheritdoc/>
    protected override YouthPlayerDetailsData Map(XElement root) => new()
    {
        YouthPlayer = MapPlayer(root.Child("YouthPlayer"))
    };

    private static YouthPlayerDetailsPlayer MapPlayer(XElement p) => new()
    {
        YouthPlayerId = p.Long("YouthPlayerID"),
        FirstName = p.Str("FirstName"),
        NickName = p.OptStr("NickName"),
        LastName = p.Str("LastName"),
        Age = p.OptInt("Age"),
        AgeDays = p.OptInt("AgeDays"),
        GenderId = p.OptInt("GenderID"),
        ArrivalDate = p.OptDate("ArrivalDate"),
        CanBePromotedIn = p.OptInt("CanBePromotedIn"),
        PlayerNumber = p.OptInt("PlayerNumber"),
        Statement = p.OptStr("Statement"),
        OwnerNotes = p.OptStr("OwnerNotes"),
        PlayerCategory = p.OptEnum<PlayerCategory>("PlayerCategoryID"),
        NativeCountryId = p.OptInt("NativeCountryID"),
        NativeCountryName = p.OptStr("NativeCountryName"),
        Cards = p.OptInt("Cards"),
        InjuryLevel = p.OptInt("InjuryLevel"),
        Specialty = p.OptEnum<SpecialtyType>("Specialty"),
        CareerGoals = p.OptInt("CareerGoals"),
        CareerHattricks = p.OptInt("CareerHattricks"),
        LeagueGoals = p.OptInt("LeagueGoals"),
        FriendlyGoals = p.OptInt("FriendlyGoals"),
        OwningYouthTeam = p.OptChild("OwningYouthTeam") is { } team && team.OptLong("YouthTeamID") is { } teamId
            ? new YouthPlayerDetailsOwningTeam
            {
                YouthTeamId = teamId,
                YouthTeamName = team.OptStr("YouthTeamName"),
                YouthTeamLeagueId = team.OptLong("YouthTeamLeagueID"),
                UserId = team.OptLong("UserId") ?? team.OptLong("UserID"),
                SeniorTeamId = team.OptChild("SeniorTeam")?.OptLong("SeniorTeamID"),
                SeniorTeamName = team.OptChild("SeniorTeam")?.OptStr("SeniorTeamName")
            }
            : null,
        Skills = YouthPlayerMapping.Skills(p.OptChild("PlayerSkills")),
        ScoutCall = YouthPlayerMapping.ScoutCall(p.OptChild("ScoutCall")),
        LastMatch = YouthPlayerMapping.LastMatch(p.OptChild("LastMatch"))
    };
}
