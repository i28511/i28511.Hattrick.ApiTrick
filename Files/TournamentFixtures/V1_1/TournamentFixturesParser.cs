using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TournamentFixtures.V1_1;

/// <summary>Parser for tournamentfixtures 1.1.</summary>
public sealed class TournamentFixturesParser : ChppParser<TournamentFixturesData>
{
    /// <inheritdoc/>
    public override string FileName => "tournamentfixtures";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override TournamentFixturesData Map(XElement root) => new()
    {
        TournamentId = root.OptLong("TournamentId"),
        Season = root.OptInt("Season"),
        Matches = root.List("Matches", "Match", MapMatch)
    };

    // The sample has no matches: the match elements follow the CHPP documentation, all read leniently.
    private static TournamentFixturesMatch MapMatch(XElement m) => new()
    {
        MatchId = m.OptLong("MatchId"),
        HomeTeamId = m.OptLong("HomeTeamId"),
        HomeTeamName = m.OptStr("HomeTeamName"),
        AwayTeamId = m.OptLong("AwayTeamId"),
        AwayTeamName = m.OptStr("AwayTeamName"),
        MatchDate = m.OptDate("MatchDate"),
        Group = m.OptInt("Group"),
        MatchRound = m.OptInt("MatchRound"),
        HomeGoals = m.OptInt("HomeGoals"),
        AwayGoals = m.OptInt("AwayGoals"),
        Status = m.OptInt("Status")
    };
}
