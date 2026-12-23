using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails.V1_4;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class YouthPlayerDetailsTests
{
    private const string Sample = "youthplayerdetails-1.4";

    [Fact]
    public void Parses_RealSample()
    {
        var player = Samples.Parse<YouthPlayerDetailsParser, YouthPlayerDetailsData>(Sample).YouthPlayer;

        player.YouthPlayerId.Should().Be(428140355);
        player.FirstName.Should().Be("Albano");
        player.NickName.Should().BeNull();
        player.LastName.Should().Be("Zúquete");
        player.Age.Should().Be(17);
        player.AgeDays.Should().Be(11);
        player.GenderId.Should().Be(1);
        player.ArrivalDate.Should().Be(new DateTime(2026, 6, 20, 22, 4, 0));
        player.CanBePromotedIn.Should().Be(-11);
        player.PlayerNumber.Should().Be(100);
        player.Statement.Should().BeNull();
        player.NativeCountryId.Should().Be(23);
        player.NativeCountryName.Should().Be("Portugal");
        player.Cards.Should().Be(0);
        player.InjuryLevel.Should().Be(-1);
        player.Specialty.Should().Be(Enums.SpecialtyType.None);
        player.CareerGoals.Should().Be(1);
        player.CareerHattricks.Should().Be(0);
        player.LeagueGoals.Should().Be(0);
        player.FriendlyGoals.Should().Be(0);

        var team = player.OwningYouthTeam!;
        team.YouthTeamId.Should().Be(1000004);
        team.YouthTeamName.Should().Be("Example Youth");
        team.YouthTeamLeagueId.Should().Be(792287);
        team.UserId.Should().Be(1000001);
        team.SeniorTeamId.Should().Be(1000002);
        team.SeniorTeamName.Should().Be("Example FC");

        var skills = player.Skills!;
        skills.Keeper.Should().Be(new YouthPlayerDetailsSkill { Value = null, IsAvailable = false, Max = 7, IsMaxAvailable = true });
        skills.Defender!.Max.Should().Be(3);
        skills.Playmaker.Should().Be(new YouthPlayerDetailsSkill
        {
            Value = 1, IsAvailable = true, IsMaxReached = true, Max = 1, IsMaxAvailable = true
        });
        skills.Winger!.Value.Should().Be(1);
        skills.Passing!.Value.Should().Be(1);
        skills.Passing.IsMaxReached.Should().BeFalse();
        skills.Passing.Max.Should().Be(2);
        skills.Scorer.Should().Be(new YouthPlayerDetailsSkill());
        skills.SetPieces!.Value.Should().Be(3);
        skills.SetPieces.Max.Should().Be(3);

        player.ScoutCall.Should().BeNull();
        player.LastMatch.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var player = Samples.ParseWithout<YouthPlayerDetailsParser, YouthPlayerDetailsData>(Sample,
            "Age", "AgeDays", "ArrivalDate", "NativeCountryID", "Specialty", "OwningYouthTeam", "PlayerSkills").YouthPlayer;

        player.YouthPlayerId.Should().Be(428140355);
        player.Age.Should().BeNull();
        player.ArrivalDate.Should().BeNull();
        player.NativeCountryId.Should().BeNull();
        player.Specialty.Should().BeNull();
        player.OwningYouthTeam.Should().BeNull();
        player.Skills.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingSkillElements()
    {
        var skills = Samples.ParseWithout<YouthPlayerDetailsParser, YouthPlayerDetailsData>(Sample,
            "KeeperSkill", "KeeperSkillMax", "WingerSkillMax").YouthPlayer.Skills!;

        skills.Keeper.Should().BeNull();
        skills.Winger!.Value.Should().Be(1);
        skills.Winger.Max.Should().BeNull();
        skills.Winger.IsMaxAvailable.Should().BeFalse();
    }

    [Fact]
    public void Parses_ScoutCallAndLastMatch()
    {
        var document = Samples.Load(Sample);
        document.Descendants("YouthPlayer").Single().Add(ScoutCallXml(), LastMatchXml());

        var player = new YouthPlayerDetailsParser().Parse(document).YouthPlayer;
        AssertScoutCall(player.ScoutCall);
        AssertLastMatch(player.LastMatch);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddYouthPlayerDetailsFile());

        var data = await sp.GetRequiredService<IYouthPlayerDetailsProvider>().GetYouthPlayerDetailsAsync(new GetYouthPlayerDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            YouthPlayerId = 428140355,
            ShowScoutCall = true
        });

        data.YouthPlayer.YouthPlayerId.Should().Be(428140355);
        chpp.Last.Query.Should().Contain("file", "youthplayerdetails").And.Contain("version", "1.4")
            .And.Contain("youthPlayerId", "428140355").And.Contain("showScoutCall", "true")
            .And.NotContainKey("showLastMatch").And.NotContainKey("actionType");
    }

    internal static XElement ScoutCallXml() => new("ScoutCall",
        new XElement("Scout", new XElement("ScoutId", "55"), new XElement("ScoutName", "Scout Two")),
        new XElement("ScoutingRegionID", "666"),
        new XElement("ScoutComments",
            new XElement("ScoutComment",
                new XElement("CommentText", "He is a talent."),
                new XElement("CommentType", "1"),
                new XElement("CommentSkillType", "3"),
                new XElement("CommentSkillLevel", "5")),
            new XElement("ScoutComment", new XElement("CommentText", "Second."))));

    internal static XElement LastMatchXml() => new("LastMatch",
        new XElement("Date", "2026-12-16 13:00:00"),
        new XElement("YouthMatchID", "147576570"),
        new XElement("PositionCode", "103"),
        new XElement("PlayedMinutes", "90"),
        new XElement("Rating", "3.5"));

    internal static void AssertScoutCall(YouthPlayerDetailsScoutCall? call)
    {
        call!.ScoutId.Should().Be(55);
        call.ScoutName.Should().Be("Scout Two");
        call.ScoutingRegionId.Should().Be(666);
        call.Comments.Should().HaveCount(2);
        call.Comments[0].Should().Be(new YouthPlayerDetailsScoutComment("He is a talent.", 1, 3, 5));
        call.Comments[1].CommentType.Should().BeNull();
    }

    internal static void AssertLastMatch(YouthPlayerDetailsLastMatch? match) =>
        match.Should().Be(new YouthPlayerDetailsLastMatch(new DateTime(2026, 12, 16, 13, 0, 0), 147576570, 103, 90, 3.5m));
}
