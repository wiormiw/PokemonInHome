using System.Text.Json.Serialization;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Pokedex;

/// <summary>The local Pokédex: only the species of one region.</summary>
public sealed record RegionPokedexResponse(
    [property: JsonConverter(typeof(JsonStringEnumConverter<Region>))] Region Region, int Seen, int Caught, int Total);
