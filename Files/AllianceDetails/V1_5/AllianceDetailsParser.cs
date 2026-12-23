using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.AllianceDetails.V1_5;

/// <summary>Parser for alliancedetails 1.5 (the <c>view</c> response).</summary>
public sealed class AllianceDetailsParser : ChppParser<AllianceDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "alliancedetails";

    /// <inheritdoc/>
    public override string Version => "1.5";

    /// <inheritdoc/>
    protected override AllianceDetailsData Map(XElement root) => new()
    {
        UserSupporterTier = root.OptStr("UserSupporterTier"),
        ActionType = root.OptStr("ActionType"),
        Alliance = MapAlliance(root.Child("Alliance"))
    };

    private static AllianceDetailsAlliance MapAlliance(XElement a) => new()
    {
        AllianceId = a.Long("AllianceID"),
        AllianceName = a.OptStr("AllianceName"),
        Abbreviation = a.OptStr("Abbreviation"),
        Description = a.OptStr("Description"),
        LogoUrl = a.OptStr("LogoURL"),
        TopRole = a.OptStr("TopRole"),
        TopUserId = a.OptLong("TopUserID"),
        TopLoginName = a.OptStr("TopLoginname"),
        CreationDate = a.OptDate("CreationDate"),
        HomePageUrl = a.OptStr("HomePageURL"),
        NumberOfMembers = a.OptInt("NumberOfMembers"),
        AwaitingRequests = a.OptInt("AwaitingRequests"),
        Languages = a.List("Languages", "Language", l => new AllianceDetailsLanguage(l.Int("LanguageID"), l.OptStr("LanguageName")))
    };
}
