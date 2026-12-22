using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Players;

public sealed record RegionOpened(Guid PlayerId, Region Region) : IDomainEvent;
