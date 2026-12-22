using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts.RegisterPlayer;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class RegisterEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/register", Handle)
        .AllowAnonymous()
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("Register")
        .WithSummary("Make an account and its player. It does not sign in.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Created<IdResponse>, ProblemHttpResult>> Handle(
        RegisterRequest request, ICommandHandler<RegisterPlayerCommand, IdResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new RegisterPlayerCommand(request.Email, request.Password, request.TrainerName, request.Hometown), cancellationToken))
            .ToCreated(_ => "/api/auth/me");
}
