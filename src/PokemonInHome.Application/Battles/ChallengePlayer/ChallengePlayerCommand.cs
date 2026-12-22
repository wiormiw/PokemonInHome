using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Application.Battles.ChallengePlayer;

public sealed record ChallengePlayerCommand(string Opponent, IReadOnlyList<Guid> PokemonIds) : ICommand<IdResponse>;
