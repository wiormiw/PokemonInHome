using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Abstractions.Persistence;

/// <summary>
/// Locks rows until the command ends. Use it when a rule needs more than one aggregate, because a row version protects only one.
/// Without it, an offer that is made while a trade commits does not see the new owner, and the trade does not see the offer.
/// Read the rows after the lock, not before it. Lock players first and Pokémon second, so two commands cannot wait for each other.
/// </summary>
public interface IRowLocks
{
    /// <summary>For a rule about everything that a player has, such as "keep one Pokémon".</summary>
    Task PlayersAsync(PlayerId[] players, CancellationToken cancellationToken);

    /// <summary>The Pokémon stay with their owners. Many commands can hold it at the same time.</summary>
    Task KeepOwnersAsync(OwnedPokemonId[] pokemon, CancellationToken cancellationToken);

    /// <summary>The Pokémon move. It waits for the commands that keep the owners, and later ones wait for it.</summary>
    Task ChangeOwnersAsync(OwnedPokemonId[] pokemon, CancellationToken cancellationToken);

    /// <summary>For the turns of a battle: two actions go one after the other. Nothing else is locked with it.</summary>
    Task BattleAsync(BattleId battle, CancellationToken cancellationToken);
}
