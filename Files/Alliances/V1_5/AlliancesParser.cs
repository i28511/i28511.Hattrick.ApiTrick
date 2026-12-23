using System.Net;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Alliances.V1_5;

/// <summary>Parser for alliances 1.5.</summary>
public sealed class AlliancesParser : ChppParser<AlliancesData>
{
    /// <inheritdoc/>
    public override string FileName => "alliances";

    /// <inheritdoc/>
    public override string Version => "1.5";

    /// <inheritdoc/>
    protected override AlliancesData Map(XElement root) => new()
    {
        UserSupporterTier = root.OptStr("UserSupporterTier"),
        PageIndex = root.OptInt("PageIndex"),
        Pages = root.OptInt("Pages"),
        Alliances = root.List("Alliances", "Alliance", a => new AlliancesAlliance
        {
            AllianceId = a.Long("AllianceID"),
            // This file sends names and descriptions HTML-encoded inside the XML text (e.g. "&#231;").
            AllianceName = Decode(a.OptStr("AllianceName")),
            AllianceDescription = Decode(a.OptStr("AllianceDescription"))
        })
    };

    private static string? Decode(string? text) => text is null ? null : WebUtility.HtmlDecode(text);
}
