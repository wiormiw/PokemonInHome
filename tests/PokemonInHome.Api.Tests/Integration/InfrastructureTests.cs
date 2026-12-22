using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog.Extensions.Logging;
using StackExchange.Redis;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The cache and the logs use the libraries that the design chose, not the defaults of the framework.</summary>
public sealed class InfrastructureTests(ApiFactory factory)
{
    [Fact]
    public async Task Hybrid_cache_is_fusion_cache_and_uses_redis()
    {
        using var client = factory.CreateApiClient();
        var cache = factory.Services.GetRequiredService<HybridCache>();

        await cache.SetAsync("probe", 42, cancellationToken: TestContext.Current.CancellationToken);

        cache.GetType().Namespace.ShouldNotBeNull().ShouldStartWith("ZiggyCreatures");
        var redis = factory.Services.GetRequiredService<IConnectionMultiplexer>();
        redis.GetServers()[0].Keys(pattern: "*probe*").ShouldNotBeEmpty();
    }

    [Fact]
    public void Serilog_is_the_only_log_provider()
    {
        using var client = factory.CreateApiClient();

        factory.Services.GetRequiredService<ILoggerFactory>().ShouldBeOfType<SerilogLoggerFactory>();
    }
}
