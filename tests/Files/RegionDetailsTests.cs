using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.RegionDetails;
using i28511.Hattrick.ApiTrick.Files.RegionDetails.V1_2;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class RegionDetailsTests
{
    private const string Sample = "regiondetails-1.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<RegionDetailsParser, RegionDetailsData>(Sample);

        data.LeagueId.Should().Be(25);
        data.LeagueName.Should().Be("Portugal");
        data.Region.RegionId.Should().Be(666);
        data.Region.RegionName.Should().Be("Açores");
        data.Region.WeatherId.Should().Be(3);
        data.Region.TomorrowWeatherId.Should().Be(0);
        data.Region.NumberOfUsers.Should().Be(489);
        data.Region.NumberOfOnline.Should().Be(4);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<RegionDetailsParser, RegionDetailsData>(Sample, "LeagueName", "WeatherID", "TomorrowWeatherID", "NumberOfOnline");

        data.LeagueName.Should().BeNull();
        data.Region.RegionId.Should().Be(666);
        data.Region.WeatherId.Should().BeNull();
        data.Region.TomorrowWeatherId.Should().BeNull();
        data.Region.NumberOfOnline.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddRegionDetailsFile());
        var provider = sp.GetRequiredService<IRegionDetailsProvider>();

        await provider.GetRegionDetailsAsync(new GetRegionDetailsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, RegionId = 666 });
        chpp.Last.Query.Should().Contain("file", "regiondetails").And.Contain("version", "1.2").And.Contain("regionID", "666");

        await provider.GetRegionDetailsAsync(new GetRegionDetailsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("regionID");
    }
}
