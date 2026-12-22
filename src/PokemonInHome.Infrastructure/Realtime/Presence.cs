using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Realtime;

/// <summary>
/// Knows who has the game open, for all instances. Each instance keeps the rows of its own connections fresh.
/// It is in Postgres and not in Redis: the game also works without Redis, and the friends list joins it.
/// </summary>
internal sealed partial class Presence(IServiceScopeFactory scopes, TimeProvider clock, ILogger<Presence> logger) : BackgroundService, IPresence
{
    private static readonly TimeSpan Interval = PlayerConnection.Lifetime / 3;

    private readonly ConcurrentDictionary<string, PlayerId> _connections = [];

    public async Task ConnectedAsync(string connection, PlayerId player, CancellationToken cancellationToken)
    {
        await SaveAsync([connection], [player.Value], cancellationToken);
        _connections[connection] = player;
    }

    public async Task DisconnectedAsync(string connection, CancellationToken cancellationToken)
    {
        _connections.TryRemove(connection, out _);
        await using var scope = scopes.CreateAsyncScope();
        await Db(scope).Set<PlayerConnection>().Where(one => one.Id == connection).ExecuteDeleteAsync(cancellationToken);
    }

    /// <summary>Refreshes the connections of this instance, and deletes the ones that nobody refreshes.</summary>
    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        // shortcut: a connection that closes during this save stays online for 90 seconds more, lock both when that matters
        var mine = _connections.ToArray();
        if (mine.Length > 0) await SaveAsync([.. mine.Select(one => one.Key)], [.. mine.Select(one => one.Value.Value)], cancellationToken);
        var oldest = clock.GetUtcNow() - PlayerConnection.Lifetime;
        await using var scope = scopes.CreateAsyncScope();
        await Db(scope).Set<PlayerConnection>().Where(one => one.SeenAt < oldest).ExecuteDeleteAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(Interval, clock, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            if (stoppingToken.IsCancellationRequested) return;
            try
            {
                await RefreshAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                Failed(logger, exception);
            }
        }
    }

    private async Task SaveAsync(string[] connections, Guid[] players, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        await Db(scope).Database.ExecuteSqlAsync(
            $"""
            INSERT INTO player_connections (id, player_id, seen_at)
            SELECT id, player_id, {clock.GetUtcNow()} FROM unnest({connections}, {players}) AS live (id, player_id)
            ON CONFLICT (id) DO UPDATE SET seen_at = excluded.seen_at
            """, cancellationToken);
    }

    private static AppDbContext Db(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<AppDbContext>();

    [LoggerMessage(EventId = 510, Level = LogLevel.Error, Message = "The live connections could not be refreshed. The next round tries again")]
    private static partial void Failed(ILogger logger, Exception exception);
}
