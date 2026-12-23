using FluentAssertions;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using i28511.Hattrick.ApiTrick.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Core;

public class AllProvidersTests
{
    private static readonly IReadOnlyList<Type> ProviderInterfaces = typeof(HattrickApiClient).Assembly.GetTypes()
        .Where(t => t.IsInterface && t.Namespace?.StartsWith("i28511.Hattrick.ApiTrick.Files.") == true && t.Name.EndsWith("Provider"))
        .ToList();

    [Fact]
    public void AddAllReadProviders_RegistersEveryCatalogFile()
    {
        using var sp = new FakeChpp().BuildServices(b => b.AddAllReadProviders());
        using var scope = sp.CreateScope();

        var resolved = ProviderInterfaces.Select(t => scope.ServiceProvider.GetService(t)).Where(p => p is not null).ToList();

        ProviderInterfaces.Should().HaveCount(Catalog.ReadFiles.Length);
        resolved.Should().HaveCount(Catalog.ReadFiles.Length, "every provider of the catalog resolves");

        var registry = sp.GetRequiredService<IVersionRegistry>();
        foreach (var (file, version) in Catalog.ReadFiles)
        {
            registry.ResolveVersion(file, null).Should().Be(version, file);
        }
    }

    [Fact]
    public void Providers_CanBeRegisteredOneByOne()
    {
        using var sp = new FakeChpp().BuildServices(b => b.AddPlayersFile());
        using var scope = sp.CreateScope();

        scope.ServiceProvider.GetService<i28511.Hattrick.ApiTrick.Files.Players.IPlayersProvider>().Should().NotBeNull();
        scope.ServiceProvider.GetService<i28511.Hattrick.ApiTrick.Files.MatchDetails.IMatchDetailsProvider>().Should().BeNull();
    }

    [Fact]
    public void AddAllReadProviders_TwiceIsHarmless()
    {
        using var sp = new FakeChpp().BuildServices(b => b.AddAllReadProviders().AddAllReadProviders().AddTeamDetailsFile());

        var parsers = sp.GetServices<IVersionedParser<i28511.Hattrick.ApiTrick.Files.TeamDetails.TeamDetailsData>>();
        parsers.Should().ContainSingle();
    }
}
