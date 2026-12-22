using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Battles.GetBattle;

/// <summary>Moves and HealsLeft: only for the player whose Pokémon it is.</summary>
public sealed record FighterResponse(int Slot, Guid PokemonId, int SpeciesId, PokemonType Type1, PokemonType? Type2, int Hp, int MaxHp, bool IsShiny,
    bool IsSlowed, IReadOnlyList<BattleAction>? Moves, int? HealsLeft);
