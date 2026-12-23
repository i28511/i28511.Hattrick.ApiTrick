using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Versioning;

namespace i28511.Hattrick.ApiTrick.Parsing;

/// <summary>
/// Base class for CHPP parsers: maps the <c>HattrickData</c> root element of one file version to a domain
/// model. Any mapping failure is reported with the file, the version and the element path.
/// </summary>
public abstract class ChppParser<TDomain> : IVersionedParser<TDomain> where TDomain : class
{
    /// <summary>The CHPP file name (for example <c>teamdetails</c>).</summary>
    public abstract string FileName { get; }

    /// <inheritdoc/>
    public abstract string Version { get; }

    /// <inheritdoc/>
    public TDomain Parse(XDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var root = document.Root ?? throw new HattrickApiException($"Empty {FileName} {Version} response.");

        try
        {
            return Map(root);
        }
        catch (Exception ex) when (ex is not HattrickApiException)
        {
            throw new HattrickApiException($"Failed to parse {FileName} version {Version}: {ex.Message}", ex);
        }
    }

    /// <summary>Maps the <c>HattrickData</c> root element to the domain model.</summary>
    protected abstract TDomain Map(XElement root);
}

/// <summary>Thrown by the <see cref="ChppXml"/> readers; the message holds the element path.</summary>
public sealed class ChppXmlException : FormatException
{
    /// <summary>Creates the exception.</summary>
    public ChppXmlException(string message) : base(message)
    {
    }
}

/// <summary>
/// Typed readers over CHPP XML. Required readers (<c>Int</c>, <c>Str</c>, ...) throw
/// <see cref="ChppXmlException"/> with the element path when the element is missing or invalid.
/// Optional readers (<c>OptInt</c>, <c>OptStr</c>, ...) return null when the element is missing or empty.
/// Readers ending in <c>Attr</c> read attributes of the element itself.
/// </summary>
public static class ChppXml
{
    private static readonly string[] DateFormats = ["yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd"];

    /// <summary>Path of <paramref name="element"/> from the root, for error messages (e.g. <c>HattrickData/Team/TeamID</c>).</summary>
    public static string PathOf(this XElement element)
    {
        var names = new Stack<string>();
        for (var e = element; e is not null; e = e.Parent)
        {
            names.Push(e.Name.LocalName);
        }

        return string.Join('/', names);
    }

    // ----- elements -----

    /// <summary>The required child element <paramref name="name"/>.</summary>
    public static XElement Child(this XElement element, string name) =>
        element.Element(name) ?? throw new ChppXmlException($"Missing element {element.PathOf()}/{name}.");

    /// <summary>The child element <paramref name="name"/>, or null.</summary>
    public static XElement? OptChild(this XElement element, string name) => element.Element(name);

    /// <summary>
    /// The <paramref name="item"/> elements inside the <paramref name="container"/> child; empty when the
    /// container is missing. Example: <c>root.Child("Team").List("PlayerList", "Player")</c>.
    /// </summary>
    public static IEnumerable<XElement> List(this XElement element, string container, string item) =>
        element.Element(container)?.Elements(item) ?? [];

    /// <summary>Maps the <paramref name="item"/> elements inside <paramref name="container"/> to a list.</summary>
    public static IReadOnlyList<T> List<T>(this XElement element, string container, string item, Func<XElement, T> map) =>
        element.List(container, item).Select(map).ToList();

    /// <summary>Maps the direct <paramref name="item"/> children of the element to a list.</summary>
    public static IReadOnlyList<T> Items<T>(this XElement element, string item, Func<XElement, T> map) =>
        element.Elements(item).Select(map).ToList();

    // ----- strings -----

    /// <summary>The text of the required child <paramref name="name"/> (may be empty).</summary>
    public static string Str(this XElement element, string name) => element.Child(name).Value;

    /// <summary>The text of the child <paramref name="name"/>, or null when missing or empty.</summary>
    public static string? OptStr(this XElement element, string name) =>
        element.Element(name)?.Value is { Length: > 0 } value ? value : null;

    // ----- numbers -----

    /// <summary>The required child <paramref name="name"/> as an integer.</summary>
    public static int Int(this XElement element, string name) => ParseInt(element.Child(name));

    /// <summary>The child <paramref name="name"/> as an integer, or null when missing or empty.</summary>
    public static int? OptInt(this XElement element, string name) =>
        element.Element(name) is { } e && e.Value.Trim().Length > 0 ? ParseInt(e) : null;

    /// <summary>The required child <paramref name="name"/> as a long.</summary>
    public static long Long(this XElement element, string name) => ParseLong(element.Child(name));

    /// <summary>The child <paramref name="name"/> as a long, or null when missing or empty.</summary>
    public static long? OptLong(this XElement element, string name) =>
        element.Element(name) is { } e && e.Value.Trim().Length > 0 ? ParseLong(e) : null;

    /// <summary>The required child <paramref name="name"/> as a decimal (accepts <c>.</c> or <c>,</c>).</summary>
    public static decimal Decimal(this XElement element, string name) => ParseDecimal(element.Child(name));

    /// <summary>The child <paramref name="name"/> as a decimal, or null when missing or empty.</summary>
    public static decimal? OptDecimal(this XElement element, string name) =>
        element.Element(name) is { } e && e.Value.Trim().Length > 0 ? ParseDecimal(e) : null;

    // ----- booleans -----

    /// <summary>The required child <paramref name="name"/> as a boolean (<c>True</c>/<c>False</c>/<c>1</c>/<c>0</c>).</summary>
    public static bool Bool(this XElement element, string name) => ParseBool(element.Child(name).Value, element.Child(name).PathOf());

    /// <summary>The child <paramref name="name"/> as a boolean, or null when missing or empty.</summary>
    public static bool? OptBool(this XElement element, string name) =>
        element.Element(name) is { } e && e.Value.Trim().Length > 0 ? ParseBool(e.Value, e.PathOf()) : null;

    // ----- dates -----

    /// <summary>The required child <paramref name="name"/> as a date (<c>yyyy-MM-dd HH:mm:ss</c> or <c>yyyy-MM-dd</c>).</summary>
    public static DateTime Date(this XElement element, string name) => ParseDate(element.Child(name));

    /// <summary>The child <paramref name="name"/> as a date, or null when missing or empty.</summary>
    public static DateTime? OptDate(this XElement element, string name) =>
        element.Element(name) is { } e && e.Value.Trim().Length > 0 ? ParseDate(e) : null;

    // ----- enumerations -----

    /// <summary>
    /// The required child <paramref name="name"/> as an enumeration from its numeric code. Codes the
    /// enumeration does not define are kept as their number, never replaced by another value.
    /// </summary>
    public static TEnum Enum<TEnum>(this XElement element, string name) where TEnum : struct, System.Enum =>
        ToEnum<TEnum>(element.Long(name));

    /// <summary>The child <paramref name="name"/> as an enumeration, or null when missing or empty.</summary>
    public static TEnum? OptEnum<TEnum>(this XElement element, string name) where TEnum : struct, System.Enum =>
        element.OptLong(name) is { } value ? ToEnum<TEnum>(value) : null;

    // ----- attributes -----

    /// <summary>The attribute <paramref name="name"/>, or null when missing or empty.</summary>
    public static string? OptStrAttr(this XElement element, string name) =>
        element.Attribute(name)?.Value is { Length: > 0 } value ? value : null;

    /// <summary>The attribute <paramref name="name"/> as a boolean, or null when missing or empty.</summary>
    public static bool? OptBoolAttr(this XElement element, string name) =>
        element.OptStrAttr(name) is { } value ? ParseBool(value, $"{element.PathOf()}/@{name}") : null;

    /// <summary>The attribute <paramref name="name"/> as a boolean; false when missing.</summary>
    public static bool BoolAttr(this XElement element, string name) => element.OptBoolAttr(name) ?? false;

    /// <summary>The attribute <paramref name="name"/> as an integer, or null when missing or empty.</summary>
    public static int? OptIntAttr(this XElement element, string name) =>
        element.OptStrAttr(name) is { } value
            ? int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
                ? number
                : throw new ChppXmlException($"Invalid integer '{value}' in {element.PathOf()}/@{name}.")
            : null;

    /// <summary>
    /// Whether the element is marked available: CHPP uses <c>Available="False"</c> on elements whose
    /// content is hidden or does not apply. A missing attribute counts as available.
    /// </summary>
    public static bool IsAvailable([NotNullWhen(true)] this XElement? element) =>
        element is not null && element.OptBoolAttr("Available") != false;

    // ----- conversions -----

    /// <summary>Converts a numeric code to <typeparamref name="TEnum"/>, keeping unknown codes as numbers.</summary>
    public static TEnum ToEnum<TEnum>(long value) where TEnum : struct, System.Enum =>
        (TEnum)System.Enum.ToObject(typeof(TEnum), value);

    private static int ParseInt(XElement e) =>
        int.TryParse(e.Value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ChppXmlException($"Invalid integer '{e.Value}' in {e.PathOf()}.");

    private static long ParseLong(XElement e) =>
        long.TryParse(e.Value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ChppXmlException($"Invalid integer '{e.Value}' in {e.PathOf()}.");

    private static decimal ParseDecimal(XElement e) =>
        decimal.TryParse(e.Value.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ChppXmlException($"Invalid number '{e.Value}' in {e.PathOf()}.");

    private static bool ParseBool(string value, string path) => value.Trim() switch
    {
        "True" or "true" or "1" => true,
        "False" or "false" or "0" => false,
        _ => throw new ChppXmlException($"Invalid boolean '{value}' in {path}.")
    };

    private static DateTime ParseDate(XElement e) =>
        DateTime.TryParseExact(e.Value.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)
            ? value
            : throw new ChppXmlException($"Invalid date '{e.Value}' in {e.PathOf()}.");
}
