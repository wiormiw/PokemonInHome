using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Accounts.GetMe;

public sealed record GetMeQuery : IQuery<PlayerResponse>;
