using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class RefreshEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/refresh", Handle)
        .AllowAnonymous()
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("Refresh")
        .WithSummary("Exchange a refresh token for new tokens")
        .ProducesProblem(StatusCodes.Status401Unauthorized);

    private static async Task<Results<SignInHttpResult, ProblemHttpResult>> Handle(
        RefreshRequest request, IAccounts accounts, IOptionsMonitor<BearerTokenOptions> options, TimeProvider clock, CancellationToken cancellationToken)
    {
        var ticket = options.Get(IdentityConstants.BearerScheme).RefreshTokenProtector.Unprotect(request.RefreshToken);
        Result<ClaimsPrincipal> renewed = ticket?.Properties.ExpiresUtc is { } expires && clock.GetUtcNow() < expires
            ? await accounts.RenewAsync(ticket.Principal, cancellationToken)
            : AccountErrors.SignInFailed;
        return renewed.ToSignIn(bearer: true);
    }
}
