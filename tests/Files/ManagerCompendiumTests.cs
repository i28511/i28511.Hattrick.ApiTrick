using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.ManagerCompendium;
using i28511.Hattrick.ApiTrick.Files.ManagerCompendium.V1_8;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class ManagerCompendiumTests
{
    private const string Sample = "managercompendium-1.8";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<ManagerCompendiumParser, ManagerCompendiumData>(Sample);

        data.UserId.Should().Be(1000001);
        data.LoginName.Should().Be("example_user");
        data.SupporterTier.Should().Be("none");
        data.LastLogins.Should().HaveCount(6);
        data.LastLogins[0].Time.Should().Be(new DateTime(2026, 12, 23, 2, 30, 36));
        data.LastLogins[0].Ip.Should().Be("148.69.***.***");
        data.LastLogins[0].Raw.Should().Be("2026-12-23 02:30:36 : 148.69.***.***");
        data.Language.Should().Be(new ManagerCompendiumRef(11, "Português"));
        data.Country.Should().Be(new ManagerCompendiumRef(23, "Portugal"));
        data.Currency!.CurrencyName.Should().Be("€");
        data.Currency.CurrencyRate.Should().Be(10m);
        data.HasManagerLicense.Should().BeTrue();
        var team = data.Teams.Should().ContainSingle().Subject;
        team.TeamId.Should().Be(1000002);
        team.TeamName.Should().Be("Example FC");
        team.GenderId.Should().Be(1);
        team.LeagueSystemId.Should().Be(1);
        team.Arena.Should().Be(new ManagerCompendiumRef(1000003, "Example Arena"));
        team.League.Should().Be(new ManagerCompendiumRef(25, "Portugal"));
        team.Season.Should().Be(84);
        team.Country.Should().Be(new ManagerCompendiumRef(23, "Portugal"));
        team.LeagueLevelUnit.Should().Be(new ManagerCompendiumRef(3775, "IV.50"));
        team.Region.Should().Be(new ManagerCompendiumRef(666, "Açores"));
        team.YouthTeam!.YouthTeamId.Should().Be(1000004);
        team.YouthTeam.YouthTeamName.Should().Be("Example Youth");
        team.YouthTeam.YouthLeague.Should().Be(new ManagerCompendiumRef(792287, "Barrabases Cup XV"));
        data.NationalTeamCoach.Should().BeEmpty();
        data.NationalTeamAssistant.Should().BeEmpty();
        data.Avatar!.BackgroundImage.Should().Be("/Img/Avatar/backgrounds/card1.png");
        data.Avatar.Layers.Should().HaveCount(8);
        data.Avatar.Layers[5].Should().Be(new ManagerCompendiumAvatarLayer(20, 56, "/Img/Avatar/goatees/g1.png"));
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<ManagerCompendiumParser, ManagerCompendiumData>(
            Sample, "LastLogins", "Currency", "YouthTeam", "Avatar", "NationalTeamCoach", "Region", "HasManagerLicense");

        data.LastLogins.Should().BeEmpty();
        data.Currency.Should().BeNull();
        data.Avatar.Should().BeNull();
        data.HasManagerLicense.Should().BeNull();
        data.NationalTeamCoach.Should().BeEmpty();
        data.Teams.Single().YouthTeam.Should().BeNull();
        data.Teams.Single().Region.Should().BeNull();
    }

    [Fact]
    public void Parses_InsertedNationalTeams()
    {
        var document = Samples.Load(Sample);
        document.Descendants("NationalTeamCoach").Single().Add(new XElement("NationalTeam",
            new XElement("NationalTeamId", "3038"), new XElement("NationalTeamName", "Portugal")));
        document.Descendants("NationalTeamAssistant").Single().Add(new XElement("NationalTeam",
            new XElement("NationalTeamId", "3100"), new XElement("NationalTeamName", "Portugal U21")));

        var data = new ManagerCompendiumParser().Parse(document);

        data.NationalTeamCoach.Should().Equal(new ManagerCompendiumRef(3038, "Portugal"));
        data.NationalTeamAssistant.Should().Equal(new ManagerCompendiumRef(3100, "Portugal U21"));
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddManagerCompendiumFile());
        var provider = sp.GetRequiredService<IManagerCompendiumProvider>();

        await provider.GetManagerCompendiumAsync(new GetManagerCompendiumRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, UserId = 1000001 });
        chpp.Last.Query.Should().Contain("file", "managercompendium").And.Contain("version", "1.8").And.Contain("userId", "1000001");

        await provider.GetManagerCompendiumAsync(new GetManagerCompendiumRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().Contain("file", "managercompendium").And.NotContainKey("userId");
    }
}
