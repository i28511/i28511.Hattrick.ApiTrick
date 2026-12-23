using System.Globalization;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;
using i28511.Hattrick.ApiTrick.Versioning;
using i28511.Hattrick.OAuth.Abstractions;
using i28511.Hattrick.OAuth.Models;
using Microsoft.Extensions.Options;

namespace i28511.Hattrick.ApiTrick;

/// <summary>
/// Main client for interacting with the Hattrick CHPP API.
/// </summary>
public interface IHattrickApiClient
{
    /// <summary>
    /// Executes a request to the Hattrick API.
    /// </summary>
    Task<HattrickResponse<TDomain>> ExecuteAsync<TDomain>(
        HattrickRequest request,
        CancellationToken cancellationToken = default) where TDomain : class;
}

/// <summary>
/// Default implementation of the Hattrick API client. Requests are signed by
/// <see cref="IChppRequestSigner"/> from the i28511.Hattrick.OAuth package.
/// </summary>
public sealed class HattrickApiClient : IHattrickApiClient
{
    private readonly HttpClient _httpClient;
    private readonly HattrickApiOptions _options;
    private readonly IVersionRegistry _versionRegistry;
    private readonly IServiceProvider _serviceProvider;
    private readonly IChppRequestSigner _requestSigner;

    /// <summary>Creates a new Hattrick API client.</summary>
    public HattrickApiClient(
        HttpClient httpClient,
        IOptions<HattrickApiOptions> options,
        IVersionRegistry versionRegistry,
        IServiceProvider serviceProvider,
        IChppRequestSigner requestSigner)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _versionRegistry = versionRegistry ?? throw new ArgumentNullException(nameof(versionRegistry));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _requestSigner = requestSigner ?? throw new ArgumentNullException(nameof(requestSigner));

        _httpClient.Timeout = _options.RequestTimeout;
    }    /// <inheritdoc/>

    public async Task<HattrickResponse<TDomain>> ExecuteAsync<TDomain>(
        HattrickRequest request,
        CancellationToken cancellationToken = default) where TDomain : class
    {
        ArgumentNullException.ThrowIfNull(request);

        var version = _versionRegistry.ResolveVersion(request.FileName, request.Version);

        using var signedRequest = CreateSignedRequest(request, version);
        using var response = await _httpClient.SendAsync(signedRequest, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        
        var wrapper = await DeserializeWrapperAsync(stream, cancellationToken);

        if (wrapper.Error is not null)
        {
            return new HattrickResponse<TDomain>
            {
                FileName = wrapper.FileName,
                Version = wrapper.Version,
                UserId = wrapper.UserId,
                FetchedDate = wrapper.FetchedDate,
                Error = wrapper.Error,
                Data = null
            };
        }

        var parserFactory = GetParserFactory<TDomain>();
        var parser = parserFactory.GetParser(version);
        
        stream.Position = 0;
        var data = await parser.ParseAsync(stream, cancellationToken);

        return new HattrickResponse<TDomain>
        {
            FileName = wrapper.FileName,
            Version = wrapper.Version,
            UserId = wrapper.UserId,
            FetchedDate = wrapper.FetchedDate,
            Data = data,
            Error = null
        };
    }

    /// <summary>Builds the signed CHPP request for <paramref name="request"/>.</summary>
    internal HttpRequestMessage CreateSignedRequest(HattrickRequest request, string version)
    {
        var parameters = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["version"] = version
        };

        foreach (var (name, value) in GetQueryParameters(request))
        {
            parameters[name] = value;
        }

        return _requestSigner.CreateRequest(
            request.FileName,
            parameters,
            new OAuthAccessToken(request.AccessToken, request.AccessTokenSecret));
    }

    /// <summary>
    /// Reads the properties marked with <see cref="QueryParameterAttribute"/>. The name is the attribute's
    /// <see cref="QueryParameterAttribute.Name"/> or the property name in camelCase. Booleans are sent as
    /// <c>true</c>/<c>false</c> and numbers and dates with the invariant culture.
    /// </summary>
    internal static IEnumerable<KeyValuePair<string, string?>> GetQueryParameters(HattrickRequest request)
    {
        foreach (var property in request.GetType().GetProperties())
        {
            var attribute = property.GetCustomAttribute<QueryParameterAttribute>(inherit: true);
            if (attribute is null)
            {
                continue;
            }

            var name = attribute.Name ?? char.ToLowerInvariant(property.Name[0]) + property.Name[1..];
            yield return new(name, FormatValue(property.GetValue(request)));
        }
    }

    private static string? FormatValue(object? value) => value switch
    {
        null => null,
        bool b => b ? "true" : "false",
        DateTime d => d.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        Enum e => Convert.ToInt64(e, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()
    };

    private static Task<ResponseWrapper> DeserializeWrapperAsync(Stream stream, CancellationToken cancellationToken)
    {
        var serializer = new XmlSerializer(typeof(ResponseWrapper));
        using var reader = XmlReader.Create(stream, new XmlReaderSettings
        {
            Async = true,
            IgnoreWhitespace = true,
            IgnoreComments = true
        });

        var wrapper = (ResponseWrapper?)serializer.Deserialize(reader);        return Task.FromResult(wrapper ?? throw new HattrickApiException("Failed to deserialize response wrapper."));
    }

    private IParserFactory<TDomain> GetParserFactory<TDomain>() where TDomain : class
    {
        var factory = _serviceProvider.GetService(typeof(IParserFactory<TDomain>)) as IParserFactory<TDomain>;
        
        if (factory is null)
        {
            throw new HattrickApiException(
                $"No parser factory registered for type '{typeof(TDomain).Name}'.");
        }

        return factory;
    }

    /// <summary>
    /// Internal XML wrapper for Hattrick API responses.
    /// </summary>
    [XmlRoot("HattrickData")]
    public sealed class ResponseWrapper
    {
        /// <summary>The file name from the response.</summary>
        [XmlElement("FileName")]
        public string FileName { get; set; } = string.Empty;

        /// <summary>The API version from the response.</summary>
        [XmlElement("Version")]
        public string Version { get; set; } = string.Empty;

        /// <summary>The user ID associated with the request.</summary>
        [XmlElement("UserID")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>The fetched date as a string.</summary>
        [XmlElement("FetchedDate")]
        public string FetchedDateString { get; set; } = string.Empty;

        /// <summary>When the data was fetched.</summary>
        public DateTime FetchedDate => DateTime.ParseExact(
            FetchedDateString,
            "yyyy-MM-dd HH:mm:ss",
            System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>Error XML if present.</summary>
        [XmlElement("Error")]
        public ErrorXml? ErrorXml { get; set; }

        /// <summary>Parsed error information.</summary>
        public HattrickError? Error => ErrorXml is null ? null : new HattrickError
        {
            Message = ErrorXml.Message,
            Code = ErrorXml.Code,
            Guid = ErrorXml.Guid,
            Server = ErrorXml.Server,
            Request = ErrorXml.Request,
            LineNumber = ErrorXml.LineNumber == 0 ? null : ErrorXml.LineNumber
        };
    }

    /// <summary>Error element of a Hattrick API response.</summary>
    public sealed class ErrorXml
    {
        /// <summary>The error message.</summary>
        [XmlElement("Error")]
        public string Message { get; set; } = string.Empty;

        /// <summary>The error code.</summary>
        [XmlElement("ErrorCode")]
        public int Code { get; set; }

        /// <summary>Error GUID for tracking.</summary>
        [XmlElement("ErrorGUID")]
        public string? Guid { get; set; }

        /// <summary>Server that generated the error.</summary>
        [XmlElement("Server")]
        public string? Server { get; set; }

        /// <summary>The request that caused the error.</summary>
        [XmlElement("Request")]
        public string? Request { get; set; }

        /// <summary>Line number where error occurred.</summary>
        [XmlElement("LineNumber")]
        public int LineNumber { get; set; }
    }
}
