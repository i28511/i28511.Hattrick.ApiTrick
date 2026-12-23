using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.MatchDetails.V3_2;

/// <summary>Parser for matchdetails 3.2.</summary>
public sealed class MatchDetailsParser : ChppParser<MatchDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "matchdetails";

    /// <inheritdoc/>
    public override string Version => "3.2";

    /// <inheritdoc/>
    protected override MatchDetailsData Map(XElement root) => new()
    {
        UserSupporterTier = root.OptStr("UserSupporterTier"),
        SourceSystem = root.OptSourceSystem(),
        Match = MapMatch(root.Child("Match"))
    };

    private static MatchDetailsMatch MapMatch(XElement m) => new()
    {
        MatchId = m.Long("MatchID"),
        MatchType = m.OptEnum<MatchType>("MatchType"),
        MatchContextId = m.OptLong("MatchContextId"),
        MatchRule = m.OptEnum<MatchRuleType>("MatchRuleId"),
        CupLevel = m.OptNonZeroEnum<CupLevel>("CupLevel"),
        CupLevelIndex = m.OptNonZeroEnum<CupLevelIndex>("CupLevelIndex"),
        MatchDate = m.OptDate("MatchDate"),
        FinishedDate = m.OptDate("FinishedDate"),
        AddedMinutes = m.OptInt("AddedMinutes"),
        HomeTeam = MapTeam(m.Child("HomeTeam"), "Home"),
        AwayTeam = MapTeam(m.Child("AwayTeam"), "Away"),
        Arena = m.OptChild("Arena") is { } a && a.OptLong("ArenaID") is not null ? MapArena(a) : null,
        MatchOfficials = m.OptChild("MatchOfficials") is { } o
            ? new MatchDetailsOfficials(MapReferee(o.OptChild("Referee")), MapReferee(o.OptChild("RefereeAssistant1")), MapReferee(o.OptChild("RefereeAssistant2")))
            : null,
        Scorers = m.List("Scorers", "Goal", MapGoal),
        Bookings = m.List("Bookings", "Booking", MapBooking),
        Injuries = m.List("Injuries", "Injury", MapInjury),
        PossessionFirstHalfHome = m.OptInt("PossessionFirstHalfHome"),
        PossessionFirstHalfAway = m.OptInt("PossessionFirstHalfAway"),
        PossessionSecondHalfHome = m.OptInt("PossessionSecondHalfHome"),
        PossessionSecondHalfAway = m.OptInt("PossessionSecondHalfAway"),
        Events = m.List("EventList", "Event", MapEvent)
    };

    private static MatchDetailsTeam MapTeam(XElement t, string side) => new()
    {
        TeamId = t.Long(side + "TeamID"),
        TeamName = t.OptStr(side + "TeamName"),
        DressUri = t.OptStr("DressURI"),
        Formation = t.OptStr("Formation"),
        Goals = t.OptInt(side + "Goals"),
        TacticType = t.OptEnum<MatchTacticType>("TacticType"),
        TacticSkill = t.OptInt("TacticSkill"),
        RatingMidfield = t.OptInt("RatingMidfield"),
        RatingRightDef = t.OptInt("RatingRightDef"),
        RatingMidDef = t.OptInt("RatingMidDef"),
        RatingLeftDef = t.OptInt("RatingLeftDef"),
        RatingRightAtt = t.OptInt("RatingRightAtt"),
        RatingMidAtt = t.OptInt("RatingMidAtt"),
        RatingLeftAtt = t.OptInt("RatingLeftAtt"),
        RatingIndirectSetPiecesDef = t.OptInt("RatingIndirectSetPiecesDef"),
        RatingIndirectSetPiecesAtt = t.OptInt("RatingIndirectSetPiecesAtt"),
        TeamAttitude = t.OptEnum<MatchTeamAttitude>("TeamAttitude"),
        NrOfChancesLeft = t.OptInt("NrOfChancesLeft"),
        NrOfChancesCenter = t.OptInt("NrOfChancesCenter"),
        NrOfChancesRight = t.OptInt("NrOfChancesRight"),
        NrOfChancesSpecialEvents = t.OptInt("NrOfChancesSpecialEvents"),
        NrOfChancesOther = t.OptInt("NrOfChancesOther"),
        HasReplay = t.OptBool("HasReplay"),
        NrOfReplays = t.OptInt("NrOfReplays")
    };

    private static MatchDetailsArena MapArena(XElement a) => new()
    {
        ArenaId = a.Long("ArenaID"),
        ArenaName = a.OptStr("ArenaName"),
        Weather = a.OptEnum<MatchDetailsWeather>("WeatherID"),
        SoldTotal = a.OptInt("SoldTotal"),
        SoldTerraces = a.OptInt("SoldTerraces"),
        SoldBasic = a.OptInt("SoldBasic"),
        SoldRoof = a.OptInt("SoldRoof"),
        SoldVip = a.OptInt("SoldVIP")
    };

    private static MatchDetailsReferee? MapReferee(XElement? r) =>
        r?.OptLong("RefereeId") is { } id
            ? new MatchDetailsReferee
            {
                RefereeId = id,
                RefereeName = r.OptStr("RefereeName"),
                CountryId = r.OptInt("RefereeCountryId"),
                CountryName = r.OptStr("RefereeCountryName"),
                TeamId = r.OptLong("RefereeTeamId"),
                TeamName = r.OptStr("RefereeTeamname") ?? r.OptStr("RefereeTeamName")
            }
            : null;

    private static MatchDetailsGoal MapGoal(XElement g) => new()
    {
        Index = g.OptIntAttr("Index"),
        ScorerPlayerId = g.Long("ScorerPlayerID"),
        ScorerPlayerName = g.OptStr("ScorerPlayerName"),
        ScorerTeamId = g.OptLong("ScorerTeamID"),
        HomeGoals = g.OptInt("ScorerHomeGoals"),
        AwayGoals = g.OptInt("ScorerAwayGoals"),
        Minute = g.OptInt("ScorerMinute"),
        MatchPart = g.OptEnum<MatchPart>("MatchPart")
    };

    private static MatchDetailsBooking MapBooking(XElement b) => new()
    {
        Index = b.OptIntAttr("Index"),
        PlayerId = b.Long("BookingPlayerID"),
        PlayerName = b.OptStr("BookingPlayerName"),
        TeamId = b.OptLong("BookingTeamID"),
        BookingType = b.OptEnum<MatchDetailsBookingType>("BookingType"),
        Minute = b.OptInt("BookingMinute"),
        MatchPart = b.OptEnum<MatchPart>("MatchPart")
    };

    private static MatchDetailsInjury MapInjury(XElement i) => new()
    {
        Index = i.OptIntAttr("Index"),
        PlayerId = i.Long("InjuryPlayerID"),
        PlayerName = i.OptStr("InjuryPlayerName"),
        TeamId = i.OptLong("InjuryTeamID"),
        InjuryType = i.OptEnum<MatchDetailsInjuryType>("InjuryType"),
        Minute = i.OptInt("InjuryMinute"),
        MatchPart = i.OptEnum<MatchPart>("MatchPart")
    };

    private static MatchDetailsEvent MapEvent(XElement e) => new()
    {
        Index = e.OptIntAttr("Index"),
        Minute = e.OptInt("Minute"),
        SubjectPlayerId = e.OptLong("SubjectPlayerID"),
        SubjectTeamId = e.OptLong("SubjectTeamID"),
        ObjectPlayerId = e.OptLong("ObjectPlayerID"),
        MatchPart = e.OptEnum<MatchPart>("MatchPart"),
        EventTypeId = e.Int("EventTypeID"),
        EventVariation = e.OptInt("EventVariation"),
        EventText = e.OptStr("EventText")
    };
}
