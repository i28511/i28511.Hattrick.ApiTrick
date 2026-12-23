using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.RegionDetails.V1_2;

/// <summary>Parser for regiondetails 1.2.</summary>
public sealed class RegionDetailsParser : ChppParser<RegionDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "regiondetails";

    /// <inheritdoc/>
    public override string Version => "1.2";

    /// <inheritdoc/>
    protected override RegionDetailsData Map(XElement root)
    {
        var league = root.Child("League");
        var region = league.Child("Region");
        return new RegionDetailsData
        {
            LeagueId = league.OptLong("LeagueID"),
            LeagueName = league.OptStr("LeagueName"),
            Region = new RegionDetailsRegion
            {
                RegionId = region.Long("RegionID"),
                RegionName = region.OptStr("RegionName"),
                WeatherId = region.OptInt("WeatherID"),
                TomorrowWeatherId = region.OptInt("TomorrowWeatherID"),
                NumberOfUsers = region.OptInt("NumberOfUsers"),
                NumberOfOnline = region.OptInt("NumberOfOnline")
            }
        };
    }
}
