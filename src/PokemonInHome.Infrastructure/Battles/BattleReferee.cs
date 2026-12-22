using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Battles;

/// <summary>
/// Ends the battles and challenges whose time is over. Without it, a player who leaves keeps the Pokémon of the other one in the battle.
/// All instances can run it: the lock and the state of the battle make sure that each one ends one time.
/// </summary>
internal sealed partial class BattleReferee(IServiceScopeFactory scopes, TimeProvider clock, ILogger<BattleReferee> logger) : BackgroundService
{
    private const int BatchSize = 100;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                foreach (var id in await LateAsync(stoppingToken)) await TimeOutAsync(id, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                Failed(logger, exception);
            }
            await Task.Delay(Interval, clock, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private async Task<List<BattleId>> LateAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var now = clock.GetUtcNow();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<Battle>()
            .Where(battle => (battle.State == BattleState.Pending || battle.State == BattleState.Active) && battle.Deadline <= now)
            .OrderBy(battle => battle.Deadline).Select(battle => battle.Id).Take(BatchSize)
            .ToListAsync(cancellationToken);
    }

    private async Task TimeOutAsync(BattleId id, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await scope.ServiceProvider.GetRequiredService<IRowLocks>().BattleAsync(id, cancellationToken);
        // Read after the lock: a last action can have started the next turn.
        (await db.Set<Battle>().SingleAsync(battle => battle.Id == id, cancellationToken)).TimeOut(clock.GetUtcNow());
        await db.SaveChangesAsync(cancellationToken);
        await db.Database.CommitTransactionAsync(cancellationToken);
    }

    [LoggerMessage(EventId = 500, Level = LogLevel.Error, Message = "The late battles could not be ended. The next round tries again")]
    private static partial void Failed(ILogger logger, Exception exception);
}
