using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.HofPlayers;
using i28511.Hattrick.ApiTrick.Files.HofPlayers.V1_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class HofPlayersTests
{
    private const string Sample = "hofplayers-1.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<HofPlayersParser, HofPlayersData>(Sample);

        data.Players.Should().HaveCount(15);
        var p = data.Players[0];
        p.PlayerId.Should().Be(370096121);
        p.FirstName.Should().Be("António Norberto");
        p.NickName.Should().BeNull();
        p.LastName.Should().Be("Conceição Neves");
        p.Age.Should().Be(63);
        p.NextBirthday.Should().Be(new DateTime(2027, 3, 18));
        p.CountryId.Should().Be(23);
        p.ArrivalDate.Should().Be(new DateTime(2012, 12, 19, 11, 13, 0));
        p.ExpertType.Should().Be(15);
        p.HofDate.Should().Be(new DateTime(2022, 4, 17, 4, 3, 0));
        p.HofAge.Should().Be(47);
        p.MatchesInClub.Should().Be(466);
        p.BestPerformanceValue.Should().Be(11m);
        p.NoOfTimesTrainingMatchHero.Should().Be(40);
        p.FaithfulToTheClub.Should().Be(3406);
        p.NoOfCleanSheet.Should().Be(1);
        data.Players[1].BestPerformanceValue.Should().Be(11.5m);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<HofPlayersParser, HofPlayersData>(Sample, "NickName", "HofDate", "BestPerformanceValue", "NoOfCleanSheet");

        data.Players.Should().HaveCount(15).And.OnlyContain(p => p.HofDate == null && p.BestPerformanceValue == null && p.NoOfCleanSheet == null);
        Samples.ParseWithout<HofPlayersParser, HofPlayersData>(Sample, "PlayerList").Players.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddHofPlayersFile());
        var provider = sp.GetRequiredService<IHofPlayersProvider>();

        await provider.GetHofPlayersAsync(new GetHofPlayersRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 83901 });
        chpp.Last.Query.Should().Contain("file", "hofplayers").And.Contain("version", "1.3").And.Contain("teamID", "83901");

        await provider.GetHofPlayersAsync(new GetHofPlayersRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().Contain("file", "hofplayers").And.NotContainKey("teamID");
    }
}
