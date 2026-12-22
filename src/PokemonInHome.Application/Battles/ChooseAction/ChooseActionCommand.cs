using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.ChooseAction;

public sealed record ChooseActionCommand(Guid BattleId, int Turn, BattleAction Action) : ICommand<Success>;
