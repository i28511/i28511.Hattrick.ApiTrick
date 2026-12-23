using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.TeamDetails;
using i28511.Hattrick.ApiTrick.Files.TeamDetails.V4_0;
using i28511.Hattrick.ApiTrick.Parsing;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Parsing;

public class ChppXmlTests
{
    private enum Weather
    {
        Rainy = 0,
        Sunny = 3
    }

    private static readonly XElement Root = XElement.Parse("""
        <HattrickData>
          <Number>42</Number>
          <Big>775092189123</Big>
          <Empty></Empty>
          <SelfClosing />
          <Money>12.5</Money>
          <CommaMoney>7,25</CommaMoney>
          <Yes>True</Yes>
          <No>false</No>
          <When>2026-12-23 20:05:00</When>
          <Day>2026-12-23</Day>
          <WeatherKnown>3</WeatherKnown>
          <WeatherUnknown>9</WeatherUnknown>
          <Text>Lajes</Text>
          <Box Available="False" Count="3"><Item>1</Item><Item>2</Item></Box>
          <Bad>abc</Bad>
        </HattrickData>
        """);

    [Fact]
    public void Numbers()
    {
        Root.Int("Number").Should().Be(42);
        Root.Long("Big").Should().Be(775092189123);
        Root.OptInt("Empty").Should().BeNull();
        Root.OptInt("SelfClosing").Should().BeNull();
        Root.OptInt("Missing").Should().BeNull();
        Root.Decimal("Money").Should().Be(12.5m);
        Root.Decimal("CommaMoney").Should().Be(7.25m);
        Root.OptDecimal("Empty").Should().BeNull();
    }

    [Fact]
    public void BooleansAndDates()
    {
        Root.Bool("Yes").Should().BeTrue();
        Root.Bool("No").Should().BeFalse();
        Root.OptBool("Empty").Should().BeNull();
        Root.Date("When").Should().Be(new DateTime(2026, 12, 23, 20, 5, 0));
        Root.Date("Day").Should().Be(new DateTime(2026, 12, 23));
        Root.OptDate("Missing").Should().BeNull();
    }

    [Fact]
    public void Strings()
    {
        Root.Str("Text").Should().Be("Lajes");
        Root.Str("Empty").Should().BeEmpty();
        Root.OptStr("Empty").Should().BeNull();
        Root.OptStr("Missing").Should().BeNull();
    }

    [Fact]
    public void Enum_KnownAndUnknownCodes()
    {
        Root.Enum<Weather>("WeatherKnown").Should().Be(Weather.Sunny);
        var unknown = Root.Enum<Weather>("WeatherUnknown");
        ((int)unknown).Should().Be(9, "an unknown code is kept as its number, not replaced");
        Enum.IsDefined(unknown).Should().BeFalse();
        Root.OptEnum<Weather>("Missing").Should().BeNull();
    }

    [Fact]
    public void ListsAndAttributes()
    {
        Root.List("Box", "Item", e => int.Parse(e.Value)).Should().Equal(1, 2);
        Root.List("Missing", "Item").Should().BeEmpty();
        Root.Child("Box").IsAvailable().Should().BeFalse();
        Root.Child("Box").OptIntAttr("Count").Should().Be(3);
        Root.Child("Text").IsAvailable().Should().BeTrue();
        ((XElement?)null).IsAvailable().Should().BeFalse();
    }

    [Fact]
    public void Errors_NameTheElementPath()
    {
        FluentActions.Invoking(() => Root.Int("Missing")).Should().Throw<ChppXmlException>()
            .WithMessage("*HattrickData/Missing*");
        FluentActions.Invoking(() => Root.Int("Bad")).Should().Throw<ChppXmlException>()
            .WithMessage("*'abc'*HattrickData/Bad*");
        FluentActions.Invoking(() => Root.Child("Box").Date("Item")).Should().Throw<ChppXmlException>()
            .WithMessage("*HattrickData/Box/Item*");
    }

    [Fact]
    public void ParserErrors_NameFileVersionAndPath()
    {
        var document = Samples.Load("teamdetails-4.0");
        document.Descendants("TeamID").First().Remove();

        FluentActions.Invoking(() => new TeamDetailsParser().Parse(document)).Should().Throw<HattrickApiException>()
            .WithMessage("*teamdetails*4.0*HattrickData/Teams/Team/TeamID*");
    }
}
