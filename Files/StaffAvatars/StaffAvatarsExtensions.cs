namespace i28511.Hattrick.ApiTrick.Files.StaffAvatars;

/// <summary>Registration of the staffavatars file.</summary>
public static class StaffAvatarsExtensions
{
    /// <summary>Adds the staffavatars provider (<see cref="IStaffAvatarsProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddStaffAvatarsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IStaffAvatarsProvider, StaffAvatarsProvider, StaffAvatarsData, V1_1.StaffAvatarsParser>();
}
