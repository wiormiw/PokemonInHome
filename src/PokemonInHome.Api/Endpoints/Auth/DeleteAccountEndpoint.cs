using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts.DeleteAccount;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class DeleteAccountEndpoint
{
    /// <summary>A POST, because the body of a DELETE gets lost in some proxies.</summary>
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/account/delete", Handle)
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("DeleteAccount")
        .WithSummary("Delete the account of the signed-in player for ever. It needs the password.")
        .ProducesValidationProblem();

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        DeleteAccountRequest request, ICommandHandler<DeleteAccountCommand, Success> handler, HttpContext context, CancellationToken cancellationToken)
    {
        var deleted = await handler.Handle(new DeleteAccountCommand(request.Password), cancellationToken);
        if (deleted is Success) await context.SignOutAsync(IdentityConstants.ApplicationScheme);
        return deleted.ToNoContent();
    }
}
