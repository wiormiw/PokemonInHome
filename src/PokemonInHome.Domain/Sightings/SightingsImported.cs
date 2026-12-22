using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Sightings;

public sealed record SightingsImported(Guid ImportId, Guid UploaderId) : IOutboxEvent;
