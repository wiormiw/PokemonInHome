using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Battles;

public sealed record BattleChallenged(Guid BattleId, Guid ChallengerId, Guid OpponentId) : IOutboxEvent;
