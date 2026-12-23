namespace i28511.Hattrick.ApiTrick.Files.Training;

/// <summary>Provider for the training file: the training settings of a team.</summary>
public interface ITrainingProvider
{
    /// <summary>Gets the training data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The training data.</returns>
    Task<TrainingData> GetTrainingAsync(GetTrainingRequest request, CancellationToken cancellationToken = default);
}
