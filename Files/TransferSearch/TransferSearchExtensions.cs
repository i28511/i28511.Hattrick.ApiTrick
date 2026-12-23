using i28511.Hattrick.ApiTrick.Files.TransferSearch;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the transfersearch file.</summary>
public static class TransferSearchExtensions
{
    /// <summary>Adds the transfersearch provider (<see cref="ITransferSearchProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddTransferSearchFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITransferSearchProvider, TransferSearchProvider, TransferSearchData, i28511.Hattrick.ApiTrick.Files.TransferSearch.V1_1.TransferSearchParser>();
}
