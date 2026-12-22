using System.Text.Json.Serialization;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Species;

/// <summary>Cover: the type of the attack against what beats this species.</summary>
public sealed record SpeciesResponse(
    int Id, string Name, string Type1, string? Type2,
    int Hp, int Attack, int Defense, int SpecialAttack, int SpecialDefense, int Speed, int CaptureRate,
    [property: JsonConverter(typeof(JsonStringEnumConverter<Region>))] Region Region,
    [property: JsonConverter(typeof(JsonStringEnumConverter<Place>))] Place? Place, string Cover);
