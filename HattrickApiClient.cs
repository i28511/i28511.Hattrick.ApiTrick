using System.Xml;
using System.Xml.Serialization;
using System.Security.Cryptography;
using System.Text;
using i28511.Hattrick.ApiTrick.Versioning;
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
/// Default implementation of the Hattrick API client.
/// NOTE: This is a stub - requires i28511.Hattrick.OAuth package to be fully functional
/// </summary>
public sealed class HattrickApiClient : IHattrickApiClient
{
    private readonly HttpClient _httpClient;
    private readonly HattrickApiOptions _options;
    private readonly IVersionRegistry _versionRegistry;
    private readonly IServiceProvider _serviceProvider;    /// <summary>Creates a new Hattrick API client.</summary>

    public HattrickApiClient(
        HttpClient httpClient,
        IOptions<HattrickApiOptions> options,
        IVersionRegistry versionRegistry,
        IServiceProvider serviceProvider)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _versionRegistry = versionRegistry ?? throw new ArgumentNullException(nameof(versionRegistry));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        _httpClient.Timeout = _options.RequestTimeout;
    }    /// <inheritdoc/>

    public async Task<HattrickResponse<TDomain>> ExecuteAsync<TDomain>(
        HattrickRequest request,
        CancellationToken cancellationToken = default) where TDomain : class
    {
        ArgumentNullException.ThrowIfNull(request);

        var version = _versionRegistry.ResolveVersion(request.FileName, request.Version);
        var url = BuildRequestUrl(request, version);
        
        // Sign the request with OAuth
        var signedRequest = SignRequest(url, request);
        var response = await _httpClient.SendAsync(signedRequest, cancellationToken);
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

    private string BuildRequestUrl(HattrickRequest request, string version)
    {
        var uriBuilder = new UriBuilder(_options.BaseUrl);
        var query = QueryStringHelper.ParseQueryString(uriBuilder.Query);
        
        query["file"] = request.FileName;
        query["version"] = version;

        AddRequestParameters(request, query);

        // Use the QueryStringHelper to build the query string properly!
        uriBuilder.Query = QueryStringHelper.BuildQueryString(query);
        return uriBuilder.ToString();
    }

    private static void AddRequestParameters(HattrickRequest request, Dictionary<string, string> query)
    {
        var properties = request.GetType().GetProperties()
            .Where(p => p.GetCustomAttributes(typeof(QueryParameterAttribute), true).Any());

        foreach (var prop in properties)
        {
            var value = prop.GetValue(request);
            if (value is not null)
            {
                var paramName = char.ToLowerInvariant(prop.Name[0]) + prop.Name[1..];
                query[paramName] = value.ToString()!;
            }
        }
    }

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
    }    private HttpRequestMessage SignRequest(string url, HattrickRequest request)
    {
        var uri = new Uri(url);
        var baseUrl = $"{uri.Scheme}://{uri.Host}{uri.AbsolutePath}";
        
        // Use case-sensitive dictionary for OAuth
        var parameters = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["oauth_consumer_key"] = _options.ConsumerKey,
            ["oauth_nonce"] = Guid.NewGuid().ToString("N"),
            ["oauth_signature_method"] = "HMAC-SHA1",
            ["oauth_timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            ["oauth_token"] = request.AccessToken,
            ["oauth_version"] = "1.0"
        };

        // Parse query string - DON'T decode yet, use raw values
        if (!string.IsNullOrEmpty(uri.Query))
        {
            var query = uri.Query.TrimStart('?');
            foreach (var pair in query.Split('&'))
            {
                var parts = pair.Split('=', 2);
                if (parts.Length == 2)
                {
                    // Store the already-encoded value
                    parameters[parts[0]] = parts[1];
                }
            }
        }

        var signature = GenerateOAuthSignature("GET", baseUrl, parameters, 
            _options.ConsumerSecret, request.AccessTokenSecret);

        // Build auth header with ONLY oauth parameters
        var authHeader = BuildOAuthHeader(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["oauth_consumer_key"] = _options.ConsumerKey,
            ["oauth_nonce"] = parameters["oauth_nonce"],
            ["oauth_signature"] = signature,
            ["oauth_signature_method"] = "HMAC-SHA1",
            ["oauth_timestamp"] = parameters["oauth_timestamp"],
            ["oauth_token"] = request.AccessToken,
            ["oauth_version"] = "1.0"
        });

        var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
        httpRequest.Headers.Add("Authorization", authHeader);
        return httpRequest;
    }

    private static string GenerateOAuthSignature(string method, string url, 
        Dictionary<string, string> parameters, string consumerSecret, string tokenSecret)
    {
        var sortedParams = string.Join("&", parameters.OrderBy(p => p.Key)
            .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
        
        var signatureBase = $"{method}&{Uri.EscapeDataString(url)}&{Uri.EscapeDataString(sortedParams)}";
        var signingKey = $"{Uri.EscapeDataString(consumerSecret)}&{Uri.EscapeDataString(tokenSecret)}";
        
        using var hmac = new HMACSHA1(Encoding.ASCII.GetBytes(signingKey));
        return Convert.ToBase64String(hmac.ComputeHash(Encoding.ASCII.GetBytes(signatureBase)));
    }

    private static string BuildOAuthHeader(Dictionary<string, string> parameters)
    {
        var oauthParams = string.Join(", ", parameters.OrderBy(p => p.Key)
            .Select(p => $"{Uri.EscapeDataString(p.Key)}=\"{Uri.EscapeDataString(p.Value)}\""));
        return $"OAuth {oauthParams}";
    }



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
