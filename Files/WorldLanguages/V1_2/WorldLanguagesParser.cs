using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.WorldLanguages.V1_2;

/// <summary>Parser for worldlanguages 1.2.</summary>
public sealed class WorldLanguagesParser : ChppParser<WorldLanguagesData>
{
    /// <inheritdoc/>
    public override string FileName => "worldlanguages";

    /// <inheritdoc/>
    public override string Version => "1.2";

    /// <inheritdoc/>
    protected override WorldLanguagesData Map(XElement root) => new()
    {
        Languages = root.List("LanguageList", "Language",
            l => new WorldLanguagesLanguage(l.Int("LanguageID"), l.OptStr("LanguageName")))
    };
}
