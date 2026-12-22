using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Pokemon;

public sealed record PokemonGifted(Guid PokemonId, int SpeciesId, Guid GiverId, Guid RecipientId) : IOutboxEvent;
