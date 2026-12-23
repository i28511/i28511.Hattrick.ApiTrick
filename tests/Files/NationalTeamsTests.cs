using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.NationalTeams;
using i28511.Hattrick.ApiTrick.Files.NationalTeams.V1_6;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class NationalTeamsTests
{
    private const string Sample = "nationalteams-1.6";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<NationalTeamsParser, NationalTeamsData>(Sample);

        data.UserSupporterTier.Should().Be("none");
        data.LeagueOfficeType.Should().Be(NationalTeamsLeagueOfficeType.NationalTeam);
        data.NationalTeams.Should().HaveCount(156);
        data.NationalTeams[0].Should().Be(new NationalTeamsTeam
        {
            NationalTeamId = 3038,
            NationalTeamName = "Schweiz",
            Dress = "N010301",
            RatingScores = 13430,
            LeagueId = 46
        });
        data.Cups.Should().HaveCount(9);
        data.Cups[0].CupId.Should().Be(4892549);
        data.Cups[0].Teams.Should().HaveCount(96);
        data.Cups[0].Teams[0].Should().Be(new NationalTeamsCupTeam(3041, "U21 Sverige"));
        data.Cups.Sum(c => c.Teams.Count).Should().Be(490);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<NationalTeamsParser, NationalTeamsData>(Sample, "UserSupporterTier", "LeagueOfficeTypeID", "Dress", "RatingScores", "Cups");

        data.UserSupporterTier.Should().BeNull();
        data.LeagueOfficeType.Should().BeNull();
        data.NationalTeams.Should().HaveCount(156).And.OnlyContain(t => t.Dress == null && t.RatingScores == null);
        data.Cups.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddNationalTeamsFile());
        var provider = sp.GetRequiredService<INationalTeamsProvider>();

        await provider.GetNationalTeamsAsync(new GetNationalTeamsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            LeagueOfficeType = NationalTeamsLeagueOfficeType.U21
        });
        chpp.Last.Query.Should().Contain("file", "nationalteams").And.Contain("version", "1.6").And.Contain("LeagueOfficeTypeID", "4");

        await provider.GetNationalTeamsAsync(new GetNationalTeamsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("LeagueOfficeTypeID");
    }
}
