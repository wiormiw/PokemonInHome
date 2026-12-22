using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Accounts.GetAccount;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class GetAccountEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapGet("/account", Handle)
        .WithName("GetAccount")
        .WithSummary("The email of the signed-in player, and if it is confirmed");

    private static async Task<Results<Ok<AccountResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetAccountQuery, AccountResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetAccountQuery(), cancellationToken)).ToOk();
}
