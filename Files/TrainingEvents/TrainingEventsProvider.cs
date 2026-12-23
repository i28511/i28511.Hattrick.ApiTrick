namespace i28511.Hattrick.ApiTrick.Files.TrainingEvents;

/// <summary>Default implementation of <see cref="ITrainingEventsProvider"/>.</summary>
public sealed class TrainingEventsProvider : ITrainingEventsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TrainingEventsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TrainingEventsData> GetTrainingEventsAsync(GetTrainingEventsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TrainingEventsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
