using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Search.V1_2;

/// <summary>Parser for search 1.2.</summary>
public sealed class SearchParser : ChppParser<SearchData>
{
    /// <inheritdoc/>
    public override string FileName => "search";

    /// <inheritdoc/>
    public override string Version => "1.2";

    /// <inheritdoc/>
    protected override SearchData Map(XElement root) => new()
    {
        Params = root.OptChild("SearchParams") is { } p
            ? new SearchParams
            {
                SearchType = p.OptInt("SearchType"),
                SearchString = p.OptStr("SearchString"),
                SearchString2 = p.OptStr("SearchString2"),
                SearchId = p.OptLong("SearchID"),
                SearchLeagueId = p.OptLong("SearchLeagueID")
            }
            : null,
        PageIndex = root.OptInt("PageIndex"),
        Pages = root.OptInt("Pages"),
        Results = root.List("SearchResults", "Result", r => new SearchResult(r.Long("ResultID"), r.OptStr("ResultName")))
    };
}
