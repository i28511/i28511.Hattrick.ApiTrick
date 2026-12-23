using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TournamentDetails.V1_0;

/// <summary>Parser for tournamentdetails 1.0.</summary>
public sealed class TournamentDetailsParser : ChppParser<TournamentDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "tournamentdetails";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override TournamentDetailsData Map(XElement root) => new()
    {
        Tournament = MapTournament(root.Child("Tournament"))
    };

    private static TournamentDetailsTournament MapTournament(XElement t) => new()
    {
        TournamentId = t.Long("TournamentId"),
        Name = t.OptStr("Name"),
        TournamentType = t.OptEnum<TournamentType>("TournamentType"),
        Season = t.OptInt("Season"),
        LogoUrl = t.OptStr("LogoUrl"),
        TrophyType = t.OptInt("TrophyType"),
        NumberOfTeams = t.OptInt("NumberOfTeams"),
        NumberOfGroups = t.OptInt("NumberOfGroups"),
        LastMatchRound = t.OptInt("LastMatchRound"),
        FirstMatchRoundDate = t.OptDate("FirstMatchRoundDate"),
        NextMatchRoundDate = t.OptDate("NextMatchRoundDate"),
        IsMatchesOngoing = t.OptBool("IsMatchesOngoing"),
        CreatorUserId = t.OptChild("Creator")?.OptLong("UserId"),
        CreatorLoginName = t.OptChild("Creator")?.OptStr("Loginname")
    };
}
