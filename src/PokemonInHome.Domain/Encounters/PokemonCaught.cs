using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Encounters;

public sealed record PokemonCaught(Guid EncounterId, Guid PlayerId, int SpeciesId, Guid PokemonId) : IOutboxEvent;
