namespace PokemonInHome.Application.Cards.GetCard;

/// <summary>Everybody can read it, also without an account. No nickname: a free text of a player does not belong on a public page.</summary>
public sealed record CardResponse(
    string Code, int SpeciesId, string SpeciesName, int Level, bool IsShiny, bool IsLegend, bool IsRare,
    string CaughtBy, int TrainerId, DateTimeOffset CaughtAt, CardState State);
