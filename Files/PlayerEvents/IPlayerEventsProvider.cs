namespace i28511.Hattrick.ApiTrick.Files.PlayerEvents;

/// <summary>Provider for the playerevents file: the history events of a player.</summary>
public interface IPlayerEventsProvider
{
    /// <summary>Gets the playerevents data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The playerevents data.</returns>
    Task<PlayerEventsData> GetPlayerEventsAsync(GetPlayerEventsRequest request, CancellationToken cancellationToken = default);
}
