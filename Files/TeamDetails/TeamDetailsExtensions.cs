namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>
/// Extension methods for registering TeamDetails file support.
/// </summary>
public static class TeamDetailsExtensions
{
    /// <summary>
    /// Adds TeamDetails file support to the Hattrick API builder.
    /// </summary>
    public static IHattrickApiBuilder AddTeamDetailsFile(this IHattrickApiBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Register file versions (newest first)
        builder.RegisterFileVersion("teamdetails", "3.7", "3.6", "3.5", "3.4", "3.3", "3.2", "3.1", "3.0");

        // Register parsers for each version (currently only latest)
        builder.AddParser<TeamDetailsData, V3_7.TeamDetailsParser>();

        // Register the provider
        builder.AddFileProvider<ITeamDetailsProvider, TeamDetailsProvider>();

        return builder;
    }
}
