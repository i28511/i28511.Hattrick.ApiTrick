using System.Reflection;
using i28511.Hattrick.ApiTrick.Versioning;
using i28511.Hattrick.OAuth.Configuration;
using i28511.Hattrick.OAuth.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the Hattrick API client and the CHPP file providers.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>User-Agent sent with every request, with the library version.</summary>
    public static string UserAgent { get; } =
        "i28511.Hattrick.ApiTrick/" + (typeof(ServiceCollectionExtensions).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
            ?? typeof(ServiceCollectionExtensions).Assembly.GetName().Version?.ToString(3)
            ?? "0.0.0");

    /// <summary>
    /// Adds the Hattrick API client. Add providers with the returned builder, one by one
    /// (for example <c>AddTeamDetailsFile()</c>) or all at once (<c>AddAllReadProviders()</c>).
    /// </summary>
    public static IHattrickApiBuilder AddHattrickApiTrick(
        this IServiceCollection services,
        Action<HattrickApiOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var optionsBuilder = services.AddOptions<HattrickApiOptions>();
        if (configure is not null)
        {
            optionsBuilder.Configure(configure);
        }

        services.TryAddSingleton<IVersionRegistry, VersionRegistry>();

        // Request signing comes from i28511.Hattrick.OAuth, fed by the ApiTrick options
        // (also when they are set later with WithOAuth).
        services.AddHattrickOAuth(_ => { }).Build();
        services.AddOptions<HattrickOAuthOptions>()
            .Configure<IOptions<HattrickApiOptions>>((oauth, api) =>
            {
                oauth.ConsumerKey = api.Value.ConsumerKey;
                oauth.ConsumerSecret = api.Value.ConsumerSecret;
                oauth.ChppXmlUrl = new Uri(api.Value.BaseUrl);
                oauth.RequestTimeout = api.Value.RequestTimeout;
            });

        services.AddHttpClient<IHattrickApiClient, HattrickApiClient>(client =>
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
        });

        // The OAuth flow (request token, access token, check, invalidate) is IOAuthService
        // from i28511.Hattrick.OAuth, registered above.

        return new HattrickApiBuilder(services);
    }

    /// <summary>Sets the CHPP consumer key and secret.</summary>
    public static IHattrickApiBuilder WithOAuth(
        this IHattrickApiBuilder builder,
        string consumerKey,
        string consumerSecret)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrWhiteSpace(consumerKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(consumerSecret);

        builder.Services.Configure<HattrickApiOptions>(options =>
        {
            options.ConsumerKey = consumerKey;
            options.ConsumerSecret = consumerSecret;
        });

        return builder;
    }

    /// <summary>
    /// Registers a CHPP file in one call: its version (taken from the parser), the parser and the provider.
    /// </summary>
    public static IHattrickApiBuilder AddChppFile<TProvider, TImplementation, TDomain, TParser>(this IHattrickApiBuilder builder)
        where TProvider : class
        where TImplementation : class, TProvider
        where TDomain : class
        where TParser : Parsing.ChppParser<TDomain>, new()
    {
        ArgumentNullException.ThrowIfNull(builder);
        var parser = new TParser();
        builder.RegisterFileVersion(parser.FileName, parser.Version);
        builder.AddParser<TDomain, TParser>();
        builder.AddFileProvider<TProvider, TImplementation>();
        return builder;
    }

    /// <summary>Registers a file provider.</summary>
    public static IHattrickApiBuilder AddFileProvider<TProvider, TImplementation>(
        this IHattrickApiBuilder builder)
        where TProvider : class
        where TImplementation : class, TProvider
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.TryAddScoped<TProvider, TImplementation>();
        return builder;
    }

    /// <summary>Registers a versioned parser (once per parser type).</summary>
    public static IHattrickApiBuilder AddParser<TDomain, TParser>(
        this IHattrickApiBuilder builder)
        where TDomain : class
        where TParser : class, IVersionedParser<TDomain>
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IVersionedParser<TDomain>, TParser>());
        builder.Services.TryAddSingleton<IParserFactory<TDomain>, ParserFactory<TDomain>>();

        return builder;
    }

    /// <summary>
    /// Registers the supported versions of a file, newest first. The <see cref="IVersionRegistry"/> starts
    /// with every registered file, so requests resolve their version from the first call.
    /// </summary>
    public static IHattrickApiBuilder RegisterFileVersion(
        this IHattrickApiBuilder builder,
        string fileName,
        params string[] versions)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        if (versions.Length == 0)
        {
            throw new ArgumentException("At least one version must be specified.", nameof(versions));
        }

        builder.Services.AddSingleton(new FileVersionInfo { FileName = fileName, Versions = versions });
        return builder;
    }
}

/// <summary>Builder for configuring Hattrick API services.</summary>
public interface IHattrickApiBuilder
{
    /// <summary>The service collection.</summary>
    IServiceCollection Services { get; }
}

internal sealed class HattrickApiBuilder : IHattrickApiBuilder
{
    public HattrickApiBuilder(IServiceCollection services)
    {
        Services = services;
    }

    /// <summary>The service collection.</summary>
    public IServiceCollection Services { get; }
}
