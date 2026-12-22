using System.Collections.Concurrent;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>A device of a player: a real WebSocket to the game hub that keeps all messages.</summary>
internal sealed class HubProbe : IAsyncDisposable
{
    private readonly HubConnection _connection;
    private readonly ConcurrentQueue<string> _messages = [];

    private HubProbe(HubConnection connection)
    {
        _connection = connection;
        foreach (var message in new[] { "PokedexChanged", "FriendsChanged", "FeedChanged", "ChatChanged" })
            connection.On(message, () => _messages.Enqueue(message));
        foreach (var message in new[] { "TradeOffered", "TradeCompleted", "TradeClosed", "GiftReceived", "SightingsImported", "BattleChallenged", "BattleChanged" })
            connection.On<Guid>(message, id => _messages.Enqueue($"{message} {id}"));
    }

    public IReadOnlyCollection<string> Messages => _messages;

    /// <summary>Connects to a host that listens on Kestrel. A null player connects without a sign-in.</summary>
    public static async Task<HubProbe> ConnectAsync(WebApplicationFactory<Program> host, TestPlayer? player)
    {
        var address = host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        var token = player is null ? null : await player.BearerTokenAsync();
        var probe = new HubProbe(new HubConnectionBuilder()
            .WithUrl($"{address}/hubs/game", HttpTransportType.WebSockets, options => options.AccessTokenProvider = () => Task.FromResult(token))
            .Build());
        await probe._connection.StartAsync(TestContext.Current.CancellationToken);
        return probe;
    }

    public Task WaitFor(string message, int times = 1) =>
        TestHost.EventuallyAsync(() => Task.FromResult(_messages.Count(one => one == message)), count => count >= times);

    public ValueTask DisposeAsync() => _connection.DisposeAsync();
}
