using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.ApiTrick.Files.MatchOrders;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.MatchLineup.V2_2;

/// <summary>Parser for matchlineup 2.2.</summary>
public sealed class MatchLineupParser : ChppParser<MatchLineupData>
{
    /// <inheritdoc/>
    public override string FileName => "matchlineup";

    /// <inheritdoc/>
    public override string Version => "2.2";

    /// <inheritdoc/>
    protected override MatchLineupData Map(XElement root) => new()
    {
        MatchId = root.Long("MatchID"),
        SourceSystem = root.OptSourceSystem(),
        MatchType = root.OptEnum<MatchType>("MatchType"),
        MatchContextId = root.OptLong("MatchContextId"),
        MatchDate = root.OptDate("MatchDate"),
        HomeTeam = MapMatchTeam(root.OptChild("HomeTeam"), "Home"),
        AwayTeam = MapMatchTeam(root.OptChild("AwayTeam"), "Away"),
        Arena = root.OptChild("Arena") is { } a && a.OptLong("ArenaID") is { } arenaId
            ? new MatchLineupArena(arenaId, a.OptStr("ArenaName"))
            : null,
        Team = MapTeam(root.Child("Team"))
    };

    private static MatchLineupMatchTeam? MapMatchTeam(XElement? t, string side) =>
        t?.OptLong(side + "TeamID") is { } id ? new MatchLineupMatchTeam(id, t.OptStr(side + "TeamName")) : null;

    private static MatchLineupTeam MapTeam(XElement t) => new()
    {
        TeamId = t.Long("TeamID"),
        TeamName = t.OptStr("TeamName"),
        ExperienceLevel = t.OptInt("ExperienceLevel"),
        StyleOfPlay = t.OptInt("StyleOfPlay"),
        StartingLineup = t.List("StartingLineup", "Player", MapPlayer),
        Substitutions = t.List("Substitutions", "Substitution", MapSubstitution),
        Lineup = t.List("Lineup", "Player", MapPlayer)
    };

    private static MatchLineupPlayer MapPlayer(XElement p) => new()
    {
        PlayerId = p.Long("PlayerID"),
        Role = p.Enum<MatchOrdersRole>("RoleID"),
        FirstName = p.OptStr("FirstName"),
        LastName = p.OptStr("LastName"),
        NickName = p.OptStr("NickName"),
        Behaviour = p.OptEnum<MatchBehaviour>("Behaviour"),
        RatingStars = p.OptDecimal("RatingStars"),
        RatingStarsEndOfMatch = p.OptDecimal("RatingStarsEndOfMatch")
    };

    private static MatchLineupSubstitution MapSubstitution(XElement s) => new()
    {
        TeamId = s.OptLong("TeamID"),
        SubjectPlayerId = s.Long("SubjectPlayerID"),
        ObjectPlayerId = s.OptLong("ObjectPlayerID"),
        OrderType = s.OptEnum<MatchOrderType>("OrderType"),
        NewPositionId = s.OptNonZeroEnum<MatchOrdersRole>("NewPositionId"),
        NewPositionBehaviour = s.OptEnum<MatchBehaviour>("NewPositionBehaviour"),
        MatchMinute = s.OptInt("MatchMinute"),
        MatchPart = s.OptEnum<MatchPart>("MatchPart")
    };
}
