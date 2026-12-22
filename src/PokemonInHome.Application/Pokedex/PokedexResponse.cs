namespace PokemonInHome.Application.Pokedex;

/// <summary>The progress of a player: seen and caught species out of all that exist, and the seen ones in Pokédex order.</summary>
public sealed record PokedexResponse(int Seen, int Caught, int Total, IReadOnlyList<RegionPokedexResponse> Regions, IReadOnlyList<PokedexEntryResponse> Entries);
