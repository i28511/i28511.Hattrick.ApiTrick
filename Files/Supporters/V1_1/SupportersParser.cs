using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Supporters.V1_1;

/// <summary>Parser for supporters 1.1.</summary>
public sealed class SupportersParser : ChppParser<SupportersData>
{
    /// <inheritdoc/>
    public override string FileName => "supporters";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override SupportersData Map(XElement root) => new()
    {
        SupportedTeams = Page(root.OptChild("SupportedTeams"), "SupportedTeam"),
        MySupporters = Page(root.OptChild("MySupporters"), "SupporterTeam")
    };

    private static SupportersPage? Page(XElement? page, string item) => page is null
        ? null
        : new SupportersPage
        {
            TotalItems = page.OptIntAttr("TotalItems"),
            MaxItems = page.OptIntAttr("MaxItems"),
            PageIndex = page.OptInt("PageIndex"),
            Pages = page.OptInt("Pages"),
            Teams = page.Items(item, MapTeam)
        };

    private static SupportersTeam MapTeam(XElement t) => new()
    {
        UserId = t.OptLong("UserId"),
        LoginName = t.OptStr("LoginName"),
        TeamId = t.OptLong("TeamId"),
        TeamName = t.OptStr("TeamName"),
        LeagueId = t.OptInt("LeagueID"),
        LeagueName = t.OptStr("LeagueName"),
        LeagueLevelUnitId = t.OptLong("LeagueLevelUnitID"),
        LeagueLevelUnitName = t.OptStr("LeagueLevelUnitName"),
        LastMatch = Match(t.OptChild("LastMatch"), "LastMatch"),
        NextMatch = Match(t.OptChild("NextMatch"), "NextMatch"),
        PressAnnouncement = t.OptChild("PressAnnouncement") is { HasElements: true } p
            ? new SupportersPressAnnouncement
            {
                SendDate = p.OptDate("PressAnnouncementSendDate"),
                Subject = p.OptStr("PressAnnouncementSubject"),
                Body = p.OptStr("PressAnnouncementBody")
            }
            : null
    };

    private static SupportersMatch? Match(XElement? m, string p) => m is null || !m.HasElements
        ? null
        : new SupportersMatch
        {
            MatchId = m.OptLong(p + "Id"),
            MatchDate = m.OptDate(p + "Date") ?? m.OptDate(p + "MatchDate"),
            HomeTeamId = m.OptLong(p + "HomeTeamId"),
            HomeTeamName = m.OptStr(p + "HomeTeamName"),
            AwayTeamId = m.OptLong(p + "AwayTeamId"),
            AwayTeamName = m.OptStr(p + "AwayTeamName"),
            HomeGoals = m.OptInt(p + "HomeGoals"),
            AwayGoals = m.OptInt(p + "AwayGoals")
        };
}
