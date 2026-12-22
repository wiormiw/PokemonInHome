using PokemonInHome.Domain.Battles;

namespace PokemonInHome.Application.Battles.ListBattles;

public sealed record BattleSummaryResponse(Guid Id, BattleState State, string Challenger, string Opponent, string? Winner, DateTimeOffset CreatedAt);
