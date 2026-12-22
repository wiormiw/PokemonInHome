namespace PokemonInHome.Application.Pokemon;

public sealed record PokemonResponse(
    Guid Id, int SpeciesId, string? Nickname, int Level, IvsResponse Ivs, string OriginalTrainer, DateTimeOffset CaughtAt, bool IsShiny);
