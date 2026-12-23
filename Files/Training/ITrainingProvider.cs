namespace i28511.Hattrick.ApiTrick.Files.Training;

/// <summary>Provider for the training file: the training settings of a team.</summary>
public interface ITrainingProvider
{
    /// <summary>Gets the training data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The training data.</returns>
    Task<TrainingData> GetTrainingAsync(GetTrainingRequest request, CancellationToken cancellationToken = default);

    /// <summary>Sets the training (write action, needs <c>set_training</c>) and returns the training after the change.</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>set_training</c>.</exception>
    Task<TrainingData> SetTrainingAsync(SetTrainingRequest request, CancellationToken cancellationToken = default);
}
