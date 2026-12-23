using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Search;
using i28511.Hattrick.ApiTrick.Files.Search.V1_2;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class SearchTests
{
    private const string Sample = "search-1.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<SearchParser, SearchData>(Sample);

        data.Params.Should().Be(new SearchParams
        {
            SearchType = 4,
            SearchString = "Porto",
            SearchString2 = null,
            SearchId = 0,
            SearchLeagueId = 25
        });
        data.PageIndex.Should().Be(0);
        data.Pages.Should().Be(51);
        data.Results.Should().HaveCount(25);
        data.Results[0].Should().Be(new SearchResult(2231831, "Porto"));
        data.Results[^1].Should().Be(new SearchResult(2291328, "Porto - Ave e Tâmega C.P"));
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<SearchParser, SearchData>(Sample, "SearchParams", "Pages", "ResultName");

        data.Params.Should().BeNull();
        data.Pages.Should().BeNull();
        data.Results.Should().HaveCount(25).And.OnlyContain(r => r.ResultName == null);

        Samples.ParseWithout<SearchParser, SearchData>(Sample, "SearchResults").Results.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddSearchFile());
        var provider = sp.GetRequiredService<ISearchProvider>();

        await provider.GetSearchAsync(new GetSearchRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            SearchType = 2,
            SearchString = "Rui",
            SearchString2 = "Costa",
            SearchId = 123,
            SearchLeagueId = 25,
            PageIndex = 1
        });
        chpp.Last.Query.Should().Contain("file", "search").And.Contain("version", "1.2")
            .And.Contain("searchType", "2").And.Contain("searchString", "Rui").And.Contain("searchString2", "Costa")
            .And.Contain("searchID", "123").And.Contain("searchLeagueID", "25").And.Contain("pageIndex", "1");

        await provider.GetSearchAsync(new GetSearchRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            SearchType = 4,
            SearchString = "Porto"
        });
        chpp.Last.Query.Should().Contain("searchType", "4").And.Contain("searchString", "Porto")
            .And.NotContainKey("searchString2").And.NotContainKey("searchID").And.NotContainKey("searchLeagueID").And.NotContainKey("pageIndex");
    }
}
