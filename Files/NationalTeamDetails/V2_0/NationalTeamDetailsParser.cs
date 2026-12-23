using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.NationalTeamDetails.V2_0;

/// <summary>Parser for nationalteamdetails 2.0.</summary>
public sealed class NationalTeamDetailsParser : ChppParser<NationalTeamDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "nationalteamdetails";

    /// <inheritdoc/>
    public override string Version => "2.0";

    /// <inheritdoc/>
    protected override NationalTeamDetailsData Map(XElement root) => new()
    {
        UserSupporterTier = root.OptStr("UserSupporterTier"),
        IsPlayingMatch = root.OptBool("IsPlayingMatch"),
        Team = MapTeam(root.Child("Team"))
    };

    private static NationalTeamDetailsTeam MapTeam(XElement t) => new()
    {
        TeamId = t.Long("TeamID"),
        TeamName = t.OptStr("TeamName"),
        ShortTeamName = t.OptStr("ShortTeamName"),
        NationalCoach = MapUser(t.OptChild("NationalCoach"), "NationalCoachUserID", "NationalCoachLoginname"),
        AssistantCoach = MapUser(t.OptChild("AssistantCoach"), "UserID", "Loginname"),
        Scouts = t.List("Scouts", "Scout", s => MapUser(s, "UserID", "Loginname")).OfType<NationalTeamDetailsUser>().ToList(),
        LeagueId = t.OptChild("League")?.OptLong("LeagueID"),
        LeagueName = t.OptChild("League")?.OptStr("LeagueName"),
        HomePage = t.OptStr("HomePage"),
        Logo = t.OptStr("Logo"),
        DressUri = t.OptStr("DressURI"),
        DressAlternateUri = t.OptStr("DressAlternateURI"),
        FormationExperience = new NationalTeamDetailsFormationExperience
        {
            Formation550 = t.OptInt("Experience550"),
            Formation541 = t.OptInt("Experience541"),
            Formation532 = t.OptInt("Experience532"),
            Formation523 = t.OptInt("Experience523"),
            Formation451 = t.OptInt("Experience451"),
            Formation442 = t.OptInt("Experience442"),
            Formation433 = t.OptInt("Experience433"),
            Formation352 = t.OptInt("Experience352"),
            Formation343 = t.OptInt("Experience343"),
            Formation253 = t.OptInt("Experience253")
        },
        Morale = t.OptEnum<TeamSpirit>("Morale"),
        SelfConfidence = t.OptEnum<SelfConfidence>("SelfConfidence"),
        SupportersPopularity = t.OptEnum<SupportersPopularity>("SupportersPopularity"),
        RatingScore = t.OptInt("RatingScore"),
        FanClubSize = t.OptInt("FanClubSize"),
        Rank = t.OptInt("Rank")
    };

    /// <summary>A user, or null when the role is vacant (missing element or user ID 0/empty).</summary>
    private static NationalTeamDetailsUser? MapUser(XElement? e, string idElement, string nameElement) =>
        e?.OptLong(idElement) is { } id and > 0 ? new NationalTeamDetailsUser(id, e.OptStr(nameElement)) : null;
}
