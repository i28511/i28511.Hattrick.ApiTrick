namespace i28511.Hattrick.ApiTrick;

/// <summary>
/// Configuration options for the Hattrick API client.
/// </summary>
public sealed class HattrickApiOptions
{
    /// <summary>
    /// The base URL for Hattrick CHPP API.
    /// </summary>
    public string BaseUrl { get; set; } = "https://chpp.hattrick.org/chppxml.ashx";

    /// <summary>
    /// OAuth consumer key.
    /// </summary>
    public string ConsumerKey { get; set; } = string.Empty;

    /// <summary>
    /// OAuth consumer secret.
    /// </summary>
    public string ConsumerSecret { get; set; } = string.Empty;

    /// <summary>
    /// Default timeout for HTTP requests.
    /// </summary>
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Whether to enable automatic retries on transient failures.
    /// </summary>
    public bool EnableRetries { get; set; } = true;

    /// <summary>
    /// Maximum number of retry attempts.
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    /// Whether to validate XML schemas.
    /// </summary>
    public bool ValidateXmlSchema { get; set; } = false;
}
