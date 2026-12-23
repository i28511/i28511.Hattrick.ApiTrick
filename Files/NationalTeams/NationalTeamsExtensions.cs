using i28511.Hattrick.ApiTrick.Files.NationalTeams;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the nationalteams file.</summary>
public static class NationalTeamsExtensions
{
    /// <summary>Adds the nationalteams provider (<see cref="INationalTeamsProvider"/>), version 1.6.</summary>
    public static IHattrickApiBuilder AddNationalTeamsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<INationalTeamsProvider, NationalTeamsProvider, NationalTeamsData, i28511.Hattrick.ApiTrick.Files.NationalTeams.V1_6.NationalTeamsParser>();
}
