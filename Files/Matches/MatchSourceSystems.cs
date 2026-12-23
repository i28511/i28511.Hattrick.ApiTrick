using System.Globalization;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Matches;

/// <summary>
/// Helpers shared by the match files: the <c>sourceSystem</c> parameter is sent and returned as text
/// (<c>hattrick</c>, <c>youth</c>, <c>htointegrated</c>), not as the number of <see cref="SourceSystem"/>.
/// </summary>
internal static class MatchSourceSystems
{
    /// <summary>The <c>sourceSystem</c> parameter value, or null.</summary>
    internal static string? Format(SourceSystem? value) => value switch
    {
        null => null,
        SourceSystem.Hattrick => "hattrick",
        SourceSystem.Youth => "youth",
        SourceSystem.HtoIntegrated => "htointegrated",
        _ => Convert.ToInt64(value.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)
    };

    /// <summary>Parses a <c>SourceSystem</c> element text; null when missing or unknown.</summary>
    internal static SourceSystem? Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "hattrick" => SourceSystem.Hattrick,
        "youth" => SourceSystem.Youth,
        "htointegrated" => SourceSystem.HtoIntegrated,
        _ => null
    };

    /// <summary>The child <c>SourceSystem</c> of <paramref name="element"/>, parsed.</summary>
    internal static SourceSystem? OptSourceSystem(this XElement element) => Parse(element.OptStr("SourceSystem"));

    /// <summary>The child as an enumeration, or null when missing, empty or zero (CHPP sends 0 for "none").</summary>
    internal static TEnum? OptNonZeroEnum<TEnum>(this XElement element, string name) where TEnum : struct, System.Enum =>
        element.OptLong(name) is { } value and not 0 ? ChppXml.ToEnum<TEnum>(value) : null;
}
