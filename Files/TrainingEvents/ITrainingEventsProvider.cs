namespace i28511.Hattrick.ApiTrick.Files.TrainingEvents;

/// <summary>Provider for the trainingevents file: the skill changes of a player.</summary>
public interface ITrainingEventsProvider
{
    /// <summary>Gets the trainingevents data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The trainingevents data.</returns>
    Task<TrainingEventsData> GetTrainingEventsAsync(GetTrainingEventsRequest request, CancellationToken cancellationToken = default);
}
