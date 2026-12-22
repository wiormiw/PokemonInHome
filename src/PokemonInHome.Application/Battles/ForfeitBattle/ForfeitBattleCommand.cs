using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.ForfeitBattle;

public sealed record ForfeitBattleCommand(Guid BattleId) : ICommand<Success>;
