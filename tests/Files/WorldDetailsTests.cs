using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.WorldDetails;
using i28511.Hattrick.ApiTrick.Files.WorldDetails.V2_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class WorldDetailsTests
{
    private const string Sample = "worlddetails-2.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<WorldDetailsParser, WorldDetailsData>(Sample);

        data.Leagues.Should().HaveCount(1);
        var league = data.Leagues[0];
        league.LeagueId.Should().Be(25);
        league.LeagueName.Should().Be("Portugal");
        league.Season.Should().Be(84);
        league.SeasonOffset.Should().Be(-12);
        league.MatchRound.Should().Be(7);
        league.ShortName.Should().Be("Portugal");
        league.Continent.Should().Be("Europe");
        league.ZoneName.Should().Be("Southwestern Europe");
        league.EnglishName.Should().Be("Portugal");
        league.LeagueSystemId.Should().Be(1);
        league.LanguageId.Should().Be(11);
        league.LanguageName.Should().Be("Português");
        league.NationalTeamId.Should().Be(3014);
        league.U20TeamId.Should().Be(3055);
        league.ActiveTeams.Should().Be(6235);
        league.ActiveUsers.Should().Be(6133);
        league.WaitingUsers.Should().Be(1);
        league.TotalTeams.Should().Be(10920);
        league.NumberOfForeignOwners.Should().Be(34);
        league.MaxPercentageOfForeignOwners.Should().Be(50);
        league.TrainingDate.Should().Be(new DateTime(2026, 12, 24, 19, 0, 0));
        league.EconomyDate.Should().Be(new DateTime(2026, 12, 26, 1, 30, 0));
        league.CupMatchDate.Should().Be(new DateTime(2026, 12, 23, 21, 45, 0));
        league.SeriesMatchDate.Should().Be(new DateTime(2026, 12, 26, 21, 45, 0));
        league.Sequence1.Should().Be(new DateTime(2026, 12, 28, 7, 30, 0));
        league.Sequence2.Should().Be(new DateTime(2026, 12, 29, 7, 30, 0));
        league.Sequence3.Should().Be(new DateTime(2026, 12, 23, 3, 40, 0));
        league.Sequence5.Should().Be(new DateTime(2026, 12, 24, 10, 30, 0));
        league.Sequence7.Should().Be(new DateTime(2026, 12, 25, 12, 45, 0));
        league.NumberOfLevels.Should().Be(7);

        var country = league.Country!;
        country.CountryId.Should().Be(23);
        country.CountryName.Should().Be("Portugal");
        country.CurrencyName.Should().Be("€");
        country.CurrencyRate.Should().Be(10m);
        country.CountryCode.Should().Be("PT");
        country.DateFormat.Should().Be("DD-MM-YYYY");
        country.TimeFormat.Should().Be("hh:mm");
        country.Regions.Should().HaveCount(25);
        country.Regions[0].Should().Be(new WorldDetailsRegion(666, "Açores"));

        league.Cups.Should().HaveCount(10);
        var cup = league.Cups[0];
        cup.CupId.Should().Be(26);
        cup.CupName.Should().Be("Taça de Portugal");
        cup.CupLeagueLevel.Should().Be(0);
        cup.CupLevel.Should().Be(CupLevel.NationalCup);
        cup.CupLevelIndex.Should().Be(1);
        cup.MatchRound.Should().Be(6);
        cup.MatchRoundsLeft.Should().Be(7);
        league.Cups.Count(c => c.CupLevel == CupLevel.ChallengerCup).Should().Be(6);
        league.Cups.Count(c => c.CupLeagueLevel == 7).Should().Be(5);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<WorldDetailsParser, WorldDetailsData>(Sample, "RegionList", "Cups", "Sequence1", "ZoneName", "CurrencyRate");

        var league = data.Leagues[0];
        league.Cups.Should().BeEmpty();
        league.Sequence1.Should().BeNull();
        league.ZoneName.Should().BeNull();
        league.Country!.Regions.Should().BeEmpty();
        league.Country.CurrencyRate.Should().BeNull();

        Samples.ParseWithout<WorldDetailsParser, WorldDetailsData>(Sample, "Country").Leagues[0].Country.Should().BeNull();
    }

    [Fact]
    public void UnavailableCountry_IsNull()
    {
        var document = Samples.Load(Sample);
        var country = document.Descendants("Country").Single();
        country.RemoveNodes();
        country.SetAttributeValue("Available", "False");

        new WorldDetailsParser().Parse(document).Leagues[0].Country.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddWorldDetailsFile());
        var provider = sp.GetRequiredService<IWorldDetailsProvider>();

        await provider.GetWorldDetailsAsync(new GetWorldDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            LeagueId = 25,
            CountryId = 23,
            IncludeRegions = true
        });
        chpp.Last.Query.Should().Contain("file", "worlddetails").And.Contain("version", "2.1")
            .And.Contain("leagueID", "25").And.Contain("countryID", "23").And.Contain("includeRegions", "true");

        await provider.GetWorldDetailsAsync(new GetWorldDetailsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("leagueID").And.NotContainKey("countryID").And.NotContainKey("includeRegions");
    }
}
