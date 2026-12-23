using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.WorldDetails.V2_1;

/// <summary>Parser for worlddetails 2.1.</summary>
public sealed class WorldDetailsParser : ChppParser<WorldDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "worlddetails";

    /// <inheritdoc/>
    public override string Version => "2.1";

    /// <inheritdoc/>
    protected override WorldDetailsData Map(XElement root) => new()
    {
        Leagues = root.List("LeagueList", "League", MapLeague)
    };

    private static WorldDetailsLeague MapLeague(XElement l) => new()
    {
        LeagueId = l.Long("LeagueID"),
        LeagueName = l.OptStr("LeagueName"),
        Season = l.OptInt("Season"),
        SeasonOffset = l.OptInt("SeasonOffset"),
        MatchRound = l.OptInt("MatchRound"),
        ShortName = l.OptStr("ShortName"),
        Continent = l.OptStr("Continent"),
        ZoneName = l.OptStr("ZoneName"),
        EnglishName = l.OptStr("EnglishName"),
        LeagueSystemId = l.OptInt("LeagueSystemID"),
        LanguageId = l.OptInt("LanguageId") ?? l.OptInt("LanguageID"),
        LanguageName = l.OptStr("LanguageName"),
        Country = MapCountry(l.OptChild("Country")),
        Cups = l.List("Cups", "Cup", MapCup),
        NationalTeamId = l.OptLong("NationalTeamId") ?? l.OptLong("NationalTeamID"),
        U20TeamId = l.OptLong("U20TeamId") ?? l.OptLong("U20TeamID"),
        ActiveTeams = l.OptInt("ActiveTeams"),
        ActiveUsers = l.OptInt("ActiveUsers"),
        WaitingUsers = l.OptInt("WaitingUsers"),
        TotalTeams = l.OptInt("TotalTeams"),
        NumberOfForeignOwners = l.OptInt("NumberOfForeignOwners"),
        MaxPercentageOfForeignOwners = l.OptInt("MaxPercentageOfForeignOwners"),
        TrainingDate = l.OptDate("TrainingDate"),
        EconomyDate = l.OptDate("EconomyDate"),
        CupMatchDate = l.OptDate("CupMatchDate"),
        SeriesMatchDate = l.OptDate("SeriesMatchDate"),
        Sequence1 = l.OptDate("Sequence1"),
        Sequence2 = l.OptDate("Sequence2"),
        Sequence3 = l.OptDate("Sequence3"),
        Sequence5 = l.OptDate("Sequence5"),
        Sequence7 = l.OptDate("Sequence7"),
        NumberOfLevels = l.OptInt("NumberOfLevels")
    };

    private static WorldDetailsCountry? MapCountry(XElement? c) =>
        c is null || !c.IsAvailable() || c.OptLong("CountryID") is not { } countryId
            ? null
            : new WorldDetailsCountry
            {
                CountryId = countryId,
                CountryName = c.OptStr("CountryName"),
                CurrencyName = c.OptStr("CurrencyName"),
                CurrencyRate = c.OptDecimal("CurrencyRate"),
                CountryCode = c.OptStr("CountryCode"),
                DateFormat = c.OptStr("DateFormat"),
                TimeFormat = c.OptStr("TimeFormat"),
                Regions = c.List("RegionList", "Region", r => new WorldDetailsRegion(r.Long("RegionID"), r.OptStr("RegionName")))
            };

    private static WorldDetailsCup MapCup(XElement c) => new()
    {
        CupId = c.Long("CupID"),
        CupName = c.OptStr("CupName"),
        CupLeagueLevel = c.OptInt("CupLeagueLevel"),
        CupLevel = c.OptEnum<CupLevel>("CupLevel"),
        CupLevelIndex = c.OptInt("CupLevelIndex"),
        MatchRound = c.OptInt("MatchRound"),
        MatchRoundsLeft = c.OptInt("MatchRoundsLeft")
    };
}
