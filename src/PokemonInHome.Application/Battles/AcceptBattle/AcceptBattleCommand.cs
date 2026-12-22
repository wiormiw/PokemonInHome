using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.AcceptBattle;

public sealed record AcceptBattleCommand(Guid BattleId, IReadOnlyList<Guid> PokemonIds) : ICommand<Success>;
