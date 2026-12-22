using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Accounts.GetAccount;

public sealed record GetAccountQuery : IQuery<AccountResponse>;
