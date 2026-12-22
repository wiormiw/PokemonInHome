namespace PokemonInHome.Application.Encounters;

/// <param name="Outcome">Missed (throw again), Fled (it is gone) or Caught.</param>
/// <param name="PokemonId">The new Pokémon in the collection, after a catch.</param>
public sealed record ThrowResponse(string Outcome, Guid? PokemonId);
