using i28511.Hattrick.ApiTrick.Files.StaffAvatars;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the staffavatars file.</summary>
public static class StaffAvatarsExtensions
{
    /// <summary>Adds the staffavatars provider (<see cref="IStaffAvatarsProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddStaffAvatarsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IStaffAvatarsProvider, StaffAvatarsProvider, StaffAvatarsData, i28511.Hattrick.ApiTrick.Files.StaffAvatars.V1_1.StaffAvatarsParser>();
}
