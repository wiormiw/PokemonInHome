using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Passport.Travel;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Passport;

internal static class TravelEndpoint
{
    public static void Map(IEndpointRouteBuilder passport) => passport
        .MapPost("/travel", Handle)
        .WithName("Travel")
        .WithSummary("Go to another region. A new one opens when each open region is more than half caught.")
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        TravelRequest request, ICommandHandler<TravelCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new TravelCommand(request.Region), cancellationToken)).ToNoContent();
}
