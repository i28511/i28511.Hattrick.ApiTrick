using System.Text.Json;

namespace i28511.Hattrick.ApiTrick;

/// <summary>
/// Simple file-based cache for OAuth tokens.
/// </summary>
public class TokenCache
{
    private readonly string _cacheFilePath;

    /// <summary>
    /// Initializes a new token cache.
    /// </summary>
    /// <param name="cacheFilePath">Optional custom cache file path.</param>
    public TokenCache(string? cacheFilePath = null)
    {
        _cacheFilePath = cacheFilePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".hattrick",
            "tokens.json"
        );
    }

    /// <summary>
    /// Saves tokens to cache.
    /// </summary>
    public void SaveTokens(string accessToken, string accessTokenSecret)
    {
        var tokens = new CachedTokens
        {
            AccessToken = accessToken,
            AccessTokenSecret = accessTokenSecret,
            CachedAt = DateTime.UtcNow
        };

        var directory = Path.GetDirectoryName(_cacheFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(tokens, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
        
        File.WriteAllText(_cacheFilePath, json);
    }

    /// <summary>
    /// Loads tokens from cache.
    /// </summary>
    public (string? AccessToken, string? AccessTokenSecret)? LoadTokens()
    {
        if (!File.Exists(_cacheFilePath))
        {
            return null;
        }

        try
        {
            var json = File.ReadAllText(_cacheFilePath);
            var tokens = JsonSerializer.Deserialize<CachedTokens>(json);

            if (tokens == null)
            {
                return null;
            }

            // Optional: Check if tokens are too old (e.g., > 90 days)
            if ((DateTime.UtcNow - tokens.CachedAt).TotalDays > 90)
            {
                Console.WriteLine("? Cached tokens are old (>90 days), re-authenticating...");
                return null;
            }

            return (tokens.AccessToken, tokens.AccessTokenSecret);
        }
        catch
        {
            // If there's any error reading the cache, return null
            return null;
        }
    }

    /// <summary>
    /// Clears the token cache.
    /// </summary>
    public void ClearTokens()
    {
        if (File.Exists(_cacheFilePath))
        {
            File.Delete(_cacheFilePath);
        }
    }

    private class CachedTokens
    {
        public string AccessToken { get; set; } = string.Empty;
        public string AccessTokenSecret { get; set; } = string.Empty;
        public DateTime CachedAt { get; set; }
    }
}
