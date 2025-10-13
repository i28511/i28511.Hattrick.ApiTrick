namespace i28511.Hattrick.ApiTrick.Versioning;

/// <summary>
/// Represents a file version configuration.
/// </summary>
public sealed record FileVersionInfo
{
    /// <summary>
    /// The file name (e.g., "matchdetails").
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>
    /// Available versions in descending order (newest first).
    /// </summary>
    public required IReadOnlyList<string> Versions { get; init; }

    /// <summary>
    /// The default/latest version.
    /// </summary>
    public string LatestVersion => Versions[0];
}

/// <summary>
/// Registry for file versions and their configurations.
/// </summary>
public interface IVersionRegistry
{
    /// <summary>
    /// Gets version information for a file.
    /// </summary>
    FileVersionInfo GetVersionInfo(string fileName);

    /// <summary>
    /// Resolves the version to use for a request.
    /// </summary>
    string ResolveVersion(string fileName, string? requestedVersion);

    /// <summary>
    /// Checks if a version exists for a file.
    /// </summary>
    bool IsVersionSupported(string fileName, string version);

    /// <summary>
    /// Registers a new file version configuration.
    /// </summary>
    void RegisterFile(FileVersionInfo versionInfo);
}

/// <summary>
/// Default implementation of version registry.
/// </summary>
public sealed class VersionRegistry : IVersionRegistry
{
    private readonly Dictionary<string, FileVersionInfo> _versions = new(StringComparer.OrdinalIgnoreCase);    /// <inheritdoc/>

    public FileVersionInfo GetVersionInfo(string fileName)
    {
        if (!_versions.TryGetValue(fileName, out var info))
        {
            throw new HattrickApiException($"File '{fileName}' is not registered in the version registry.");
        }
        return info;
    }    /// <inheritdoc/>

    public string ResolveVersion(string fileName, string? requestedVersion)
    {
        var info = GetVersionInfo(fileName);

        if (requestedVersion is null)
        {
            return info.LatestVersion;
        }

        if (!info.Versions.Contains(requestedVersion, StringComparer.OrdinalIgnoreCase))
        {
            throw new HattrickApiException(
                $"Version '{requestedVersion}' is not supported for file '{fileName}'. " +
                $"Supported versions: {string.Join(", ", info.Versions)}");
        }

        return requestedVersion;
    }    /// <inheritdoc/>

    public bool IsVersionSupported(string fileName, string version)
    {
        if (!_versions.TryGetValue(fileName, out var info))
        {
            return false;
        }

        return info.Versions.Contains(version, StringComparer.OrdinalIgnoreCase);
    }    /// <inheritdoc/>

    public void RegisterFile(FileVersionInfo versionInfo)
    {
        ArgumentNullException.ThrowIfNull(versionInfo);

        if (versionInfo.Versions.Count == 0)
        {
            throw new ArgumentException(
                $"At least one version must be specified for file '{versionInfo.FileName}'.",
                nameof(versionInfo));
        }

        _versions[versionInfo.FileName] = versionInfo;
    }
}

/// <summary>
/// Marker interface for version-specific parsers.
/// </summary>
public interface IVersionedParser<TDomain> where TDomain : class
{
    /// <summary>
    /// The version this parser handles.
    /// </summary>
    string Version { get; }

    /// <summary>
    /// Parses the XML stream into a domain model.
    /// </summary>
    Task<TDomain> ParseAsync(Stream xmlStream, CancellationToken cancellationToken);
}

/// <summary>
/// Factory for creating version-specific parsers.
/// </summary>
public interface IParserFactory<TDomain> where TDomain : class
{
    /// <summary>
    /// Gets a parser for the specified version.
    /// </summary>
    IVersionedParser<TDomain> GetParser(string version);
}

/// <summary>
/// Default parser factory implementation using dependency injection.
/// </summary>
public sealed class ParserFactory<TDomain> : IParserFactory<TDomain> where TDomain : class
{
    private readonly IEnumerable<IVersionedParser<TDomain>> _parsers;    /// <summary>Creates a new parser factory.</summary>

    public ParserFactory(IEnumerable<IVersionedParser<TDomain>> parsers)
    {
        _parsers = parsers;
    }    /// <inheritdoc/>

    public IVersionedParser<TDomain> GetParser(string version)
    {
        var parser = _parsers.FirstOrDefault(p => 
            p.Version.Equals(version, StringComparison.OrdinalIgnoreCase));

        if (parser is null)
        {
            throw new HattrickApiException(
                $"No parser found for version '{version}' of type '{typeof(TDomain).Name}'.");
        }

        return parser;
    }
}
