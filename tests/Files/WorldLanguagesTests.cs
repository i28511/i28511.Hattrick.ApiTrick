using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.WorldLanguages;
using i28511.Hattrick.ApiTrick.Files.WorldLanguages.V1_2;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class WorldLanguagesTests
{
    private const string Sample = "worldlanguages-1.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<WorldLanguagesParser, WorldLanguagesData>(Sample);

        data.Languages.Should().HaveCount(56);
        data.Languages[0].Should().Be(new WorldLanguagesLanguage(85, "Albanian"));
        data.Languages.Should().Contain(new WorldLanguagesLanguage(58, "Bosnian"));
        data.Languages.Select(l => l.LanguageId).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        Samples.ParseWithout<WorldLanguagesParser, WorldLanguagesData>(Sample, "LanguageName")
            .Languages.Should().HaveCount(56).And.OnlyContain(l => l.LanguageName == null);
        Samples.ParseWithout<WorldLanguagesParser, WorldLanguagesData>(Sample, "LanguageList").Languages.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddWorldLanguagesFile());

        await sp.GetRequiredService<IWorldLanguagesProvider>().GetWorldLanguagesAsync(new GetWorldLanguagesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret
        });

        chpp.Last.Query.Should().Contain("file", "worldlanguages").And.Contain("version", "1.2");
    }
}
