namespace PokemonInHome.Application.Battles.ListBattles;

/// <summary>Open: challenges and the running battle. Finished: the last 20.</summary>
public sealed record BattlesResponse(IReadOnlyList<BattleSummaryResponse> Open, IReadOnlyList<BattleSummaryResponse> Finished);
