using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.LearnMoves;

public sealed record LearnMovesCommand(Guid PokemonId, IReadOnlyList<BattleAction> Moves) : ICommand<Success>;
