using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.CupMatches;
using i28511.Hattrick.ApiTrick.Files.CupMatches.V1_4;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class CupMatchesTests
{
    private const string Sample = "cupmatches-1.4";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<CupMatchesParser, CupMatchesData>(Sample);

        data.CupId.Should().Be(663);
        data.CupSeason.Should().Be(84);
        data.CupRound.Should().Be(4);
        data.CupName.Should().Be("Taça Challenger Rubi de Portugal");
        data.Matches.Should().HaveCount(256);
        var first = data.Matches[0];
        first.MatchId.Should().Be(776416090);
        first.MatchDate.Should().Be(new DateTime(2026, 12, 16, 22, 15, 0));
        first.HomeTeam.Should().Be(new CupMatchesTeam(864051, "Farunhos FC"));
        first.AwayTeam.Should().Be(new CupMatchesTeam(1886283, "Rissól de Camarão F.C."));
        first.MatchResult.Should().Be(new CupMatchesResult(0, 1));
        data.Matches[^1].MatchId.Should().Be(776416345);
        data.Matches.Should().OnlyContain(m => m.MatchResult != null);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<CupMatchesParser, CupMatchesData>(Sample, "CupName", "MatchDate", "AwayTeam", "MatchResult");

        data.CupName.Should().BeNull();
        data.Matches.Should().HaveCount(256).And.OnlyContain(m => m.MatchDate == null && m.AwayTeam == null && m.MatchResult == null && m.HomeTeam != null);
        Samples.ParseWithout<CupMatchesParser, CupMatchesData>(Sample, "MatchList").Matches.Should().BeEmpty();
    }

    [Fact]
    public void UnavailableResult_IsNull()
    {
        var document = Samples.Load(Sample);
        var result = document.Descendants("MatchResult").First();
        result.SetAttributeValue("Available", "False");
        result.RemoveNodes();

        new CupMatchesParser().Parse(document).Matches[0].MatchResult.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddCupMatchesFile());

        await sp.GetRequiredService<ICupMatchesProvider>().GetCupMatchesAsync(new GetCupMatchesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            CupId = 663,
            CupRound = 4,
            StartAfterMatchId = 776416090
        });

        chpp.Last.Query.Should().Contain("file", "cupmatches").And.Contain("version", "1.4")
            .And.Contain("cupID", "663").And.Contain("cupRound", "4").And.Contain("startAfterMatchID", "776416090");
        chpp.Last.Query.Should().NotContainKey("season");
    }
}
