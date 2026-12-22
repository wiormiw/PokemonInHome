using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Accounts.GetMe;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class GetMeEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapGet("/me", Handle)
        .WithName("GetMe")
        .WithSummary("The signed-in player. The web app cannot read its cookie, so it asks here.");

    private static async Task<Results<Ok<PlayerResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetMeQuery, PlayerResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetMeQuery(), cancellationToken)).ToOk();
}
