using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Translations;
using i28511.Hattrick.ApiTrick.Files.Translations.V1_2;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TranslationsTests
{
    private const string Sample = "translations-1.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TranslationsParser, TranslationsData>(Sample);

        data.LanguageId.Should().Be(11);
        data.LanguageName.Should().Be("Português");
        data.SkillNames.Should().HaveCount(11).And.Contain("Keeper", "Guarda-Redes").And.Contain("LeaderShip", "Liderança");
        data.SkillLevels.Should().HaveCount(21).And.Contain(0, "inexistente").And.Contain(20, "lendário");
        data.SkillSubLevels.Should().HaveCount(4).And.Contain(0.25m, "baixo").And.Contain(0.75m, "mt alto");
        data.PlayerSpecialties.Label.Should().Be("Especialidade");
        data.PlayerSpecialties.Texts.Should().HaveCount(8).And.Contain(1, "Técnica");
        data.PlayerAgreeability.Texts.Should().HaveCount(6).And.Contain(0, "pessoa antipática");
        data.PlayerAggressiveness.Texts.Should().HaveCount(6).And.Contain(0, "tranquila");
        data.PlayerHonesty.Texts.Should().HaveCount(6).And.Contain(0, "infame");
        data.TacticTypes.Label.Should().Be("Tática");
        data.TacticTypes.Texts.Should().HaveCount(9).And.Contain(1, "Pressing");
        data.MatchPositions.Label.Should().Be("Posição");
        data.MatchPositions.Texts.Should().HaveCount(6).And.Contain("WingBack", "Defesa Lateral");
        data.RatingSectors.Texts.Should().HaveCount(10).And.Contain("Midfield", "Meio Campo").And.Contain("Indirect set pieces", "Livres indiretos");
        data.TeamAttitude.Texts.Should().HaveCount(3).And.Contain(-1, "Jogar com calma");
        data.TeamSpirit.Label.Should().Be("Espírito de equipa");
        data.TeamSpirit.Texts.Should().HaveCount(11).And.Contain(0, "De cortar à faca");
        data.Confidence.Texts.Should().HaveCount(10).And.Contain(0, "Inexistente");
        data.TrainingTypes.Texts.Should().HaveCount(14);
        data.Sponsors.Texts.Should().HaveCount(10).And.Contain(0, "Desesperados");
        data.FanMood.Texts.Should().HaveCount(12).And.Contain(0, "Desesperados");
        data.FanMatchExpectations.Texts.Should().HaveCount(11).And.Contain(0, "Vamos ser massacrados");
        data.FanSeasonExpectations.Texts.Should().HaveCount(8).And.Contain(0, "Somos maus demais para estar nesta divisão");
        data.LeagueNames.Should().HaveCount(161);
        data.LeagueNames[0].Should().Be(new TranslationsLeagueName { LeagueId = 1, LocalLeagueName = "Sverige", LanguageLeagueName = "Suécia" });
        data.LeagueNames[^1].LeagueId.Should().Be(3000);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TranslationsParser, TranslationsData>(Sample, "Language", "SkillSubLevels", "TeamSpirit", "LeagueNames", "LocalLeagueName");

        data.LanguageId.Should().BeNull();
        data.LanguageName.Should().BeNull();
        data.SkillSubLevels.Should().BeEmpty();
        data.TeamSpirit.Label.Should().BeNull();
        data.TeamSpirit.Texts.Should().BeEmpty();
        data.LeagueNames.Should().BeEmpty();
        data.SkillLevels.Should().HaveCount(21);

        var noTexts = Samples.ParseWithout<TranslationsParser, TranslationsData>(Sample, "Texts");
        noTexts.SkillNames.Should().BeEmpty();
        noTexts.MatchPositions.Texts.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTranslationsFile());
        var provider = sp.GetRequiredService<ITranslationsProvider>();

        await provider.GetTranslationsAsync(new GetTranslationsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, LanguageId = 11 });
        chpp.Last.Query.Should().Contain("file", "translations").And.Contain("version", "1.2").And.Contain("languageId", "11");

        await provider.GetTranslationsAsync(new GetTranslationsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("languageId");
    }
}
