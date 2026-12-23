using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace i28511.Hattrick.ApiTrick.Tests.TestHelpers;

/// <summary>
/// A fake CHPP server: answers every request with a queued response (a sample by default) and records
/// the requests, including the POST body.
/// </summary>
public sealed class FakeChpp : HttpMessageHandler
{
    private readonly Queue<Func<HttpResponseMessage>> _responses = new();

    /// <summary>The requests received.</summary>
    public List<RecordedRequest> Requests { get; } = [];

    /// <summary>The last request received.</summary>
    public RecordedRequest Last => Requests[^1];

    /// <summary>Queues a sample from tests/Samples as a 200 response.</summary>
    public FakeChpp RespondWithSample(string name) => RespondWith(Samples.Text(name));

    /// <summary>Queues a 200 response with <paramref name="xml"/>.</summary>
    public FakeChpp RespondWith(string xml, HttpStatusCode status = HttpStatusCode.OK)
    {
        _responses.Enqueue(() => new HttpResponseMessage(status)
        {
            Content = new StringContent(xml, Encoding.UTF8, "text/xml")
        });
        return this;
    }

    /// <summary>Queues a CHPP error response.</summary>
    public FakeChpp RespondWithError(int code, string message = "Error") => RespondWith($"""
        <?xml version="1.0" encoding="utf-8"?>
        <HattrickData>
          <FileName>chpperror.xml</FileName>
          <Version>1.0</Version>
          <UserID>0</UserID>
          <FetchedDate>2026-12-23 10:00:00</FetchedDate>
          <Error>{message}</Error>
          <ErrorCode>{code}</ErrorCode>
          <ErrorGUID>5a9c7e1d-0000-0000-0000-000000000000</ErrorGUID>
          <Server>CHPP</Server>
          <Request>/chppxml.ashx</Request>
        </HattrickData>
        """);

    /// <summary>Builds a service provider with the ApiTrick client talking to this fake server.</summary>
    public ServiceProvider BuildServices(Action<IHattrickApiBuilder> addProviders)
    {
        var services = new ServiceCollection().AddLogging();
        var builder = services.AddHattrickApiTrick(o =>
        {
            o.ConsumerKey = "consumer_key";
            o.ConsumerSecret = "consumer_secret";
        });
        addProviders(builder);
        services.AddHttpClient<IHattrickApiClient, HattrickApiClient>().ConfigurePrimaryHttpMessageHandler(() => this);
        return services.BuildServiceProvider();
    }

    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add(new RecordedRequest(request.Method, request.RequestUri!, body, request.Content?.Headers.ContentType?.MediaType));
        return _responses.Count > 0
            ? _responses.Dequeue()()
            : throw new InvalidOperationException($"Unexpected CHPP request: {request.RequestUri}");
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        // Owned by the test, not by the HttpClient pipeline.
    }
}

/// <summary>A request received by <see cref="FakeChpp"/>.</summary>
public sealed record RecordedRequest(HttpMethod Method, Uri Uri, string? Body, string? ContentType)
{
    /// <summary>The query string parameters, decoded.</summary>
    public IReadOnlyDictionary<string, string> Query => Decode(Uri.Query.TrimStart('?'));

    /// <summary>The form parameters of a POST body, decoded.</summary>
    public IReadOnlyDictionary<string, string> Form => Decode(Body ?? "");

    private static Dictionary<string, string> Decode(string text) =>
        text.Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split('=', 2))
            .ToDictionary(p => Uri.UnescapeDataString(p[0]), p => p.Length > 1 ? Uri.UnescapeDataString(p[1].Replace('+', ' ')) : "");
}

/// <summary>Access token values for requests in tests.</summary>
public static class TestToken
{
    /// <summary>Access token.</summary>
    public const string Token = "access_token";

    /// <summary>Access token secret.</summary>
    public const string Secret = "access_secret";
}
