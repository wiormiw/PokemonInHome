using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Battles.GetBattle;

public sealed record GetBattleQuery(Guid BattleId) : IQuery<BattleResponse>;
