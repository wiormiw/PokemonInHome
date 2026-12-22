using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Battles;

/// <summary>It started, a turn is over, or it ended.</summary>
public sealed record BattleChanged(Guid BattleId, Guid ChallengerId, Guid OpponentId) : IOutboxEvent;
