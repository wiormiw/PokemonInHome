using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts.ChangePassword;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class ChangePasswordEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/password", Handle)
        .RequireAuthorization(AuthHosting.SignedInPolicy)
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("ChangePassword")
        .WithSummary("Change the password. This device stays signed in, the others do not. With bearer=true it returns new tokens.")
        .ProducesValidationProblem();

    private static async Task<Results<SignInHttpResult, ProblemHttpResult>> Handle(
        ChangePasswordRequest request, ICommandHandler<ChangePasswordCommand, ClaimsPrincipal> handler, CancellationToken cancellationToken, bool bearer = false) =>
        (await handler.Handle(new ChangePasswordCommand(request.Current, request.Password), cancellationToken)).ToSignIn(bearer);
}
