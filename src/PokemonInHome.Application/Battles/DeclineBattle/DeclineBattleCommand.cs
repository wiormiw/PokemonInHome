using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.DeclineBattle;

public sealed record DeclineBattleCommand(Guid BattleId) : ICommand<Success>;
