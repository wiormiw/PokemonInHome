using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Pokemon;

internal static class GiveAway
{
    /// <summary>
    /// Locks and loads a Pokémon that its owner wants to give away, and says if it is their last one.
    /// The lock on the player makes two requests go one after the other, so they cannot give away the last two together.
    /// </summary>
    public static async Task<(OwnedPokemon? Pokemon, bool IsLast)> LockToGiveAwayAsync(
        this DbContext db, IRowLocks locks, PlayerId owner, OwnedPokemonId id, CancellationToken cancellationToken)
    {
        await locks.PlayersAsync([owner], cancellationToken);
        await locks.ChangeOwnersAsync([id], cancellationToken);
        var mine = db.Set<OwnedPokemon>().Where(one => one.OwnerId == owner);
        return (await mine.SingleOrDefaultAsync(one => one.Id == id, cancellationToken), !await mine.AnyAsync(one => one.Id != id, cancellationToken));
    }
}
