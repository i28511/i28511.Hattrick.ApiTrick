using System.Xml.Linq;

namespace i28511.Hattrick.ApiTrick.Versioning;

/// <summary>The versions supported for one CHPP file.</summary>
public sealed record FileVersionInfo
{
    /// <summary>The file name (for example <c>matchdetails</c>).</summary>
    public required string FileName { get; init; }

    /// <summary>Supported versions, newest first.</summary>
    public required IReadOnlyList<string> Versions { get; init; }

    /// <summary>The newest supported version, used when a request does not name one.</summary>
    public string LatestVersion => Versions[0];
}

/// <summary>Registry of the CHPP files and versions the registered providers support.</summary>
public interface IVersionRegistry
{
    /// <summary>Gets the version information for a file; throws when the file is not registered.</summary>
    FileVersionInfo GetVersionInfo(string fileName);

    /// <summary>
    /// The version to request: <paramref name="requestedVersion"/> when it is supported, the latest when it
    /// is null. Throws, listing the supported versions, when the requested version is not supported.
    /// </summary>
    string ResolveVersion(string fileName, string? requestedVersion);

    /// <summary>Whether <paramref name="version"/> is supported for the file.</summary>
    bool IsVersionSupported(string fileName, string version);

    /// <summary>Registers (or replaces) the versions of a file.</summary>
    void RegisterFile(FileVersionInfo versionInfo);
}

/// <summary>
/// Default registry. It starts with every <see cref="FileVersionInfo"/> registered in dependency injection
/// (see <c>RegisterFileVersion</c>), so the first request already resolves its version.
/// </summary>
public sealed class VersionRegistry : IVersionRegistry
{
    private readonly Dictionary<string, FileVersionInfo> _versions = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _lock = new();

    /// <summary>Creates an empty registry.</summary>
    public VersionRegistry() : this([])
    {
    }

    /// <summary>Creates a registry with the given files (later entries for the same file win).</summary>
    public VersionRegistry(IEnumerable<FileVersionInfo> files)
    {
        foreach (var file in files)
        {
            RegisterFile(file);
        }
    }

    /// <inheritdoc/>
    public FileVersionInfo GetVersionInfo(string fileName)
    {
        lock (_lock)
        {
            return _versions.TryGetValue(fileName, out var info)
                ? info
                : throw new HattrickApiException(
                    $"CHPP file '{fileName}' is not registered: add its provider (for example AddAllReadProviders()).");
        }
    }

    /// <inheritdoc/>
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
    }

    /// <inheritdoc/>
    public bool IsVersionSupported(string fileName, string version)
    {
        lock (_lock)
        {
            return _versions.TryGetValue(fileName, out var info)
                && info.Versions.Contains(version, StringComparer.OrdinalIgnoreCase);
        }
    }

    /// <inheritdoc/>
    public void RegisterFile(FileVersionInfo versionInfo)
    {
        ArgumentNullException.ThrowIfNull(versionInfo);

        if (versionInfo.Versions.Count == 0)
        {
            throw new ArgumentException(
                $"At least one version must be specified for file '{versionInfo.FileName}'.",
                nameof(versionInfo));
        }

        lock (_lock)
        {
            _versions[versionInfo.FileName] = versionInfo;
        }
    }
}

/// <summary>Parser for one version of a CHPP file.</summary>
public interface IVersionedParser<TDomain> where TDomain : class
{
    /// <summary>The version this parser handles.</summary>
    string Version { get; }

    /// <summary>Maps the response document to the domain model.</summary>
    TDomain Parse(XDocument document);
}

/// <summary>Finds the parser for a version.</summary>
public interface IParserFactory<TDomain> where TDomain : class
{
    /// <summary>Gets the parser for <paramref name="version"/>.</summary>
    IVersionedParser<TDomain> GetParser(string version);
}

/// <summary>Parser factory over the parsers registered in dependency injection.</summary>
public sealed class ParserFactory<TDomain> : IParserFactory<TDomain> where TDomain : class
{
    private readonly IEnumerable<IVersionedParser<TDomain>> _parsers;

    /// <summary>Creates a new parser factory.</summary>
    public ParserFactory(IEnumerable<IVersionedParser<TDomain>> parsers)
    {
        _parsers = parsers;
    }

    /// <inheritdoc/>
    public IVersionedParser<TDomain> GetParser(string version) =>
        _parsers.FirstOrDefault(p => p.Version.Equals(version, StringComparison.OrdinalIgnoreCase))
        ?? throw new HattrickApiException($"No parser found for version '{version}' of type '{typeof(TDomain).Name}'.");
}
