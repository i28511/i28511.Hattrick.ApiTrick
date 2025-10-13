using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace i28511.Hattrick.ApiTrick;

/// <summary>
/// OAuth 1.0a provider for Hattrick CHPP API.
/// </summary>
public class HattrickOAuthProvider : IOAuthProvider
{
    private readonly HttpClient _httpClient;
    private readonly HattrickApiOptions _options;
    
    private const string RequestTokenUrl = "https://chpp.hattrick.org/oauth/request_token.ashx";
    private const string AuthorizeUrl = "https://chpp.hattrick.org/oauth/authorize.aspx";
    private const string AccessTokenUrl = "https://chpp.hattrick.org/oauth/access_token.ashx";

    /// <summary>
    /// Initializes a new instance of the OAuth provider.
    /// </summary>
    /// <param name="httpClient">HTTP client for making requests.</param>
    /// <param name="options">Hattrick API options.</param>
    public HattrickOAuthProvider(HttpClient httpClient, IOptions<HattrickApiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    /// <inheritdoc/>
    public async Task<(string Token, string TokenSecret)> GetRequestTokenAsync(CancellationToken ct = default)
    {
        var parameters = new Dictionary<string, string>
        {
            ["oauth_callback"] = "oob",
            ["oauth_consumer_key"] = _options.ConsumerKey,
            ["oauth_nonce"] = Guid.NewGuid().ToString("N"),
            ["oauth_signature_method"] = "HMAC-SHA1",
            ["oauth_timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            ["oauth_version"] = "1.0"
        };

        var signature = GenerateSignature("GET", RequestTokenUrl, parameters, _options.ConsumerSecret, null);
        parameters["oauth_signature"] = signature;

        var request = new HttpRequestMessage(HttpMethod.Get, RequestTokenUrl);
        request.Headers.Add("Authorization", BuildAuthHeader(parameters));

        var response = await _httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(ct);
        var parsed = ParseResponse(content);

        return (parsed["oauth_token"], parsed["oauth_token_secret"]);
    }

    /// <inheritdoc/>
    public async Task<(string AccessToken, string AccessTokenSecret)> GetAccessTokenAsync(
        string requestToken, string requestTokenSecret, string verifier, CancellationToken ct = default)
    {
        var parameters = new Dictionary<string, string>
        {
            ["oauth_consumer_key"] = _options.ConsumerKey,
            ["oauth_nonce"] = Guid.NewGuid().ToString("N"),
            ["oauth_signature_method"] = "HMAC-SHA1",
            ["oauth_timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            ["oauth_token"] = requestToken,
            ["oauth_verifier"] = verifier,
            ["oauth_version"] = "1.0"
        };

        var signature = GenerateSignature("GET", AccessTokenUrl, parameters, _options.ConsumerSecret, requestTokenSecret);
        parameters["oauth_signature"] = signature;

        var request = new HttpRequestMessage(HttpMethod.Get, AccessTokenUrl);
        request.Headers.Add("Authorization", BuildAuthHeader(parameters));

        var response = await _httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(ct);
        var parsed = ParseResponse(content);

        return (parsed["oauth_token"], parsed["oauth_token_secret"]);
    }

    /// <inheritdoc/>
    public string GetAuthorizationUrl(string requestToken)
    {
        return $"{AuthorizeUrl}?oauth_token={Uri.EscapeDataString(requestToken)}";
    }

    private static string GenerateSignature(string method, string url, Dictionary<string, string> parameters, 
        string consumerSecret, string? tokenSecret)
    {
        var sortedParams = string.Join("&", parameters.OrderBy(p => p.Key)
            .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
        
        var signatureBase = $"{method}&{Uri.EscapeDataString(url)}&{Uri.EscapeDataString(sortedParams)}";
        var signingKey = $"{Uri.EscapeDataString(consumerSecret)}&{Uri.EscapeDataString(tokenSecret ?? "")}";
        
        using var hmac = new HMACSHA1(Encoding.ASCII.GetBytes(signingKey));
        return Convert.ToBase64String(hmac.ComputeHash(Encoding.ASCII.GetBytes(signatureBase)));
    }

    private static string BuildAuthHeader(Dictionary<string, string> parameters)
    {
        var oauthParams = string.Join(", ", parameters.Where(p => p.Key.StartsWith("oauth_"))
            .OrderBy(p => p.Key)
            .Select(p => $"{Uri.EscapeDataString(p.Key)}=\"{Uri.EscapeDataString(p.Value)}\""));
        return $"OAuth {oauthParams}";
    }

    private static Dictionary<string, string> ParseResponse(string response)
    {
        return response.Split('&').Select(p => p.Split('=')).ToDictionary(
            p => Uri.UnescapeDataString(p[0]), 
            p => Uri.UnescapeDataString(p[1]));
    }
}
