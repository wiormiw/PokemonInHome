using System.Text.Json.Serialization;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Cards.GetCard;

/// <summary>Everybody can read it, also without an account. No nickname: a free text of a player does not belong on a public page. The types and the place are there, because the list of species needs an account.</summary>
public sealed record CardResponse(
    string Code, int SpeciesId, string SpeciesName, int Level, bool IsShiny, bool IsLegend, bool IsRare,
    [property: JsonConverter(typeof(JsonStringEnumConverter<PokemonType>))] PokemonType Type1,
    [property: JsonConverter(typeof(JsonStringEnumConverter<PokemonType>))] PokemonType? Type2,
    [property: JsonConverter(typeof(JsonStringEnumConverter<Place>))] Place? Place,
    string CaughtBy, int TrainerId, DateTimeOffset CaughtAt, CardState State);
