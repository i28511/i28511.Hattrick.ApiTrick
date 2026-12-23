namespace i28511.Hattrick.ApiTrick.Files.Training;

/// <summary>Default implementation of <see cref="ITrainingProvider"/>.</summary>
public sealed class TrainingProvider : ITrainingProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TrainingProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TrainingData> GetTrainingAsync(GetTrainingRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TrainingData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }

    /// <inheritdoc/>
    public async Task<TrainingData> SetTrainingAsync(SetTrainingRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TrainingData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
