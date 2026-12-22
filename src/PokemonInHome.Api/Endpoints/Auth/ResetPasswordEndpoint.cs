using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts.ResetPassword;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class ResetPasswordEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/password/reset", Handle)
        .AllowAnonymous()
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("ResetPassword")
        .WithSummary("Set a new password with the link from the email. It ends all sign-ins.")
        .ProducesValidationProblem();

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        ResetPasswordRequest request, ICommandHandler<ResetPasswordCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ResetPasswordCommand(request.Id, request.Token, request.Password), cancellationToken)).ToNoContent();
}
