using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables.V1_1;

/// <summary>Parser for tournamentleaguetables 1.1.</summary>
public sealed class TournamentLeagueTablesParser : ChppParser<TournamentLeagueTablesData>
{
    /// <inheritdoc/>
    public override string FileName => "tournamentleaguetables";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override TournamentLeagueTablesData Map(XElement root) => new()
    {
        TournamentId = root.OptLong("TournamentId"),
        Season = root.OptInt("Season"),
        Tables = root.List("TournamentLeagueTables", "TournamentLeagueTable", t => new TournamentLeagueTablesTable
        {
            GroupId = t.Int("GroupId"),
            Teams = t.List("Teams", "Team", MapTeam)
        })
    };

    // The sample only has empty groups: the team elements follow the CHPP documentation, all read leniently.
    private static TournamentLeagueTablesTeam MapTeam(XElement t) => new()
    {
        TeamId = t.Long("TeamId"),
        TeamName = t.OptStr("TeamName"),
        Position = t.OptInt("Position"),
        Points = t.OptInt("Points"),
        MatchesPlayed = t.OptInt("MatchesPlayed") ?? t.OptInt("Matches"),
        GoalsFor = t.OptInt("GoalsFor"),
        GoalsAgainst = t.OptInt("GoalsAgainst"),
        Won = t.OptInt("Won"),
        Draws = t.OptInt("Draws"),
        Lost = t.OptInt("Lost")
    };
}
