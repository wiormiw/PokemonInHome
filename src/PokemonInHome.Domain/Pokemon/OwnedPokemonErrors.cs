using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Pokemon;

/// <summary>All refusals about owned Pokémon, in one place. The codes are public API: do not change them.</summary>
public static class OwnedPokemonErrors
{
    public static NotFoundError NotFound(OwnedPokemonId id) => new("pokemon.not_found", $"Pokémon {id} does not exist, or it is not yours.");
}
