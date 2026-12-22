using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Encounters;

public sealed record EncounterStarted(Guid EncounterId, Guid PlayerId, int SpeciesId) : IOutboxEvent;
