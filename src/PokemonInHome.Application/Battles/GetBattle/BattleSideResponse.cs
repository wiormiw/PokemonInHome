namespace PokemonInHome.Application.Battles.GetBattle;

/// <summary>Ready: the player chose for this turn. What they chose stays secret until the turn runs. The team is empty until the battle starts.</summary>
public sealed record BattleSideResponse(string Trainer, bool Ready, int ActiveSlot, IReadOnlyList<FighterResponse> Team);
