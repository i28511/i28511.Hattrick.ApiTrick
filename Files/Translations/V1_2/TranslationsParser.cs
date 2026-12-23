using System.Globalization;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Translations.V1_2;

/// <summary>Parser for translations 1.2.</summary>
public sealed class TranslationsParser : ChppParser<TranslationsData>
{
    /// <inheritdoc/>
    public override string FileName => "translations";

    /// <inheritdoc/>
    public override string Version => "1.2";

    /// <inheritdoc/>
    protected override TranslationsData Map(XElement root)
    {
        var language = root.OptChild("Language");
        var texts = root.OptChild("Texts") ?? new XElement("Texts");
        return new TranslationsData
        {
            LanguageId = language?.OptIntAttr("Id"),
            LanguageName = language?.Value is { Length: > 0 } name ? name : null,
            SkillNames = ToDictionary(texts.OptChild("SkillNames"), "Type", (_, key) => key),
            SkillLevels = ToDictionary(texts.OptChild("SkillLevels"), "Value", IntKey),
            SkillSubLevels = ToDictionary(texts.OptChild("SkillSubLevels"), "Value", DecimalKey),
            PlayerSpecialties = IntGroup(texts, "PlayerSpecialties"),
            PlayerAgreeability = IntGroup(texts, "PlayerAgreeability"),
            PlayerAggressiveness = IntGroup(texts, "PlayerAgressiveness"),
            PlayerHonesty = IntGroup(texts, "PlayerHonesty"),
            TacticTypes = IntGroup(texts, "TacticTypes"),
            MatchPositions = TypeGroup(texts, "MatchPositions"),
            RatingSectors = TypeGroup(texts, "RatingSectors"),
            TeamAttitude = IntGroup(texts, "TeamAttitude"),
            TeamSpirit = IntGroup(texts, "TeamSpirit"),
            Confidence = IntGroup(texts, "Confidence"),
            TrainingTypes = IntGroup(texts, "TrainingTypes"),
            Sponsors = IntGroup(texts, "Sponsors"),
            FanMood = IntGroup(texts, "FanMood"),
            FanMatchExpectations = IntGroup(texts, "FanMatchExpectations"),
            FanSeasonExpectations = IntGroup(texts, "FanSeasonExpectations"),
            LeagueNames = texts.List("LeagueNames", "League", l => new TranslationsLeagueName
            {
                LeagueId = l.Long("LeagueId"),
                LocalLeagueName = l.OptStr("LocalLeagueName"),
                LanguageLeagueName = l.OptStr("LanguageLeagueName")
            })
        };
    }

    private static TranslationsTextGroup<int> IntGroup(XElement texts, string name)
    {
        var group = texts.OptChild(name);
        return new TranslationsTextGroup<int> { Label = group?.OptStrAttr("Label"), Texts = ToDictionary(group, "Value", IntKey) };
    }

    private static TranslationsTextGroup<string> TypeGroup(XElement texts, string name)
    {
        var group = texts.OptChild(name);
        return new TranslationsTextGroup<string> { Label = group?.OptStrAttr("Label"), Texts = ToDictionary(group, "Type", (_, key) => key) };
    }

    /// <summary>Maps every child element of the group (Item, Level, Skill, ...) by its key attribute; a repeated key keeps the last text.</summary>
    private static Dictionary<TKey, string> ToDictionary<TKey>(XElement? group, string keyAttribute, Func<XElement, string, TKey> key)
        where TKey : notnull
    {
        var result = new Dictionary<TKey, string>();
        if (group is null)
        {
            return result;
        }

        foreach (var item in group.Elements())
        {
            if (item.OptStrAttr(keyAttribute) is { } raw)
            {
                result[key(item, raw)] = item.Value;
            }
        }

        return result;
    }

    private static int IntKey(XElement item, string raw) =>
        int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ChppXmlException($"Invalid integer '{raw}' in {item.PathOf()}/@Value.");

    private static decimal DecimalKey(XElement item, string raw) =>
        decimal.TryParse(raw.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ChppXmlException($"Invalid number '{raw}' in {item.PathOf()}/@Value.");
}
