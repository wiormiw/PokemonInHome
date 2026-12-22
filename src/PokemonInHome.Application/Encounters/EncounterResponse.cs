namespace PokemonInHome.Application.Encounters;

/// <summary>What the player sees before the catch. The IVs stay secret until then.</summary>
public sealed record EncounterResponse(Guid Id, int SpeciesId, int Level, DateTimeOffset ExpiresAt, bool IsShiny);
