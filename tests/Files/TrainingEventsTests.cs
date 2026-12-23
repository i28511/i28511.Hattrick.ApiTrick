using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.TrainingEvents;
using i28511.Hattrick.ApiTrick.Files.TrainingEvents.V1_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TrainingEventsTests
{
    private const string Sample = "trainingevents-1.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TrainingEventsParser, TrainingEventsData>(Sample);

        data.PlayerId.Should().Be(475253790);
        data.Events.Should().HaveCount(5);
        var first = data.Events![0];
        first.Index.Should().Be(0);
        first.EventDate.Should().Be(new DateTime(2026, 10, 1, 19, 3, 0));
        first.Skill.Should().Be(SkillType.Stamina);
        first.OldLevel.Should().Be(7);
        first.NewLevel.Should().Be(6);
        first.Season.Should().Be(83);
        first.MatchRound.Should().Be(11);
        first.DayNumber.Should().Be(1);
        data.Events[1].Skill.Should().Be(SkillType.Scoring);
        data.Events[4].Index.Should().Be(4);
        data.Events[4].Skill.Should().Be(SkillType.Passing);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TrainingEventsParser, TrainingEventsData>(Sample, "Season", "MatchRound", "DayNumber", "SkillID");

        data.Events.Should().HaveCount(5).And.OnlyContain(e => e.Season == null && e.MatchRound == null && e.Skill == null);

        Samples.ParseWithout<TrainingEventsParser, TrainingEventsData>(Sample, "TrainingEvents").Events.Should().BeEmpty();
    }

    [Fact]
    public void Unavailable_Events_AreNull()
    {
        var document = Samples.Load(Sample);
        var events = document.Descendants("TrainingEvents").Single();
        events.RemoveNodes();
        events.SetAttributeValue("Available", "False");

        new TrainingEventsParser().Parse(document).Events.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTrainingEventsFile());

        await sp.GetRequiredService<ITrainingEventsProvider>().GetTrainingEventsAsync(new GetTrainingEventsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            PlayerId = 475253790
        });

        chpp.Last.Query.Should().Contain("file", "trainingevents").And.Contain("version", "1.3")
            .And.Contain("playerID", "475253790");
    }
}
