using PokemonInHome.Domain.Battles;

namespace PokemonInHome.Application.Pokemon;

/// <summary>Moves: only for the owner, and only after they chose. Without it the Pokémon knows the first three of its list.</summary>
public sealed record PokemonResponse(
    Guid Id, int SpeciesId, string? Nickname, int Level, IvsResponse Ivs, string OriginalTrainer, DateTimeOffset CaughtAt, bool IsShiny,
    NatureResponse Nature, IReadOnlyList<BattleAction>? Moves);
