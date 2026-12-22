using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Pokemon;

public sealed record PokemonReleased(Guid PokemonId, Guid PlayerId) : IDomainEvent;
