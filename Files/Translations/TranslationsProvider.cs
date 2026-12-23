namespace i28511.Hattrick.ApiTrick.Files.Translations;

/// <summary>Default implementation of <see cref="ITranslationsProvider"/>.</summary>
public sealed class TranslationsProvider : ITranslationsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TranslationsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TranslationsData> GetTranslationsAsync(
        GetTranslationsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TranslationsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
