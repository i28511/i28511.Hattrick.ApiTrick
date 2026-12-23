using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.AllianceDetails;
using i28511.Hattrick.ApiTrick.Files.AllianceDetails.V1_5;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class AllianceDetailsTests
{
    private const string Sample = "alliancedetails-1.5";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<AllianceDetailsParser, AllianceDetailsData>(Sample);

        data.ActionType.Should().Be("view");
        data.UserSupporterTier.Should().Be("none");
        var a = data.Alliance;
        a.AllianceId.Should().Be(120091);
        a.AllianceName.Should().Be("Federação Máfia de Portugal");
        a.Abbreviation.Should().Be("FMP");
        a.Description.Should().StartWith("Fundada em 7 de Julho de 2024.");
        a.LogoUrl.Should().EndWith("120091.png");
        a.TopRole.Should().Be("Lobo");
        a.TopUserId.Should().Be(0);
        a.TopLoginName.Should().BeNull();
        a.CreationDate.Should().Be(new DateTime(2024, 7, 7, 16, 59, 59));
        a.HomePageUrl.Should().BeNull();
        a.NumberOfMembers.Should().Be(14);
        a.AwaitingRequests.Should().Be(4);
        a.Languages.Should().ContainSingle().Which.Should().Be(new AllianceDetailsLanguage(11, "Português"));
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<AllianceDetailsParser, AllianceDetailsData>(Sample,
            "ActionType", "Abbreviation", "LogoURL", "CreationDate", "NumberOfMembers", "Languages");

        data.ActionType.Should().BeNull();
        data.Alliance.Abbreviation.Should().BeNull();
        data.Alliance.LogoUrl.Should().BeNull();
        data.Alliance.CreationDate.Should().BeNull();
        data.Alliance.NumberOfMembers.Should().BeNull();
        data.Alliance.Languages.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddAllianceDetailsFile());

        await sp.GetRequiredService<IAllianceDetailsProvider>().GetAllianceDetailsAsync(new GetAllianceDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            ActionType = "view",
            AllianceId = 120091
        });

        chpp.Last.Query.Should().Contain("file", "alliancedetails").And.Contain("version", "1.5")
            .And.Contain("actionType", "view").And.Contain("allianceID", "120091");
        chpp.Last.Query.Should().NotContainKeys("onlyOnline", "pageIndex", "roleID");
    }
}
