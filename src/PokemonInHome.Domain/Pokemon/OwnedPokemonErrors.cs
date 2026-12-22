using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Pokemon;

/// <summary>All refusals about owned Pokémon, in one place. The codes are public API: do not change them.</summary>
public static class OwnedPokemonErrors
{
    public static NotFoundError NotFound(OwnedPokemonId id) => new("pokemon.not_found", $"Pokémon {id} does not exist, or it is not yours.");

    public static NotFoundError CardNotFound => new("card.not_found", "There is no card with this code. The picture is not from this game.");

    public static ConflictError InBattle => new("pokemon.in_battle", "This Pokémon is in a battle. Try again after it.");

    public static ConflictError LastOne => new("pokemon.last_one", "This is your last Pokémon, and you must keep one.");
}
