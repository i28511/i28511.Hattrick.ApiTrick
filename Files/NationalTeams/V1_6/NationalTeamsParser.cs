using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.NationalTeams.V1_6;

/// <summary>Parser for nationalteams 1.6.</summary>
public sealed class NationalTeamsParser : ChppParser<NationalTeamsData>
{
    /// <inheritdoc/>
    public override string FileName => "nationalteams";

    /// <inheritdoc/>
    public override string Version => "1.6";

    /// <inheritdoc/>
    protected override NationalTeamsData Map(XElement root) => new()
    {
        UserSupporterTier = root.OptStr("UserSupporterTier"),
        LeagueOfficeType = root.OptEnum<NationalTeamsLeagueOfficeType>("LeagueOfficeTypeID"),
        NationalTeams = root.List("NationalTeams", "NationalTeam", t => new NationalTeamsTeam
        {
            NationalTeamId = t.Long("NationalTeamID"),
            NationalTeamName = t.OptStr("NationalTeamName"),
            Dress = t.OptStr("Dress"),
            RatingScores = t.OptInt("RatingScores"),
            LeagueId = t.OptLong("LeagueId") ?? t.OptLong("LeagueID")
        }),
        Cups = root.List("Cups", "Cup", c => new NationalTeamsCup
        {
            CupId = c.Long("CupID"),
            Teams = c.List("CupTeams", "CupTeam",
                t => new NationalTeamsCupTeam(t.Long("CupNationalTeamID"), t.OptStr("CupNationalTeamName")))
        })
    };
}
