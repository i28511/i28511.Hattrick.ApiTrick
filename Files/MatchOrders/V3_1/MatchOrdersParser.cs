using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.MatchOrders.V3_1;

/// <summary>Parser for matchorders 3.1.</summary>
public sealed class MatchOrdersParser : ChppParser<MatchOrdersData>
{
    /// <inheritdoc/>
    public override string FileName => "matchorders";

    /// <inheritdoc/>
    public override string Version => "3.1";

    /// <inheritdoc/>
    protected override MatchOrdersData Map(XElement root) => new()
    {
        MatchId = root.OptLong("MatchID") ?? 0,
        SourceSystem = root.OptSourceSystem(),
        MatchData = root.OptChild("MatchData") is { } d && d.IsAvailable() ? MapMatchData(d) : null
    };

    private static MatchOrdersMatchData MapMatchData(XElement d) => new()
    {
        HomeTeam = MapTeam(d.OptChild("HomeTeam"), "Home"),
        AwayTeam = MapTeam(d.OptChild("AwayTeam"), "Away"),
        Arena = d.OptChild("Arena") is { } a && a.OptLong("ArenaID") is { } arenaId
            ? new MatchOrdersArena(arenaId, a.OptStr("ArenaName"))
            : null,
        MatchDate = d.OptDate("MatchDate"),
        MatchType = d.OptEnum<MatchType>("MatchType"),
        Attitude = d.OptChild("Attitude").IsAvailable() ? d.OptEnum<MatchTeamAttitude>("Attitude") : null,
        TacticType = d.OptEnum<MatchTacticType>("TacticType"),
        CoachModifier = d.OptChild("CoachModifier").IsAvailable() ? d.OptInt("CoachModifier") : null,
        Lineup = d.OptChild("Lineup") is { } l ? MapLineup(l) : null,
        PlayerOrders = d.List("PlayerOrders", "PlayerOrder", MapOrder)
    };

    private static MatchOrdersMatchTeam? MapTeam(XElement? t, string side) =>
        t?.OptLong(side + "TeamID") is { } id ? new MatchOrdersMatchTeam(id, t.OptStr(side + "TeamName")) : null;

    private static MatchOrdersLineup MapLineup(XElement l) => new()
    {
        Positions = l.List("Positions", "Player", p => MapPlayer(p, null)),
        Bench = l.List("Bench", "Player", p => MapPlayer(p, null)),
        Kickers = l.List("Kickers", "Player", p => MapPlayer(p, null)),
        SetPieces = l.OptChild("SetPieces") is { } s && s.OptLong("PlayerID") is not null ? MapPlayer(s, MatchOrdersRole.SetPieces) : null,
        Captain = l.OptChild("Captain") is { } c && c.OptLong("PlayerID") is not null ? MapPlayer(c, MatchOrdersRole.Captain) : null
    };

    private static MatchOrdersLineupPlayer MapPlayer(XElement p, MatchOrdersRole? fixedRole) => new()
    {
        PlayerId = p.Long("PlayerID"),
        Role = p.OptEnum<MatchOrdersRole>("RoleID") ?? fixedRole
            ?? throw new ChppXmlException($"Missing element {p.PathOf()}/RoleID."),
        Behaviour = p.OptEnum<MatchBehaviour>("Behaviour"),
        FirstName = p.OptStr("FirstName"),
        NickName = p.OptStr("NickName"),
        LastName = p.OptStr("LastName")
    };

    private static MatchOrdersPlayerOrder MapOrder(XElement o) => new()
    {
        PlayerOrderId = o.OptInt("PlayerOrderID"),
        MatchMinuteCriteria = o.OptInt("MatchMinuteCriteria"),
        GoalDiffCriteria = o.OptInt("GoalDiffCriteria"),
        RedCardCriteria = o.OptInt("RedCardCriteria"),
        SubjectPlayerId = o.Long("SubjectPlayerID"),
        ObjectPlayerId = o.OptLong("ObjectPlayerID"),
        OrderType = o.OptEnum<MatchOrderType>("OrderType"),
        NewPositionId = o.OptNonZeroEnum<MatchOrdersRole>("NewPositionId"),
        NewPositionBehaviour = o.OptEnum<MatchBehaviour>("NewPositionBehaviour")
    };
}
