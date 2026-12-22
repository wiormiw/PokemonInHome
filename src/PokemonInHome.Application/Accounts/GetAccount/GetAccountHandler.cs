using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.GetAccount;

internal sealed class GetAccountHandler(IAccounts accounts, ICurrentUser user) : IQueryHandler<GetAccountQuery, AccountResponse>
{
    public Task<Result<AccountResponse>> Handle(GetAccountQuery query, CancellationToken cancellationToken) => accounts.GetAsync(user.Id, cancellationToken);
}
