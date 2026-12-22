using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.StackExchangeRedis;
using PokemonInHome.Api.Realtime;
using PokemonInHome.Application.Realtime;
using StackExchange.Redis;

namespace PokemonInHome.Api.Hosting;

/// <summary>SignalR, with Redis between the instances: the outbox of one instance reaches players who are connected to another.</summary>
internal static class RealtimeHosting
{
    public static IServiceCollection AddRealtime(this IServiceCollection services)
    {
        services.AddSignalR().AddStackExchangeRedis();
        // The cache uses the same connection.
        services.AddOptions<RedisOptions>().Configure<IConnectionMultiplexer>((options, redis) =>
        {
            options.Configuration.ChannelPrefix = RedisChannel.Literal("pokemon-in-home");
            options.ConnectionFactory = _ => Task.FromResult(redis);
        });
        services.AddSingleton<IUserIdProvider, PlayerIdProvider>();
        services.AddSingleton<IGameNotifier, GameNotifier>();
        return services;
    }

    /// <summary>A connection stays open for hours, so the request timeout is off here.</summary>
    public static void MapRealtime(this IEndpointRouteBuilder app) =>
        app.MapHub<GameHub>($"{AuthHosting.Hubs}/game").DisableRequestTimeout();
}
