using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Mobile;

/// <summary>What the server says while the app is open. The names are the ones of IGameClient on the server.</summary>
public sealed class GameNews(ApiClient api) : IAsyncDisposable
{
    private static readonly string[] WithoutId = ["PokedexChanged", "FriendsChanged", "ChatChanged"];
    private static readonly string[] WithId = ["TradeOffered", "TradeCompleted", "TradeClosed", "GiftReceived", "BattleChallenged", "BattleChanged"];
    private HubConnection? _connection;

    /// <summary>The name of the message, or Connected after the connection was away: then anything can be new. The id is of the trade, the Pokémon or the battle.</summary>
    public event Action<string, Guid?>? Heard;

    public async Task StartAsync(string server, Func<HttpMessageHandler, HttpMessageHandler>? handler = null)
    {
        await StopAsync().ConfigureAwait(false);
        var connection = new HubConnectionBuilder()
            .WithUrl($"{server}/hubs/game", options =>
            {
                options.AccessTokenProvider = () => api.TokenAsync();
                if (handler is not null) options.HttpMessageHandlerFactory = handler;
            })
            .AddJsonProtocol(options => options.PayloadSerializerOptions.TypeInfoResolverChain.Insert(0, GameJson.Default))
            .WithAutomaticReconnect(new EverySoOften())
            .Build();
        foreach (var name in WithoutId) connection.On(name, () => Heard?.Invoke(name, null));
        foreach (var name in WithId) connection.On<Guid>(name, id => Heard?.Invoke(name, id));
        connection.Reconnected += _ =>
        {
            Heard?.Invoke("Connected", null);
            return Task.CompletedTask;
        };
        _connection = connection;
        while (_connection == connection)
        {
            try
            {
                await connection.StartAsync().ConfigureAwait(false);
                Heard?.Invoke("Connected", null);
                return;
            }
            catch (Exception error) when (error is HttpRequestException or ApiException or OperationCanceledException or IOException or InvalidOperationException)
            {
                // The app works without live news, so it tries again quietly.
                await Task.Delay(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
            }
        }
    }

    public async Task StopAsync()
    {
        if (_connection is not { } old) return;
        _connection = null;
        await old.DisposeAsync().ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync() => await StopAsync().ConfigureAwait(false);

    private sealed class EverySoOften : IRetryPolicy
    {
        public TimeSpan? NextRetryDelay(RetryContext retryContext) => TimeSpan.FromSeconds(Math.Min(30, 2 * (retryContext.PreviousRetryCount + 1)));
    }
}
