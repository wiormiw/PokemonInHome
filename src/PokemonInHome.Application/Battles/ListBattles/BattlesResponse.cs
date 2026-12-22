namespace PokemonInHome.Application.Battles.ListBattles;

/// <summary>Won, lost and drawn count all battles. Open: challenges and the running battle. Finished: the last 20. LastTeam: the ones of the newest battle that are still in the box.</summary>
public sealed record BattlesResponse(int Won, int Lost, int Drawn, IReadOnlyList<BattleSummaryResponse> Open, IReadOnlyList<FinishedBattleResponse> Finished, IReadOnlyList<Guid> LastTeam);
