using System.Xml;
using System.Xml.Serialization;
using i28511.Hattrick.ApiTrick.Versioning;

namespace i28511.Hattrick.ApiTrick.Parsing;

/// <summary>
/// Base class for XML parsers that use System.Xml.Serialization.
/// </summary>
public abstract class BaseXmlParser<TXml, TDomain> : IVersionedParser<TDomain>
    where TXml : class
    where TDomain : class
{
    private readonly XmlSerializer _serializer;    /// <summary>Initializes a new instance of the parser.</summary>

    protected BaseXmlParser()
    {
        _serializer = new XmlSerializer(typeof(TXml));
    }

    /// <inheritdoc/>
    public abstract string Version { get; }

    /// <inheritdoc/>
    public async Task<TDomain> ParseAsync(Stream xmlStream, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(xmlStream);

        try
        {
            var xmlModel = await DeserializeXmlAsync(xmlStream, cancellationToken);
            return MapToDomain(xmlModel);
        }
        catch (Exception ex) when (ex is not HattrickApiException)
        {
            throw new HattrickApiException($"Failed to parse XML for version {Version}", ex);
        }
    }

    /// <summary>
    /// Deserializes the XML stream into the XML model.
    /// </summary>
    protected virtual async Task<TXml> DeserializeXmlAsync(Stream xmlStream, CancellationToken cancellationToken)
    {
        using var reader = XmlReader.Create(xmlStream, new XmlReaderSettings
        {
            Async = true,
            IgnoreWhitespace = true,
            IgnoreComments = true,
            DtdProcessing = DtdProcessing.Ignore,
            XmlResolver = null
        });

        while (await reader.ReadAsync() && reader.NodeType != XmlNodeType.Element)
        {
        }

        var xmlModel = (TXml?)_serializer.Deserialize(reader);
        
        if (xmlModel is null)
        {
            throw new HattrickApiException($"Failed to deserialize XML model of type {typeof(TXml).Name}");
        }

        return xmlModel;
    }

    /// <summary>
    /// Maps the XML model to the domain model.
    /// </summary>
    protected abstract TDomain MapToDomain(TXml xmlModel);
}

/// <summary>
/// Helper extensions for XML parsing.
/// </summary>
public static class XmlParsingExtensions
{
    /// <summary>
    /// Converts a string to a nullable DateTime using Hattrick's format.
    /// </summary>
    public static DateTime? ToNullableDateTime(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return DateTime.ParseExact(
            value,
            "yyyy-MM-dd HH:mm:ss",
            System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts a string to a DateTime using Hattrick's format.
    /// </summary>
    public static DateTime ToDateTime(this string value)
    {
        return DateTime.ParseExact(
            value,
            "yyyy-MM-dd HH:mm:ss",
            System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts a string to a boolean (handles "True"/"False" strings).
    /// </summary>
    public static bool ToBoolean(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return value.Equals("True", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Safely converts an enum value with fallback.
    /// </summary>
    public static TEnum ToEnum<TEnum>(this int value, TEnum defaultValue = default) where TEnum : struct, Enum
    {
        if (Enum.IsDefined(typeof(TEnum), value))
        {
            return (TEnum)(object)value;
        }

        return defaultValue;
    }

    /// <summary>
    /// Safely parses a URI string.
    /// </summary>
    public static Uri? ToUri(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return Uri.TryCreate(value, UriKind.Absolute, out var uri) ? uri : null;
    }
}
