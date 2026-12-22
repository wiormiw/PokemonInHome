namespace PokemonInHome.Application.Encounters;

/// <summary>What the player sees before the catch. The IVs stay secret until then. InBox: how many of this species the player has now.</summary>
public sealed record EncounterResponse(Guid Id, int SpeciesId, int Level, DateTimeOffset ExpiresAt, bool IsShiny, int InBox);
