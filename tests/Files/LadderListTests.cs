using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.LadderList;
using i28511.Hattrick.ApiTrick.Files.LadderList.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class LadderListTests
{
    private const string Sample = "ladderlist-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<LadderListParser, LadderListData>(Sample);

        data.Ladders.Should().HaveCount(2);
        var first = data.Ladders[0];
        first.LadderId.Should().Be(1258067);
        first.Name.Should().Be("Início de Época 75");
        first.Position.Should().Be(232);
        first.NextMatchDate.Should().Be(new DateTime(2025, 8, 25, 9, 56, 0));
        first.Wins.Should().Be(15);
        first.Lost.Should().Be(26);
        data.Ladders[1].LadderId.Should().Be(1255896);
        data.Ladders[1].Name.Should().Be("Açores");
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<LadderListParser, LadderListData>(Sample, "Name", "NextMatchDate", "Wins");

        data.Ladders.Should().HaveCount(2).And.OnlyContain(l => l.Name == null && l.NextMatchDate == null && l.Wins == null);
        Samples.ParseWithout<LadderListParser, LadderListData>(Sample, "Ladders").Ladders.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddLadderListFile());

        await sp.GetRequiredService<ILadderListProvider>().GetLadderListAsync(new GetLadderListRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret
        });

        chpp.Last.Query.Should().Contain("file", "ladderlist").And.Contain("version", "1.0");
    }
}
