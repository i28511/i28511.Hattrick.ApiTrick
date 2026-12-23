namespace i28511.Hattrick.ApiTrick.Core;

/// <summary>
/// Base request for all Hattrick API calls.
/// </summary>
public abstract record HattrickRequest
{
    /// <summary>
    /// OAuth access token.
    /// </summary>
    public required string AccessToken { get; init; }

    /// <summary>
    /// OAuth access token secret.
    /// </summary>
    public required string AccessTokenSecret { get; init; }

    /// <summary>
    /// API version to use. If null, uses the latest version.
    /// </summary>
    public string? Version { get; init; }

    /// <summary>
    /// Gets the file name for this request.
    /// </summary>
    internal abstract string FileName { get; }
}

/// <summary>
/// Represents the raw XML response from Hattrick.
/// </summary>
public sealed record HattrickResponse<T> where T : class
{
    /// <summary>
    /// The file name from the response.
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>
    /// The API version from the response.
    /// </summary>
    public required string Version { get; init; }

    /// <summary>
    /// The user ID associated with the request.
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// When the data was fetched.
    /// </summary>
    public required DateTime FetchedDate { get; init; }

    /// <summary>
    /// The parsed data payload.
    /// </summary>
    public T? Data { get; init; }

    /// <summary>
    /// Error information if the request failed.
    /// </summary>
    public HattrickError? Error { get; init; }

    /// <summary>
    /// Whether the response contains an error.
    /// </summary>
    public bool IsError => Error is not null;

    /// <summary>
    /// Whether the response was successful.
    /// </summary>
    public bool IsSuccess => Error is null && Data is not null;
}

/// <summary>
/// Represents an error from the Hattrick API.
/// </summary>
public sealed record HattrickError
{
    /// <summary>
    /// Error message.
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// Error code.
    /// </summary>
    public required int Code { get; init; }

    /// <summary>
    /// Error GUID for tracking.
    /// </summary>
    public string? Guid { get; init; }

    /// <summary>
    /// Server that generated the error.
    /// </summary>
    public string? Server { get; init; }

    /// <summary>
    /// The request that caused the error.
    /// </summary>
    public string? Request { get; init; }

    /// <summary>
    /// Line number where the error occurred (if applicable).
    /// </summary>
    public int? LineNumber { get; init; }
}

/// <summary>
/// Exception thrown when a Hattrick API call fails.
/// </summary>
public sealed class HattrickApiException : Exception
{    /// <summary>The error details.</summary>
    public HattrickError Error { get; }    /// <summary>Creates an exception from an error response.</summary>

    public HattrickApiException(HattrickError error)
        : base($"Hattrick API error {error.Code}: {error.Message}")
    {
        Error = error;
    }    /// <summary>Creates an exception with a message.</summary>

    public HattrickApiException(string message) : base(message)
    {
        Error = new HattrickError
        {
            Message = message,
            Code = -1
        };
    }    /// <summary>Creates an exception with a message and inner exception.</summary>

    public HattrickApiException(string message, Exception innerException)
        : base(message, innerException)
    {
        Error = new HattrickError
        {
            Message = message,
            Code = -1
        };
    }
}

/// <summary>
/// Marks a property as a query parameter for the request.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class QueryParameterAttribute : Attribute
{
    /// <summary>Uses the property name in camelCase as the parameter name.</summary>
    public QueryParameterAttribute()
    {
    }

    /// <summary>Uses <paramref name="name"/> as the parameter name, exactly as CHPP expects it (e.g. <c>teamID</c>).</summary>
    public QueryParameterAttribute(string name)
    {
        Name = name;
    }

    /// <summary>The CHPP parameter name, or null to use the property name in camelCase.</summary>
    public string? Name { get; }
}
