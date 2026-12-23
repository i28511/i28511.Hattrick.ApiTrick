using System.Globalization;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Live.V2_4;

/// <summary>Parser for live 2.4.</summary>
public sealed class LiveParser : ChppParser<LiveData>
{
    /// <inheritdoc/>
    public override string FileName => "live";

    /// <inheritdoc/>
    public override string Version => "2.4";

    /// <inheritdoc/>
    protected override LiveData Map(XElement root) => new()
    {
        Matches = root.List("MatchList", "Match", MapMatch)
    };

    private static LiveMatch MapMatch(XElement m) => new()
    {
        MatchId = m.Long("MatchID"),
        SourceSystem = m.OptSourceSystem(),
        MatchType = m.OptEnum<MatchType>("MatchType"),
        MatchDate = m.OptDate("MatchDate"),
        HomeTeam = MapTeam(m.OptChild("HomeTeam"), "Home"),
        AwayTeam = MapTeam(m.OptChild("AwayTeam"), "Away"),
        Events = m.List("EventList", "Event", MapEvent),
        HomeGoals = m.OptInt("HomeGoals"),
        AwayGoals = m.OptInt("AwayGoals"),
        LastShownEventIndex = m.OptInt("LastShownEventIndex"),
        NextEventMinute = m.OptInt("NextEventMinute")
    };

    private static LiveMatchTeam? MapTeam(XElement? t, string side) =>
        t?.OptLong(side + "TeamID") is { } id
            ? new LiveMatchTeam(id, t.OptStr(side + "TeamName"), t.OptStr(side + "TeamShortName"))
            : null;

    private static LiveEvent MapEvent(XElement e)
    {
        var key = e.OptStr("EventKey");
        var parts = key?.Split('_');
        return new LiveEvent
        {
            Index = e.OptIntAttr("Index"),
            Minute = e.OptInt("Minute"),
            SubjectPlayerId = e.OptLong("SubjectPlayerID"),
            SubjectTeamId = e.OptLong("SubjectTeamID"),
            ObjectPlayerId = e.OptLong("ObjectPlayerID"),
            EventKey = key,
            EventTypeId = parts is { Length: > 0 } ? ToInt(parts[0]) : null,
            EventVariation = parts is { Length: > 1 } ? ToInt(parts[1]) : null,
            MatchPart = e.OptEnum<MatchPart>("MatchPart"),
            EventText = e.OptStr("EventText")
        };
    }

    private static int? ToInt(string value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;
}
