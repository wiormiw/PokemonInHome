using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using PokemonInHome.Api.Hosting;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class LogoutEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/logout", Handle)
        .RequireAuthorization(AuthHosting.SignedInPolicy)
        .WithName("Logout")
        .WithSummary("Clear the session cookie. A mobile app deletes its tokens itself.");

    private static async Task<NoContent> Handle(HttpContext context, CancellationToken cancellationToken)
    {
        await context.SignOutAsync(IdentityConstants.ApplicationScheme);
        return TypedResults.NoContent();
    }
}
