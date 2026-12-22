using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Battles.GetBattle;

public sealed record FighterResponse(int Slot, Guid PokemonId, int SpeciesId, PokemonType Type1, PokemonType? Type2, int Hp, int MaxHp, bool IsShiny);
