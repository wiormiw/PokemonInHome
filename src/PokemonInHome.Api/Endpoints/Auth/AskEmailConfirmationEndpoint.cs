using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts.AskEmailConfirmation;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class AskEmailConfirmationEndpoint
{
    public static void Map(IEndpointRouteBuilder auth) => auth
        .MapPost("/email/send", Handle)
        .RequireRateLimiting(AuthHosting.RateLimitPolicy)
        .WithName("AskEmailConfirmation")
        .WithSummary("Send the link that confirms the address one more time")
        .ProducesValidationProblem();

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        ICommandHandler<AskEmailConfirmationCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new AskEmailConfirmationCommand(), cancellationToken)).ToNoContent();
}
