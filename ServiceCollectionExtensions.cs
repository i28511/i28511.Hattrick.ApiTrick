using i28511.Hattrick.ApiTrick.Versioning;
using i28511.Hattrick.OAuth.Configuration;
using i28511.Hattrick.OAuth.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace i28511.Hattrick.ApiTrick;

/// <summary>
/// Extension methods for configuring Hattrick API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Hattrick API client services to the service collection.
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
            client.DefaultRequestHeaders.Add("User-Agent", "i28511.Hattrick.ApiTrick/1.0");
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
        });

        // The OAuth flow (request token, access token, check, invalidate) is IOAuthService
        // from i28511.Hattrick.OAuth, registered above.

        return new HattrickApiBuilder(services);
    }    /// <summary>Configures OAuth credentials.</summary>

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
    }    /// <summary>Registers a file provider.</summary>

    public static IHattrickApiBuilder AddFileProvider<TProvider, TImplementation>(
        this IHattrickApiBuilder builder)
        where TProvider : class
        where TImplementation : class, TProvider
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.TryAddScoped<TProvider, TImplementation>();
        return builder;
    }    /// <summary>Registers a versioned parser.</summary>

    public static IHattrickApiBuilder AddParser<TDomain, TParser>(
        this IHattrickApiBuilder builder)
        where TDomain : class
        where TParser : class, IVersionedParser<TDomain>
    {
        ArgumentNullException.ThrowIfNull(builder);
        
        builder.Services.AddSingleton<IVersionedParser<TDomain>, TParser>();
        builder.Services.TryAddSingleton<IParserFactory<TDomain>, ParserFactory<TDomain>>();
        
        return builder;
    }    /// <summary>Registers file version information.</summary>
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

        // Register a configuration action to execute after the service provider is built
        builder.Services.AddSingleton<IFileVersionRegistration>(sp =>
        {
            var registry = sp.GetRequiredService<IVersionRegistry>();
            registry.RegisterFile(new FileVersionInfo
            {
                FileName = fileName,
                Versions = versions
            });
            return new FileVersionRegistration(fileName, versions);
        });

        return builder;
    }

    private interface IFileVersionRegistration { }
    
    private sealed class FileVersionRegistration : IFileVersionRegistration
    {
        public FileVersionRegistration(string fileName, string[] versions) { }
    }
}

/// <summary>
/// Builder for configuring Hattrick API services.
/// </summary>
public interface IHattrickApiBuilder
{    /// <summary>The service collection.</summary>
    IServiceCollection Services { get; }
}

internal sealed class HattrickApiBuilder : IHattrickApiBuilder
{
    /// <summary>The service collection.</summary>
    public IServiceCollection Services { get; }

    public HattrickApiBuilder(IServiceCollection services)
    {
        Services = services;
    }

}
