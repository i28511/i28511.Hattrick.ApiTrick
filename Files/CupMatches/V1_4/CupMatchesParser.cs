using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.CupMatches.V1_4;

/// <summary>Parser for cupmatches 1.4.</summary>
public sealed class CupMatchesParser : ChppParser<CupMatchesData>
{
    /// <inheritdoc/>
    public override string FileName => "cupmatches";

    /// <inheritdoc/>
    public override string Version => "1.4";

    /// <inheritdoc/>
    protected override CupMatchesData Map(XElement root)
    {
        var cup = root.Child("Cup");
        return new CupMatchesData
        {
            CupId = cup.Long("CupID"),
            CupSeason = cup.OptInt("CupSeason"),
            CupRound = cup.OptInt("CupRound"),
            CupName = cup.OptStr("CupName"),
            Matches = cup.List("MatchList", "Match", MapMatch)
        };
    }

    private static CupMatchesMatch MapMatch(XElement m) => new()
    {
        MatchId = m.Long("MatchID"),
        MatchDate = m.OptDate("MatchDate"),
        HomeTeam = Team(m.OptChild("HomeTeam")),
        AwayTeam = Team(m.OptChild("AwayTeam")),
        MatchResult = m.OptChild("MatchResult") is { } r && r.IsAvailable()
            ? new CupMatchesResult(r.OptInt("HomeGoals"), r.OptInt("AwayGoals"))
            : null
    };

    private static CupMatchesTeam? Team(XElement? t) =>
        t?.OptLong("TeamId") is { } id ? new CupMatchesTeam(id, t.OptStr("TeamName")) : null;
}
