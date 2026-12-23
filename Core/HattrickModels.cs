using System.Net;
using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Core;

/// <summary>
/// Base request for all Hattrick CHPP calls. Properties marked with <see cref="QueryParameterAttribute"/>
/// go in the query string; properties marked with <see cref="FormParameterAttribute"/> go in the body of a
/// signed POST request.
/// </summary>
public abstract record HattrickRequest
{
    /// <summary>OAuth access token of the user.</summary>
    public required string AccessToken { get; init; }

    /// <summary>OAuth access token secret of the user.</summary>
    public required string AccessTokenSecret { get; init; }

    /// <summary>CHPP file version to request. Null uses the latest version registered for the file.</summary>
    public string? Version { get; init; }

    /// <summary>The CHPP file name (the <c>file</c> parameter).</summary>
    internal abstract string FileName { get; }

    /// <summary>The extended permission a write action needs, or null for reads and free actions.</summary>
    internal virtual OAuthScope? RequiredScope => null;
}

/// <summary>A parsed CHPP response: the common header plus the file's data.</summary>
public sealed record HattrickResponse<T> where T : class
{
    /// <summary>The file name the server reports (for example <c>teamdetails.xml</c>).</summary>
    public required string FileName { get; init; }

    /// <summary>The version the server answered with.</summary>
    public required string Version { get; init; }

    /// <summary>The ID of the user the access token belongs to, when present.</summary>
    public long? UserId { get; init; }

    /// <summary>When the server produced the response (Hattrick time).</summary>
    public DateTime? FetchedDate { get; init; }

    /// <summary>The parsed data.</summary>
    public required T Data { get; init; }
}

/// <summary>An error element returned by CHPP.</summary>
public sealed record HattrickError
{
    /// <summary>Error message.</summary>
    public required string Message { get; init; }

    /// <summary>CHPP error code (for example 51 for an unknown match).</summary>
    public required int Code { get; init; }

    /// <summary>Error GUID, useful when reporting the problem to Hattrick.</summary>
    public string? Guid { get; init; }

    /// <summary>Server that generated the error.</summary>
    public string? Server { get; init; }

    /// <summary>The request as the server saw it.</summary>
    public string? Request { get; init; }
}

/// <summary>
/// Thrown when a CHPP call fails: an HTTP error (<see cref="HttpStatus"/>), a CHPP error element
/// (<see cref="Error"/>), an unsupported version, or a response that cannot be parsed.
/// Messages never contain tokens or signatures.
/// </summary>
public class HattrickApiException : Exception
{
    /// <summary>Creates an exception from a CHPP error element.</summary>
    public HattrickApiException(HattrickError error)
        : base($"Hattrick API error {error.Code}: {error.Message}")
    {
        Error = error;
    }

    /// <summary>Creates an exception for an HTTP error status.</summary>
    public HattrickApiException(HttpStatusCode status, string message) : base(message)
    {
        HttpStatus = status;
    }

    /// <summary>Creates an exception with a message.</summary>
    public HattrickApiException(string message) : base(message)
    {
    }

    /// <summary>Creates an exception with a message and inner exception.</summary>
    public HattrickApiException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>The CHPP error element, when the server returned one.</summary>
    public HattrickError? Error { get; }

    /// <summary>The HTTP status, when the server answered with an HTTP error.</summary>
    public HttpStatusCode? HttpStatus { get; }

    /// <summary>The CHPP error code, when the server returned one.</summary>
    public int? ErrorCode => Error?.Code;
}

/// <summary>
/// Thrown when Hattrick refuses a write action with HTTP 401: the access token lacks the extended permission
/// the action needs (<see cref="RequiredScope"/>), or it was revoked. Authorize the user again requesting
/// that scope (IOAuthService.BuildAuthorizeUrl with the scope), then retry.
/// </summary>
public sealed class InsufficientPermissionException : HattrickApiException
{
    /// <summary>Creates the exception for a refused action that needs <paramref name="requiredScope"/>.</summary>
    public InsufficientPermissionException(string file, string? actionType, OAuthScope requiredScope)
        : base(HttpStatusCode.Unauthorized,
            $"CHPP refused '{actionType ?? file}' on '{file}' (HTTP 401): the access token needs the extended " +
            $"permission '{requiredScope.ToScopeString()}' (or it was revoked). Authorize again requesting that scope.")
    {
        RequiredScope = requiredScope;
    }

    /// <summary>The extended permission the action needs.</summary>
    public OAuthScope RequiredScope { get; }
}

/// <summary>Marks a request property as a query string parameter.</summary>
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

/// <summary>
/// Marks a request property as a form parameter: the request is sent as a signed POST with the
/// parameter in an <c>application/x-www-form-urlencoded</c> body.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class FormParameterAttribute : Attribute
{
    /// <summary>Uses <paramref name="name"/> as the parameter name, exactly as CHPP expects it.</summary>
    public FormParameterAttribute(string name)
    {
        Name = name;
    }

    /// <summary>The CHPP parameter name.</summary>
    public string Name { get; }
}
