namespace i28511.Hattrick.ApiTrick.Tests.TestHelpers;

/// <summary>The CHPP catalog of the design (file and supported version), confirmed on the server.</summary>
public static class Catalog
{
    public static readonly (string File, string Version)[] ReadFiles =
    [
        ("teamdetails", "4.0"), ("club", "1.5"), ("economy", "1.4"), ("fans", "1.3"), ("supporters", "1.1"),
        ("avatars", "1.2"), ("staffavatars", "1.1"), ("stafflist", "1.3"), ("arenadetails", "1.7"),
        ("achievements", "1.4"), ("bookmarks", "1.0"), ("managercompendium", "1.8"), ("hofplayers", "1.3"),
        ("currentbids", "1.0"),
        ("players", "2.8"), ("playerdetails", "3.3"), ("playerevents", "1.3"), ("trainingevents", "1.3"),
        ("training", "2.3"), ("transfersplayer", "1.1"), ("transfersteam", "1.2"), ("transfersearch", "1.1"),
        ("nationalplayers", "1.5"),
        ("matches", "3.1"), ("matchesarchive", "1.6"), ("matchdetails", "3.2"), ("matchlineup", "2.2"),
        ("matchorders", "3.1"), ("live", "2.4"), ("challenges", "1.6"),
        ("leaguedetails", "1.6"), ("leaguefixtures", "1.3"), ("leaguelevels", "1.0"), ("regiondetails", "1.2"),
        ("worlddetails", "2.1"), ("worldlanguages", "1.2"), ("translations", "1.2"), ("worldcup", "1.1"),
        ("nationalteams", "1.6"), ("nationalteamdetails", "2.0"), ("search", "1.2"), ("alliances", "1.5"),
        ("alliancedetails", "1.5"), ("ladderlist", "1.0"), ("ladderdetails", "1.0"), ("tournamentlist", "1.0"),
        ("tournamentdetails", "1.0"), ("tournamentleaguetables", "1.1"), ("tournamentfixtures", "1.1"),
        ("cupmatches", "1.4"),
        ("youthteamdetails", "1.5"), ("youthplayerlist", "1.4"), ("youthplayerdetails", "1.4"),
        ("youthavatars", "1.2"), ("youthleaguedetails", "1.1"), ("youthleaguefixtures", "1.0"),
    ];
}
