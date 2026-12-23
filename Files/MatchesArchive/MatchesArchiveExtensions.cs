namespace i28511.Hattrick.ApiTrick.Files.MatchesArchive;

/// <summary>Registration of the matchesarchive file.</summary>
public static class MatchesArchiveExtensions
{
    /// <summary>Adds the matchesarchive provider (<see cref="IMatchesArchiveProvider"/>), version 1.6.</summary>
    public static IHattrickApiBuilder AddMatchesArchiveFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchesArchiveProvider, MatchesArchiveProvider, MatchesArchiveData, V1_6.MatchesArchiveParser>();
}
