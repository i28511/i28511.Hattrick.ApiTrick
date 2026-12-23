using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.HofPlayers.V1_3;

/// <summary>Parser for hofplayers 1.3.</summary>
public sealed class HofPlayersParser : ChppParser<HofPlayersData>
{
    /// <inheritdoc/>
    public override string FileName => "hofplayers";

    /// <inheritdoc/>
    public override string Version => "1.3";

    /// <inheritdoc/>
    protected override HofPlayersData Map(XElement root) => new()
    {
        Players = root.List("PlayerList", "Player", p => new HofPlayersPlayer
        {
            PlayerId = p.Long("PlayerId"),
            FirstName = p.OptStr("FirstName"),
            NickName = p.OptStr("NickName"),
            LastName = p.OptStr("LastName"),
            Age = p.OptInt("Age"),
            NextBirthday = p.OptDate("NextBirthday"),
            CountryId = p.OptInt("CountryID"),
            ArrivalDate = p.OptDate("ArrivalDate"),
            ExpertType = p.OptInt("ExpertType"),
            HofDate = p.OptDate("HofDate"),
            HofAge = p.OptInt("HofAge"),
            MatchesInClub = p.OptInt("MatchesInClub"),
            BestPerformanceValue = p.OptDecimal("BestPerformanceValue"),
            NoOfTimesTrainingMatchHero = p.OptInt("NoOfTimesTrainingMatchHero"),
            FaithfulToTheClub = p.OptInt("FaithfulToTheClub"),
            NoOfCleanSheet = p.OptInt("NoOfCleanSheet")
        })
    };
}
