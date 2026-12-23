using System.Globalization;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.LeagueLevels.V1_0;

/// <summary>Parser for leaguelevels 1.0.</summary>
public sealed class LeagueLevelsParser : ChppParser<LeagueLevelsData>
{
    /// <inheritdoc/>
    public override string FileName => "leaguelevels";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override LeagueLevelsData Map(XElement root) => new()
    {
        LeagueId = root.Long("LeagueID"),
        Season = root.OptInt("Season"),
        NrOfLeagueLevels = root.OptInt("NrOfLeagueLevels"),
        LeagueLevels = root.List("LeagueLevelList", "LeagueLevelItem", MapLevel)
    };

    private static LeagueLevelsLevel MapLevel(XElement l) => new()
    {
        LeagueLevel = l.Int("LeagueLevel"),
        NrOfLeagueLevelUnits = l.OptInt("NrOfLeagueLevelUnits"),
        LeagueLevelUnitIds = ParseIds(l.OptChild("LeagueLevelUnitIdList")),
        NrOfTeams = l.OptInt("NrOfTeams"),
        NrOfSharedPromotionSlotsPerSeries = l.OptInt("NrOfSharedPromotionSlotsPerSeries"),
        NrOfDirectPromotionSlotsPerSeries = l.OptInt("NrOfDirectPromotionSlotsPerSeries"),
        NrOfQualificationPromotionSlotsPerSeries = l.OptInt("NrOfQualificationPromotionSlotsPerSeries"),
        NrOfDirectDemotionSlotsPerSeries = l.OptInt("NrOfDirectDemotionSlotsPerSeries"),
        NrOfQualificationDemotionSlotsPerSeries = l.OptInt("NrOfQualificationDemotionSlotsPerSeries")
    };

    private static IReadOnlyList<long> ParseIds(XElement? list) =>
        list is null
            ? []
            : list.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(id => long.TryParse(id, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                    ? value
                    : throw new ChppXmlException($"Invalid integer '{id}' in {list.PathOf()}."))
                .ToList();
}
