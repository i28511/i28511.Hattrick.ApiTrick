using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerList;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerList.V1_4;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class YouthPlayerListTests
{
    private const string Sample = "youthplayerlist-1.4";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<YouthPlayerListParser, YouthPlayerListData>(Sample);

        data.Players.Should().HaveCount(18);
        var first = data.Players[0];
        first.YouthPlayerId.Should().Be(428140355);
        first.FirstName.Should().Be("Albano");
        first.NickName.Should().BeNull();
        first.LastName.Should().Be("Zúquete");
        first.GenderId.Should().Be(1);
        first.Age.Should().BeNull("the list action has no details");
        first.Skills.Should().BeNull();
        data.Players[^1].YouthPlayerId.Should().Be(434458380);
        data.Players[^1].LastName.Should().Be("Pinho");
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        Samples.ParseWithout<YouthPlayerListParser, YouthPlayerListData>(Sample, "NickName", "GenderID")
            .Players.Should().HaveCount(18).And.OnlyContain(p => p.GenderId == null && p.NickName == null);

        Samples.ParseWithout<YouthPlayerListParser, YouthPlayerListData>(Sample, "PlayerList")
            .Players.Should().BeEmpty();
    }

    [Fact]
    public void Parses_DetailsAction()
    {
        var document = Samples.Load(Sample);
        var skills = Samples.Load("youthplayerdetails-1.4").Descendants("PlayerSkills").Single();
        document.Descendants("YouthPlayer").First().Add(
            new XElement("Age", "17"),
            new XElement("AgeDays", "11"),
            new XElement("ArrivalDate", "2026-06-20 22:04:00"),
            new XElement("CanBePromotedIn", "-11"),
            new XElement("PlayerNumber", "7"),
            new XElement("Statement", "Hello"),
            new XElement("OwnerNotes", "Keep"),
            new XElement("PlayerCategoryID", "6"),
            new XElement("NativeCountryID", "23"),
            new XElement("Cards", "1"),
            new XElement("InjuryLevel", "0"),
            new XElement("Specialty", "2"),
            new XElement("CareerGoals", "4"),
            new XElement("CareerHattricks", "1"),
            new XElement("LeagueGoals", "2"),
            new XElement("FriendlyGoals", "1"),
            skills,
            YouthPlayerDetailsTests.ScoutCallXml(),
            YouthPlayerDetailsTests.LastMatchXml());

        var player = new YouthPlayerListParser().Parse(document).Players[0];
        player.Age.Should().Be(17);
        player.AgeDays.Should().Be(11);
        player.ArrivalDate.Should().Be(new DateTime(2026, 6, 20, 22, 4, 0));
        player.CanBePromotedIn.Should().Be(-11);
        player.PlayerNumber.Should().Be(7);
        player.Statement.Should().Be("Hello");
        player.OwnerNotes.Should().Be("Keep");
        player.PlayerCategory.Should().Be(Enums.PlayerCategory.Forward);
        player.NativeCountryId.Should().Be(23);
        player.Cards.Should().Be(1);
        player.InjuryLevel.Should().Be(0);
        player.Specialty.Should().Be(Enums.SpecialtyType.Quick);
        player.CareerGoals.Should().Be(4);
        player.CareerHattricks.Should().Be(1);
        player.LeagueGoals.Should().Be(2);
        player.FriendlyGoals.Should().Be(1);
        player.Skills!.Keeper!.Max.Should().Be(7);
        player.Skills.SetPieces!.Value.Should().Be(3);
        YouthPlayerDetailsTests.AssertScoutCall(player.ScoutCall);
        YouthPlayerDetailsTests.AssertLastMatch(player.LastMatch);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddYouthPlayerListFile());

        var data = await sp.GetRequiredService<IYouthPlayerListProvider>().GetYouthPlayerListAsync(new GetYouthPlayerListRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            ActionType = GetYouthPlayerListRequest.DetailsAction,
            ShowLastMatch = true
        });

        data.Players.Should().HaveCount(18);
        chpp.Last.Query.Should().Contain("file", "youthplayerlist").And.Contain("version", "1.4")
            .And.Contain("actionType", "details").And.Contain("showLastMatch", "true")
            .And.NotContainKey("showScoutCall").And.NotContainKey("youthTeamID");
    }

    [Fact]
    public async Task Provider_SendsYouthTeamId()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddYouthPlayerListFile());

        await sp.GetRequiredService<IYouthPlayerListProvider>().GetYouthPlayerListAsync(new GetYouthPlayerListRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            ActionType = GetYouthPlayerListRequest.DetailsAction,
            YouthTeamId = 1000004
        });

        chpp.Last.Query.Should().Contain("file", "youthplayerlist").And.Contain("version", "1.4")
            .And.Contain("actionType", "details").And.Contain("youthTeamID", "1000004");
    }
}
