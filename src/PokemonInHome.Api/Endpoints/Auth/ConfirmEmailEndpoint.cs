using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts.ConfirmEmail;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class ConfirmEmailEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/email/confirm", Handle)
        .AllowAnonymous()
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("ConfirmEmail")
        .WithSummary("Confirm the address with the link from the email")
        .ProducesValidationProblem();

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        ConfirmEmailRequest request, ICommandHandler<ConfirmEmailCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ConfirmEmailCommand(request.Id, request.Token), cancellationToken)).ToNoContent();
}
