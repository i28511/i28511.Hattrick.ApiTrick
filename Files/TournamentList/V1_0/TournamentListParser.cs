using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TournamentList.V1_0;

/// <summary>Parser for tournamentlist 1.0.</summary>
public sealed class TournamentListParser : ChppParser<TournamentListData>
{
    /// <inheritdoc/>
    public override string FileName => "tournamentlist";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override TournamentListData Map(XElement root) => new()
    {
        Tournaments = root.List("Tournaments", "Tournament", MapTournament)
    };

    private static TournamentListTournament MapTournament(XElement t) => new()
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
