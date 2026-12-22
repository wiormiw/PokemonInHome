using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Trades;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>
/// Row locks in Postgres. They start a transaction, and the command pipeline commits it.
/// The rows are always locked in the order of their ids, so two trades cannot wait for each other.
/// Read the Pokémon after the lock, not before it.
/// </summary>
internal sealed class TradeLock(AppDbContext db) : ITradeLock
{
    public Task KeepOwnersAsync(OwnedPokemonId first, OwnedPokemonId second, CancellationToken cancellationToken) => Lock(
        $"SELECT 1 FROM owned_pokemon WHERE id IN ({first.Value}, {second.Value}) ORDER BY id FOR SHARE", cancellationToken);

    public Task ChangeOwnersAsync(OwnedPokemonId first, OwnedPokemonId second, CancellationToken cancellationToken) => Lock(
        $"SELECT 1 FROM owned_pokemon WHERE id IN ({first.Value}, {second.Value}) ORDER BY id FOR NO KEY UPDATE", cancellationToken);

    private async Task Lock(FormattableString sql, CancellationToken cancellationToken)
    {
        await db.Database.BeginTransactionAsync(cancellationToken);
        await db.Database.ExecuteSqlAsync(sql, cancellationToken);
    }
}
