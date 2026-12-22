using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Trades;

/// <summary>
/// Locks the two Pokémon of a trade until the command ends. Without it, an offer that is made while a trade commits
/// does not see the new owner, and the trade does not see the offer, so the offer stays open for a Pokémon that is gone.
/// </summary>
public interface ITradeLock
{
    /// <summary>For a new offer. Many offers can hold it at the same time.</summary>
    Task KeepOwnersAsync(OwnedPokemonId first, OwnedPokemonId second, CancellationToken cancellationToken);

    /// <summary>For an accepted trade. It waits for the offers that are in progress, and later offers wait for it.</summary>
    Task ChangeOwnersAsync(OwnedPokemonId first, OwnedPokemonId second, CancellationToken cancellationToken);
}
