using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>
/// Row locks in Postgres. The first one starts a transaction, and the command pipeline commits it.
/// The rows are always locked in the order of their ids, so two commands cannot wait for each other.
/// </summary>
internal sealed class RowLocks(AppDbContext db) : IRowLocks
{
    public Task PlayersAsync(PlayerId[] players, CancellationToken cancellationToken) => Lock(
        $"SELECT 1 FROM players WHERE id = ANY({Array.ConvertAll(players, id => id.Value)}) ORDER BY id FOR NO KEY UPDATE", cancellationToken);

    public Task KeepOwnersAsync(OwnedPokemonId[] pokemon, CancellationToken cancellationToken) => Lock(
        $"SELECT 1 FROM owned_pokemon WHERE id = ANY({Array.ConvertAll(pokemon, id => id.Value)}) ORDER BY id FOR SHARE", cancellationToken);

    public Task ChangeOwnersAsync(OwnedPokemonId[] pokemon, CancellationToken cancellationToken) => Lock(
        $"SELECT 1 FROM owned_pokemon WHERE id = ANY({Array.ConvertAll(pokemon, id => id.Value)}) ORDER BY id FOR NO KEY UPDATE", cancellationToken);

    public Task BattleAsync(BattleId battle, CancellationToken cancellationToken) =>
        Lock($"SELECT 1 FROM battles WHERE id = {battle.Value} FOR NO KEY UPDATE", cancellationToken);

    private async Task Lock(FormattableString sql, CancellationToken cancellationToken)
    {
        if (db.Database.CurrentTransaction is null) await db.Database.BeginTransactionAsync(cancellationToken);
        await db.Database.ExecuteSqlAsync(sql, cancellationToken);
    }
}
