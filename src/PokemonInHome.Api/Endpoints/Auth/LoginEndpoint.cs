using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Application.Accounts;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class LoginEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/login", Handle)
        .AllowAnonymous()
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("Login")
        .WithSummary("Sign in. It sets the session cookie, or returns tokens with bearer=true.")
        .ProducesProblem(StatusCodes.Status401Unauthorized);

    private static async Task<Results<SignInHttpResult, ProblemHttpResult>> Handle(
        LoginRequest request, IAccounts accounts, CancellationToken cancellationToken, bool bearer = false) =>
        (await accounts.SignInAsync(request.Email, request.Password, cancellationToken)).ToSignIn(bearer);
}
