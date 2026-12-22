namespace PokemonInHome.Application.Pokedex;

/// <summary>One seen species. <c>CaughtAt</c> is null until the player catches one.</summary>
public sealed record PokedexEntryResponse(int SpeciesId, DateTimeOffset SeenAt, DateTimeOffset? CaughtAt, bool HasShiny);
