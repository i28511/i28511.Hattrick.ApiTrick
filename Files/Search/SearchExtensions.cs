namespace i28511.Hattrick.ApiTrick.Files.Search;

/// <summary>Registration of the search file.</summary>
public static class SearchExtensions
{
    /// <summary>Adds the search provider (<see cref="ISearchProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddSearchFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ISearchProvider, SearchProvider, SearchData, V1_2.SearchParser>();
}
