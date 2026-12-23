using i28511.Hattrick.ApiTrick.Files.MatchesArchive;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the matchesarchive file.</summary>
public static class MatchesArchiveExtensions
{
    /// <summary>Adds the matchesarchive provider (<see cref="IMatchesArchiveProvider"/>), version 1.6.</summary>
    public static IHattrickApiBuilder AddMatchesArchiveFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchesArchiveProvider, MatchesArchiveProvider, MatchesArchiveData, i28511.Hattrick.ApiTrick.Files.MatchesArchive.V1_6.MatchesArchiveParser>();
}
