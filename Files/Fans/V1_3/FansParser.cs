using System.Xml.Linq;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Fans.V1_3;

/// <summary>Parser for fans 1.3.</summary>
public sealed class FansParser : ChppParser<FansData>
{
    /// <inheritdoc/>
    public override string FileName => "fans";

    /// <inheritdoc/>
    public override string Version => "1.3";

    /// <inheritdoc/>
    protected override FansData Map(XElement root)
    {
        var team = root.Child("Team");
        return new FansData
        {
            TeamId = team.Long("TeamID"),
            FanclubId = team.OptLong("FanclubId"),
            FanclubName = team.OptStr("FanclubName"),
            FanMood = team.OptInt("FanMood"),
            Members = team.OptInt("Members"),
            FanSeasonExpectation = team.OptInt("FanSeasonExpectation"),
            PlayedMatches = team.List("PlayedMatches", "Match", MapMatch),
            UpcomingMatches = team.List("UpcomingMatches", "Match", MapMatch)
        };
    }

    private static FansMatch MapMatch(XElement m) => new()
    {
        MatchId = m.Long("MatchID"),
        HomeTeamId = m.OptChild("HomeTeam")?.OptLong("HomeTeamID"),
        HomeTeamName = m.OptChild("HomeTeam")?.OptStr("HomeTeamName"),
        AwayTeamId = m.OptChild("AwayTeam")?.OptLong("AwayTeamID"),
        AwayTeamName = m.OptChild("AwayTeam")?.OptStr("AwayTeamName"),
        MatchDate = m.OptDate("MatchDate"),
        MatchType = m.OptEnum<MatchType>("MatchType"),
        HomeGoals = m.OptInt("HomeGoals"),
        AwayGoals = m.OptInt("AwayGoals"),
        FanMatchExpectation = m.OptInt("FanMatchExpectation"),
        FanMoodAfterMatch = m.OptInt("FanMoodAfterMatch"),
        Weather = m.OptEnum<FansWeather>("Weather"),
        SoldSeats = m.OptInt("SoldSeats")
    };
}
