using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Challenges.V1_6;

/// <summary>Parser for challenges 1.6.</summary>
public sealed class ChallengesParser : ChppParser<ChallengesData>
{
    /// <inheritdoc/>
    public override string FileName => "challenges";

    /// <inheritdoc/>
    public override string Version => "1.6";

    /// <inheritdoc/>
    protected override ChallengesData Map(XElement root) => new()
    {
        Teams = root.Items("Team", MapTeam)
    };

    private static ChallengesTeam MapTeam(XElement t) => new()
    {
        TeamId = t.Long("TeamID"),
        TeamName = t.OptStr("TeamName"),
        ChallengesByMe = t.List("ChallengesByMe", "Challenge", MapChallenge),
        OffersByOthers = t.List("OffersByOthers", "Challenge", MapChallenge)
    };

    private static ChallengesChallenge MapChallenge(XElement c) => new()
    {
        TrainingMatchId = c.Long("TrainingMatchID"),
        MatchTime = c.OptDate("MatchTime"),
        FriendlyType = c.OptInt("FriendlyType"),
        Opponent = c.OptChild("Opponent") is { } o && o.OptLong("TeamID") is { } teamId
            ? new ChallengesOpponent(teamId, o.OptStr("TeamName"), o.OptStr("LogoURL"))
            : null,
        Arena = c.OptChild("Arena") is { } a && a.OptLong("ArenaID") is { } arenaId
            ? new ChallengesArena(arenaId, a.OptStr("ArenaName"))
            : null,
        Country = c.OptChild("Country") is { } k && k.OptInt("CountryID") is { } countryId
            ? new ChallengesCountry(countryId, k.OptStr("CountryName"))
            : null,
        IsAgreed = c.OptBool("IsAgreed")
    };
}
