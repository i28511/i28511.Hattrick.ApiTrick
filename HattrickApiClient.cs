using System.Globalization;
using System.Net;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;
using i28511.Hattrick.ApiTrick.Versioning;
using i28511.Hattrick.OAuth.Abstractions;
using i28511.Hattrick.OAuth.Models;
using Microsoft.Extensions.Options;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Sends CHPP requests and parses the responses.</summary>
public interface IHattrickApiClient
{
    /// <summary>
    /// Sends <paramref name="request"/> (a signed GET, or a signed POST when a form parameter has a
    /// value) and parses the response with the parser registered for <typeparamref name="TDomain"/>
    /// and the resolved version.
    /// </summary>
    /// <exception cref="HattrickApiException">
    /// HTTP error, CHPP error element, unsupported version or unparseable response.
    /// </exception>
    /// <exception cref="InsufficientPermissionException">
    /// A write action refused because the token lacks its extended permission.
    /// </exception>
    Task<HattrickResponse<TDomain>> ExecuteAsync<TDomain>(
        HattrickRequest request,
        CancellationToken cancellationToken = default) where TDomain : class;
}

/// <summary>
/// Default client. Requests are signed by <see cref="IChppRequestSigner"/> from the i28511.Hattrick.OAuth
/// package; tokens travel in each request and are never stored.
/// </summary>
public sealed class HattrickApiClient : IHattrickApiClient
{
    private readonly HttpClient _httpClient;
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
        ArgumentNullException.ThrowIfNull(options);
        _versionRegistry = versionRegistry ?? throw new ArgumentNullException(nameof(versionRegistry));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _requestSigner = requestSigner ?? throw new ArgumentNullException(nameof(requestSigner));

        _httpClient.Timeout = options.Value.RequestTimeout;
    }

    /// <inheritdoc/>
    public async Task<HattrickResponse<TDomain>> ExecuteAsync<TDomain>(
        HattrickRequest request,
        CancellationToken cancellationToken = default) where TDomain : class
    {
        ArgumentNullException.ThrowIfNull(request);

        // Resolved before anything is sent: an unsupported version never reaches the server.
        var version = _versionRegistry.ResolveVersion(request.FileName, request.Version);
        var parser = GetParserFactory<TDomain>().GetParser(version);

        using var signedRequest = CreateSignedRequest(request, version);
        using var response = await _httpClient.SendAsync(signedRequest, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            // CHPP answers a write action the token has no extended permission for with HTTP 401.
            if (response.StatusCode == HttpStatusCode.Unauthorized && request.RequiredScope is { } scope)
            {
                throw new InsufficientPermissionException(request.FileName, ActionTypeOf(request), scope);
            }

            throw HttpError(request.FileName, response.StatusCode);
        }

        var document = ParseDocument(request.FileName, body);
        var root = document.Root!;

        if (ReadError(root) is { } error)
        {
            throw new HattrickApiException(error);
        }

        return new HattrickResponse<TDomain>
        {
            FileName = root.OptStr("FileName") ?? request.FileName,
            Version = root.OptStr("Version") ?? version,
            UserId = TryRead(() => root.OptLong("UserID")),
            FetchedDate = TryRead(() => root.OptDate("FetchedDate")),
            Data = parser.Parse(document)
        };
    }

    /// <summary>Builds the signed CHPP request for <paramref name="request"/>.</summary>
    internal HttpRequestMessage CreateSignedRequest(HattrickRequest request, string version)
    {
        var query = new Dictionary<string, string?>(StringComparer.Ordinal) { ["version"] = version };
        foreach (var (name, value) in GetQueryParameters(request))
        {
            query[name] = value;
        }

        var token = new OAuthAccessToken(request.AccessToken, request.AccessTokenSecret);
        var form = GetFormParameters(request).Where(p => p.Value is not null).ToList();

        if (form.Count == 0)
        {
            return _requestSigner.CreateRequest(request.FileName, query, token);
        }

        return _requestSigner.CreatePostRequest(
            request.FileName,
            query,
            form.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal),
            token);
    }

    /// <summary>
    /// Reads the properties marked with <see cref="QueryParameterAttribute"/>. The name is the attribute's
    /// <see cref="QueryParameterAttribute.Name"/> or the property name in camelCase. Booleans are sent as
    /// <c>true</c>/<c>false</c>, dates as <c>yyyy-MM-dd</c> (or with the time when it is not midnight),
    /// enumerations as their number and other values with the invariant culture.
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

    /// <summary>Reads the properties marked with <see cref="FormParameterAttribute"/>.</summary>
    internal static IEnumerable<KeyValuePair<string, string?>> GetFormParameters(HattrickRequest request)
    {
        foreach (var property in request.GetType().GetProperties())
        {
            if (property.GetCustomAttribute<FormParameterAttribute>(inherit: true) is { } attribute)
            {
                yield return new(attribute.Name, FormatValue(property.GetValue(request)));
            }
        }
    }

    /// <summary>Formats a parameter value as CHPP expects it.</summary>
    internal static string? FormatValue(object? value) => value switch
    {
        null => null,
        bool b => b ? "true" : "false",
        DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime d when d.TimeOfDay == TimeSpan.Zero => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime d => d.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        Enum e => Convert.ToInt64(e, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()
    };

    private static string? ActionTypeOf(HattrickRequest request) =>
        GetQueryParameters(request).FirstOrDefault(p => p.Key == "actionType").Value;

    private static HattrickApiException HttpError(string file, HttpStatusCode status)
    {
        var reason = status switch
        {
            HttpStatusCode.Unauthorized => "authentication failed: the consumer key or the access token is invalid or was revoked",
            HttpStatusCode.Forbidden => "access denied",
            HttpStatusCode.NotFound => "the file or action does not exist",
            >= HttpStatusCode.InternalServerError => "server error, try again later",
            _ => "request failed"
        };

        return new HattrickApiException(status, $"CHPP request for '{file}' returned HTTP {(int)status}: {reason}.");
    }

    private static XDocument ParseDocument(string file, string body)
    {
        try
        {
            var document = XDocument.Parse(body);
            return document.Root is null
                ? throw new HattrickApiException($"CHPP response for '{file}' is empty.")
                : document;
        }
        catch (XmlException ex)
        {
            throw new HattrickApiException($"CHPP response for '{file}' is not valid XML.", ex);
        }
    }

    /// <summary>Reads the CHPP error element, if the response is an error.</summary>
    internal static HattrickError? ReadError(XElement root)
    {
        if (root.Element("ErrorCode") is not { } code)
        {
            return null;
        }

        return new HattrickError
        {
            Code = int.TryParse(code.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : -1,
            Message = root.OptStr("Error") ?? "Unknown CHPP error",
            Guid = root.OptStr("ErrorGUID"),
            Server = root.OptStr("Server"),
            Request = root.OptStr("Request")
        };
    }

    private static T? TryRead<T>(Func<T?> read) where T : struct
    {
        try
        {
            return read();
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private IParserFactory<TDomain> GetParserFactory<TDomain>() where TDomain : class =>
        _serviceProvider.GetService(typeof(IParserFactory<TDomain>)) as IParserFactory<TDomain>
        ?? throw new HattrickApiException($"No parser registered for '{typeof(TDomain).Name}': add its provider.");
}
