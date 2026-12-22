using PokemonInHome.Domain.Battles;

namespace PokemonInHome.Application.Battles.GetBattle;

/// <summary>After Finished without a winner, it is a draw. Send the turn back with the next action.</summary>
public sealed record BattleResponse(
    Guid Id, BattleState State, int Turn, DateTimeOffset Deadline, BattleSideResponse Challenger, BattleSideResponse Opponent,
    string? Winner, IReadOnlyList<TurnEvent> LastTurn);
