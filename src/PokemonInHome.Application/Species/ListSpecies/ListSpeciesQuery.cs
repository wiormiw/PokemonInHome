using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Species.ListSpecies;

public sealed record ListSpeciesQuery : IQuery<SpeciesResponse[]>;
