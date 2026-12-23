using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.YouthTeamDetails.V1_5;

/// <summary>Parser for youthteamdetails 1.5.</summary>
public sealed class YouthTeamDetailsParser : ChppParser<YouthTeamDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "youthteamdetails";

    /// <inheritdoc/>
    public override string Version => "1.5";

    /// <inheritdoc/>
    protected override YouthTeamDetailsData Map(XElement root) => new()
    {
        YouthTeam = MapTeam(root.Child("YouthTeam"))
    };

    private static YouthTeamDetailsTeam MapTeam(XElement team) => new()
    {
        YouthTeamId = team.Long("YouthTeamID"),
        YouthTeamName = team.Str("YouthTeamName"),
        ShortTeamName = team.OptStr("ShortTeamName"),
        CreatedDate = team.OptDate("CreatedDate"),
        UserId = team.OptLong("UserId") ?? team.OptLong("UserID"),
        GenderId = team.OptInt("GenderID"),
        LeagueSystemId = team.OptInt("LeagueSystemID"),
        IsPlayingMatch = team.OptBool("IsPlayingMatch"),
        Country = IdName(team.OptChild("Country"), "CountryID", "CountryName"),
        Region = IdName(team.OptChild("Region"), "RegionID", "RegionName"),
        YouthArena = IdName(team.OptChild("YouthArena"), "YouthArenaID", "YouthArenaName"),
        YouthLeague = team.OptChild("YouthLeague") is { } league && league.IsAvailable()
            && league.OptLong("YouthLeagueID") is { } leagueId and > 0
            ? new YouthTeamDetailsLeague(leagueId, league.OptStr("YouthLeagueName"), league.OptInt("YouthLeagueStatus"))
            : null,
        OwningTeam = IdName(team.OptChild("OwningTeam"), "MotherTeamID", "MotherTeamName"),
        YouthTrainerId = team.OptChild("YouthTrainer")?.OptLong("YouthPlayerID"),
        NextTrainingMatchDate = team.OptDate("NextTrainingMatchDate"),
        Scouts = team.List("ScoutList", "Scout", MapScout)
    };

    private static YouthTeamDetailsIdName? IdName(XElement? element, string id, string name) =>
        element is not null && element.IsAvailable() && element.OptLong(id) is { } value ? new YouthTeamDetailsIdName(value, element.OptStr(name)) : null;

    private static YouthTeamDetailsScout MapScout(XElement scout) => new()
    {
        ScoutId = scout.OptLong("YouthScoutID") ?? scout.OptLong("ScoutID") ?? scout.OptLong("ScoutId"),
        ScoutName = scout.OptStr("ScoutName"),
        Age = scout.OptInt("Age"),
        Country = IdName(scout.OptChild("Country"), "CountryID", "CountryName"),
        Region = IdName(scout.OptChild("Region"), "RegionID", "RegionName"),
        InCountry = IdName(scout.OptChild("InCountry"), "CountryID", "CountryName"),
        InRegion = IdName(scout.OptChild("InRegion"), "RegionID", "RegionName"),
        HofPlayerId = scout.OptLong("HofPlayerID") is { } hof and > 0 ? hof : null,
        TravelStartDate = scout.OptDate("TravelStartDate"),
        TravelLength = scout.OptInt("TravelLength"),
        TravelType = scout.OptInt("TravelType"),
        YouthPlayerType = scout.OptInt("YouthPlayerType")
    };
}
