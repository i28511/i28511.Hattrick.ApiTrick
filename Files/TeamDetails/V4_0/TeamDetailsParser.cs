using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TeamDetails.V4_0;

/// <summary>Parser for teamdetails 4.0.</summary>
public sealed class TeamDetailsParser : ChppParser<TeamDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "teamdetails";

    /// <inheritdoc/>
    public override string Version => "4.0";

    /// <inheritdoc/>
    protected override TeamDetailsData Map(XElement root) => new()
    {
        User = MapUser(root.Child("User")),
        Teams = root.List("Teams", "Team", MapTeam)
    };

    private static TeamDetailsUser MapUser(XElement user) => new()
    {
        UserId = user.Long("UserID"),
        LanguageId = user.OptChild("Language")?.OptInt("LanguageID"),
        LanguageName = user.OptChild("Language")?.OptStr("LanguageName"),
        CurrencyName = user.OptChild("Currency")?.OptStr("CurrencyName"),
        CurrencyRate = user.OptChild("Currency")?.OptDecimal("CurrencyRate"),
        SupporterTier = user.OptStr("SupporterTier"),
        LoginName = user.OptStr("Loginname"),
        Name = user.OptStr("Name"),
        Icq = user.OptStr("ICQ"),
        SignupDate = user.OptDate("SignupDate"),
        ActivationDate = user.OptDate("ActivationDate"),
        LastLoginDate = user.OptDate("LastLoginDate"),
        HasManagerLicense = user.OptBool("HasManagerLicense"),
        NationalTeams = user.List("NationalTeams", "NationalTeam",
            nt => new TeamDetailsNationalTeam(nt.Int("NationalTeamID"), nt.OptStr("NationalTeamName")))
    };

    private static TeamDetailsTeam MapTeam(XElement team) => new()
    {
        TeamId = team.Long("TeamID"),
        TeamName = team.Str("TeamName"),
        ShortTeamName = team.OptStr("ShortTeamName"),
        IsPrimaryClub = team.OptBool("IsPrimaryClub"),
        FoundedDate = team.OptDate("FoundedDate"),
        IsDeactivated = team.OptBool("IsDeactivated"),
        GenderId = team.OptInt("GenderID"),
        LeagueSystemId = team.OptInt("LeagueSystemID"),
        Arena = IdName(team.OptChild("Arena"), "ArenaID", "ArenaName"),
        League = IdName(team.OptChild("League"), "LeagueID", "LeagueName"),
        Country = IdName(team.OptChild("Country"), "CountryID", "CountryName"),
        Region = IdName(team.OptChild("Region"), "RegionID", "RegionName"),
        TrainerPlayerId = team.OptChild("Trainer")?.OptLong("PlayerID"),
        HomePage = team.OptStr("HomePage"),
        DressUri = team.OptStr("DressURI"),
        DressAlternateUri = team.OptStr("DressAlternateURI"),
        LeagueLevelUnit = team.OptChild("LeagueLevelUnit") is { } llu && llu.IsAvailable() && llu.OptLong("LeagueLevelUnitID") is { } lluId
            ? new TeamDetailsLeagueLevelUnit(lluId, llu.OptStr("LeagueLevelUnitName"), llu.OptInt("LeagueLevel"))
            : null,
        IsBot = team.OptChild("BotStatus")?.OptBool("IsBot"),
        BotSince = team.OptChild("BotStatus")?.OptDate("BotSince"),
        Cup = team.OptChild("Cup") is { } cup && cup.IsAvailable() ? MapCup(cup) : null,
        PowerRating = team.OptChild("PowerRating") is { } pr
            ? new TeamDetailsPowerRating(pr.OptInt("GlobalRanking"), pr.OptInt("LeagueRanking"), pr.OptInt("RegionRanking"), pr.OptInt("PowerRating"))
            : null,
        FriendlyTeamId = team.OptLong("FriendlyTeamID"),
        NumberOfVictories = team.OptInt("NumberOfVictories"),
        NumberOfUndefeated = team.OptInt("NumberOfUndefeated"),
        TeamRank = team.OptInt("TeamRank"),
        Fanclub = team.OptChild("Fanclub") is { } fc
            ? new TeamDetailsFanclub(fc.OptLong("FanclubID"), fc.OptStr("FanclubName"), fc.OptInt("FanclubSize"))
            : null,
        LogoUrl = team.OptStr("LogoURL"),
        YouthTeamId = team.OptLong("YouthTeamID") is { } youthId and > 0 ? youthId : null,
        YouthTeamName = team.OptStr("YouthTeamName"),
        NumberOfVisits = team.OptInt("NumberOfVisits"),
        AwayFlags = team.OptChild("Flags")?.List("AwayFlags", "Flag", MapFlag) ?? [],
        HomeFlags = team.OptChild("Flags")?.List("HomeFlags", "Flag", MapFlag) ?? [],
        Trophies = team.List("TrophyList", "Trophy", MapTrophy),
        SupportedTeams = team.List("SupportedTeams", "SupportedTeam", MapSupportedTeam),
        PossibleToChallengeMidweek = team.OptBool("PossibleToChallengeMidweek"),
        PossibleToChallengeWeekend = team.OptBool("PossibleToChallengeWeekend")
    };

    private static TeamDetailsIdName? IdName(XElement? element, string id, string name) =>
        element?.OptLong(id) is { } value ? new TeamDetailsIdName(value, element.OptStr(name)) : null;

    private static TeamDetailsCup MapCup(XElement cup) => new()
    {
        StillInCup = cup.OptBool("StillInCup"),
        CupId = cup.OptLong("CupID"),
        CupName = cup.OptStr("CupName"),
        CupLeagueLevel = cup.OptInt("CupLeagueLevel"),
        CupLevel = cup.OptInt("CupLevel"),
        CupLevelIndex = cup.OptInt("CupLevelIndex"),
        MatchRound = cup.OptInt("MatchRound"),
        MatchRoundsLeft = cup.OptInt("MatchRoundsLeft")
    };

    private static TeamDetailsFlag MapFlag(XElement flag) =>
        new(flag.Int("LeagueId"), flag.OptStr("LeagueName"), flag.OptStr("CountryCode"));

    private static TeamDetailsTrophy MapTrophy(XElement trophy) => new()
    {
        TrophyTypeId = trophy.Int("TrophyTypeId"),
        TrophySeason = trophy.OptInt("TrophySeason"),
        LeagueLevel = trophy.OptInt("LeagueLevel"),
        LeagueLevelUnitId = trophy.OptLong("LeagueLevelUnitId"),
        LeagueLevelUnitName = trophy.OptStr("LeagueLevelUnitName"),
        GainedDate = trophy.OptDate("GainedDate"),
        ImageUrl = trophy.OptStr("ImageUrl"),
        CupLeagueLevel = trophy.OptInt("CupLeagueLevel"),
        CupLevel = trophy.OptInt("CupLevel"),
        CupLevelIndex = trophy.OptInt("CupLevelIndex")
    };

    private static TeamDetailsSupportedTeam MapSupportedTeam(XElement team) => new()
    {
        UserId = team.OptLong("UserId"),
        LoginName = team.OptStr("LoginName"),
        TeamId = team.OptLong("TeamId"),
        TeamName = team.OptStr("TeamName"),
        LeagueId = team.OptInt("LeagueID"),
        LeagueName = team.OptStr("LeagueName"),
        LeagueLevelUnitId = team.OptLong("LeagueLevelUnitID"),
        LeagueLevelUnitName = team.OptStr("LeagueLevelUnitName")
    };
}
