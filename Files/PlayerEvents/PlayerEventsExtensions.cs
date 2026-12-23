using i28511.Hattrick.ApiTrick.Files.PlayerEvents;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the playerevents file.</summary>
public static class PlayerEventsExtensions
{
    /// <summary>Adds the playerevents provider (<see cref="IPlayerEventsProvider"/>), version 1.3.</summary>
    public static IHattrickApiBuilder AddPlayerEventsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IPlayerEventsProvider, PlayerEventsProvider, PlayerEventsData, i28511.Hattrick.ApiTrick.Files.PlayerEvents.V1_3.PlayerEventsParser>();
}
