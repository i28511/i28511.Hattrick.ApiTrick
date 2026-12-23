using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Players;
using i28511.Hattrick.ApiTrick.Files.Players.V2_8;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class PlayersTests
{
    private const string Sample = "players-2.8";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<PlayersParser, PlayersData>(Sample);

        data.TeamId.Should().Be(1000002);
        data.TeamName.Should().Be("Example FC");
        data.IsYouth.Should().BeFalse();
        data.ActionType.Should().Be("view");
        data.IsPlayingMatch.Should().BeFalse();
        data.Players.Should().HaveCount(19);

        var first = data.Players[0];
        first.PlayerId.Should().Be(475253790);
        first.FirstName.Should().Be("Zekai");
        first.NickName.Should().BeNull();
        first.LastName.Should().Be("Lirik");
        first.Age.Should().Be(29);
        first.AgeDays.Should().Be(102);
        first.ArrivalDate.Should().Be(new DateTime(2023, 3, 8, 11, 42, 0));
        first.Tsi.Should().Be(140170);
        first.Salary.Should().Be(253560m);
        first.IsAbroad.Should().BeTrue();
        first.MotherClubBonus.Should().BeFalse();
        first.Agreeability.Should().Be(PlayerAgreeability.PleasantGuy);
        first.Specialty.Should().Be(SpecialtyType.Technical);
        first.CountryId.Should().Be(31);
        first.PlaymakerSkill.Should().Be(14);
        first.DefenderSkill.Should().Be(13);
        first.SetPiecesSkill.Should().Be(3);
        first.PlayerCategory.Should().Be(PlayerCategory.NoCategory);
        first.InjuryLevel.Should().BeNull("-1 means not injured");
        first.TrainerData.Should().BeNull();
        first.LastMatch.Should().BeNull();

        data.Players.Single(p => p.PlayerId == 458046083).InjuryLevel.Should().Be(3);

        var coach = data.Players.Single(p => p.TrainerData is not null);
        coach.PlayerId.Should().Be(454711769);
        coach.TrainerData!.TrainerType.Should().Be(1);
        coach.TrainerData.TrainerSkillLevel.Should().Be(4);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<PlayersParser, PlayersData>(Sample,
            "InjuryLevel", "StaminaSkill", "KeeperSkill", "PlaymakerSkill", "OwnerNotes", "TrainerData", "Salary", "IsYouth");

        data.IsYouth.Should().BeNull();
        data.Players.Should().HaveCount(19).And.OnlyContain(p =>
            p.InjuryLevel == null && p.StaminaSkill == null && p.KeeperSkill == null && p.PlaymakerSkill == null
            && p.TrainerData == null && p.Salary == null);
        data.Players[0].ScorerSkill.Should().Be(7);
    }

    [Fact]
    public void Parses_LastMatch_WhenIncluded()
    {
        var document = Samples.Load(Sample);
        document.Descendants("Player").First().Add(new XElement("LastMatch",
            new XElement("Date", "2026-12-20 20:00:00"),
            new XElement("MatchId", "776092189"),
            new XElement("PositionCode", "103"),
            new XElement("PlayedMinutes", "90"),
            new XElement("Rating", "3.5"),
            new XElement("RatingEndOfGame", "3")));

        var match = new PlayersParser().Parse(document).Players[0].LastMatch!;

        match.Date.Should().Be(new DateTime(2026, 12, 20, 20, 0, 0));
        match.MatchId.Should().Be(776092189);
        match.PositionCode.Should().Be(103);
        match.PlayedMinutes.Should().Be(90);
        match.Rating.Should().Be(3.5m);
        match.RatingEndOfGame.Should().Be(3m);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddPlayersFile());

        var data = await sp.GetRequiredService<IPlayersProvider>().GetPlayersAsync(new GetPlayersRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 1000002,
            ActionType = PlayersActionTypes.ViewOldies,
            IncludeMatchInfo = true
        });

        data.Players.Should().HaveCount(19);
        chpp.Last.Query.Should().Contain("file", "players").And.Contain("version", "2.8")
            .And.Contain("teamID", "1000002").And.Contain("actionType", "viewOldies")
            .And.Contain("includeMatchInfo", "true")
            .And.NotContainKey("orderBy");
    }
}
