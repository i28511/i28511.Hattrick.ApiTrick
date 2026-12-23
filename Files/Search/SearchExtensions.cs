using i28511.Hattrick.ApiTrick.Files.Search;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the search file.</summary>
public static class SearchExtensions
{
    /// <summary>Adds the search provider (<see cref="ISearchProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddSearchFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ISearchProvider, SearchProvider, SearchData, i28511.Hattrick.ApiTrick.Files.Search.V1_2.SearchParser>();
}
