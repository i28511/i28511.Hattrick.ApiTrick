using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.PlayerDetails;
using i28511.Hattrick.ApiTrick.Files.PlayerDetails.V3_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class PlayerDetailsTests
{
    private const string Sample = "playerdetails-3.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<PlayerDetailsParser, PlayerDetailsData>(Sample);

        data.IsPlayingMatch.Should().BeFalse();
        var p = data.Player;
        p.PlayerId.Should().Be(475253790);
        p.FirstName.Should().Be("Zekai");
        p.LastName.Should().Be("Lirik");
        p.NickName.Should().BeNull();
        p.PlayerNumber.Should().Be(3);
        p.PlayerCategory.Should().Be(PlayerCategory.NoCategory);
        p.NextBirthDay.Should().Be(new DateTime(2027, 1, 2, 11, 40, 0));
        p.InjuryLevel.Should().BeNull("-1 means not injured");
        p.PlayerLanguage.Should().Be("Türkçe");
        p.PlayerLanguageId.Should().Be(19);
        p.TrainerData.Should().BeNull("the element is empty");
        p.OwningTeam.Should().Be(new PlayerDetailsOwningTeam(1000002, "Example FC", 25));
        p.Salary.Should().Be(253560m);
        p.IsAbroad.Should().BeTrue();
        p.Aggressiveness.Should().Be(PlayerAggressiveness.Fiery);
        p.Honesty.Should().Be(PlayerHonesty.Dishonest);
        p.MotherClub.Should().Be(new PlayerDetailsTeam(1963392, "Beşiktaş.FK"));
        p.Specialty.Should().Be(SpecialtyType.Technical);
        p.NativeCountryId.Should().Be(31);
        p.NativeLeagueId.Should().Be(32);
        p.NativeLeagueName.Should().Be("Türkiye");
        p.Tsi.Should().Be(140170);
        p.PlayerSkills!.PlaymakerSkill.Should().Be(14);
        p.PlayerSkills.KeeperSkill.Should().Be(1);
        p.PlayerSkills.SetPiecesSkill.Should().Be(3);
        p.MatchesCurrentTeam.Should().Be(300);
        p.CareerGoals.Should().Be(35);
        p.TransferListed.Should().BeFalse();
        p.TransferDetails.Should().BeNull();
        p.TransferCompareAverage.Should().Be(20179000m);
        p.TransferCompareAverageDate.Should().Be(new DateTime(2026, 9, 12, 4, 32, 0));
        p.Trophies.Should().BeEmpty();
        p.LastMatch.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<PlayerDetailsParser, PlayerDetailsData>(Sample,
            "PlayerSkills", "InjuryLevel", "MotherClub", "OwningTeam", "TrophyList", "Salary", "IsPlayingMatch");

        data.IsPlayingMatch.Should().BeNull();
        data.Player.PlayerSkills.Should().BeNull();
        data.Player.InjuryLevel.Should().BeNull();
        data.Player.MotherClub.Should().BeNull();
        data.Player.OwningTeam.Should().BeNull();
        data.Player.Trophies.Should().BeEmpty();
        data.Player.Salary.Should().BeNull();
    }

    [Fact]
    public void Parses_TransferDetails_TrophiesAndTrainer_WhenPresent()
    {
        var document = Samples.Load(Sample);
        var player = document.Root!.Element("Player")!;
        player.Element("InjuryLevel")!.Value = "0";
        player.Element("TrainerData")!.Add(new XElement("TrainerType", "2"), new XElement("TrainerSkillLevel", "5"));
        player.Element("TransferDetails")!.Add(
            new XElement("AskingPrice", "1000000"),
            new XElement("Deadline", "2026-12-24 20:00:00"),
            new XElement("HighestBid", "1200000"),
            new XElement("BidderTeam", new XElement("TeamID", "123"), new XElement("TeamName", "Bidder FC")));
        player.Element("TrophyList")!.Add(new XElement("Trophy",
            new XElement("TrophyTypeId", "1"),
            new XElement("TrophySeason", "83"),
            new XElement("LeagueLevel", "5"),
            new XElement("LeagueLevelUnitId", "9953"),
            new XElement("LeagueLevelUnitName", "V.187"),
            new XElement("GainedDate", "2026-10-31 01:37:00"),
            new XElement("ImageUrl", "/Img/Trophy.png")));

        var p = new PlayerDetailsParser().Parse(document).Player;

        p.InjuryLevel.Should().Be(0, "0 means bruised");
        p.TrainerData.Should().Be(new PlayerDetailsTrainerData(2, 5));
        p.TransferDetails!.AskingPrice.Should().Be(1000000m);
        p.TransferDetails.Deadline.Should().Be(new DateTime(2026, 12, 24, 20, 0, 0));
        p.TransferDetails.HighestBid.Should().Be(1200000m);
        p.TransferDetails.BidderTeam.Should().Be(new PlayerDetailsTeam(123, "Bidder FC"));
        var trophy = p.Trophies.Should().ContainSingle().Subject;
        trophy.TrophySeason.Should().Be(83);
        trophy.LeagueLevelUnitId.Should().Be(9953);
        trophy.GainedDate.Should().Be(new DateTime(2026, 10, 31, 1, 37, 0));
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddPlayerDetailsFile());

        await sp.GetRequiredService<IPlayerDetailsProvider>().GetPlayerDetailsAsync(new GetPlayerDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            PlayerId = 475253790
        });

        chpp.Last.Query.Should().Contain("file", "playerdetails").And.Contain("version", "3.3")
            .And.Contain("playerID", "475253790").And.Contain("actionType", "view")
            .And.NotContainKey("includeMatchInfo");
    }
}
