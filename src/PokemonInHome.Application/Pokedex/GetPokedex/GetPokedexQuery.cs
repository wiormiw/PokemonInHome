using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Pokedex.GetPokedex;

public sealed record GetPokedexQuery : IQuery<PokedexResponse>;
