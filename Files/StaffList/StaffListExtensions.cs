using i28511.Hattrick.ApiTrick.Files.StaffList;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the stafflist file.</summary>
public static class StaffListExtensions
{
    /// <summary>Adds the stafflist provider (<see cref="IStaffListProvider"/>), version 1.3.</summary>
    public static IHattrickApiBuilder AddStaffListFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IStaffListProvider, StaffListProvider, StaffListData, i28511.Hattrick.ApiTrick.Files.StaffList.V1_3.StaffListParser>();
}
