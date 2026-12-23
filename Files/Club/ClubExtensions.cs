using i28511.Hattrick.ApiTrick.Files.Club;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the club file.</summary>
public static class ClubExtensions
{
    /// <summary>Adds the club provider (<see cref="IClubProvider"/>), version 1.5.</summary>
    public static IHattrickApiBuilder AddClubFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IClubProvider, ClubProvider, ClubData, i28511.Hattrick.ApiTrick.Files.Club.V1_5.ClubParser>();
}
