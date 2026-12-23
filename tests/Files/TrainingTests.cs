using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Training;
using i28511.Hattrick.ApiTrick.Files.Training.V2_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TrainingTests
{
    private const string Sample = "training-2.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TrainingParser, TrainingData>(Sample);

        data.TeamId.Should().Be(1000002);
        data.TeamName.Should().Be("Example FC");
        data.TrainingLevel.Should().Be(100);
        data.NewTrainingLevel.Should().BeNull("the element is marked unavailable");
        data.TrainingType.Should().Be(TrainingType.Scoring);
        data.StaminaTrainingPart.Should().Be(10);
        data.LastTrainingTrainingType.Should().Be(TrainingType.Scoring);
        data.LastTrainingTrainingLevel.Should().Be(100);
        data.LastTrainingStaminaTrainingPart.Should().Be(10);
        data.Trainer.Should().Be(new TrainingTrainer(454711769, "Dinis Martins", new DateTime(2020, 8, 31, 2, 39, 0)));
        data.Morale.Should().Be(TeamSpirit.Furious);
        data.SelfConfidence.Should().Be(SelfConfidence.Poor);
        data.Experience442.Should().Be(3);
        data.Experience523.Should().Be(8);
        data.Experience253.Should().Be(10);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TrainingParser, TrainingData>(Sample, "Trainer", "Morale", "SelfConfidence", "Experience442", "TrainingType");

        data.Trainer.Should().BeNull();
        data.Morale.Should().BeNull();
        data.SelfConfidence.Should().BeNull();
        data.Experience442.Should().BeNull();
        data.TrainingType.Should().BeNull();
        data.TrainingLevel.Should().Be(100);
    }

    [Fact]
    public void Unavailable_Morale_IsNull()
    {
        var document = Samples.Load(Sample);
        document.Descendants("Morale").Single().SetAttributeValue("Available", "False");

        new TrainingParser().Parse(document).Morale.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTrainingFile());

        await sp.GetRequiredService<ITrainingProvider>().GetTrainingAsync(new GetTrainingRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 1000002
        });

        chpp.Last.Query.Should().Contain("file", "training").And.Contain("version", "2.3")
            .And.Contain("actionType", "view").And.Contain("teamId", "1000002");
    }

    [Fact]
    public async Task Provider_OmitsUnsetTeam()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTrainingFile());

        await sp.GetRequiredService<ITrainingProvider>().GetTrainingAsync(new GetTrainingRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret
        });

        chpp.Last.Query.Should().NotContainKey("teamId");
    }
}
