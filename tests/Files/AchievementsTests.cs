using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Achievements;
using i28511.Hattrick.ApiTrick.Files.Achievements.V1_4;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class AchievementsTests
{
    private const string Sample = "achievements-1.4";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<AchievementsParser, AchievementsData>(Sample);

        data.UserId.Should().Be(1000001);
        data.MaxPoints.Should().Be(687);
        data.Achievements.Should().HaveCount(48);
        var first = data.Achievements[0];
        first.AchievementTypeId.Should().Be(1);
        first.Title.Should().NotBeNullOrEmpty();
        first.Category.Should().Be(AchievementCategory.Team);
        first.CurrentVariation!.ValueToAchieve.Should().Be(500);
        data.Achievements.Count(a => a.ProgressValue is not null).Should().Be(13);
        data.Achievements.Count(a => a.NextVariation is not null).Should().Be(24);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<AchievementsParser, AchievementsData>(Sample, "CurrentVariation", "NextVariation", "EventDate", "MaxPoints");

        data.MaxPoints.Should().BeNull();
        data.Achievements.Should().OnlyContain(a => a.CurrentVariation == null && a.EventDate == null);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddAchievementsFile());

        await sp.GetRequiredService<IAchievementsProvider>().GetAchievementsAsync(new GetAchievementsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            UserId = 1000001
        });

        chpp.Last.Query.Should().Contain("file", "achievements").And.Contain("version", "1.4").And.Contain("userID", "1000001");
    }
}
