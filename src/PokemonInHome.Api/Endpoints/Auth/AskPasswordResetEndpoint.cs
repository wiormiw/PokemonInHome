using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts.AskPasswordReset;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class AskPasswordResetEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/password/forgot", Handle)
        .AllowAnonymous()
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("AskPasswordReset")
        .WithSummary("Send a link for a new password. The answer is the same for an unknown address.")
        .ProducesValidationProblem();

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        EmailRequest request, ICommandHandler<AskPasswordResetCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new AskPasswordResetCommand(request.Email), cancellationToken)).ToNoContent();
}
