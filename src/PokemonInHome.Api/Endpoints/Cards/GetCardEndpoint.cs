using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Cards.GetCard;

namespace PokemonInHome.Api.Endpoints.Cards;

internal static class GetCardEndpoint
{
    public static void Map(IEndpointRouteBuilder api) => api
        .MapGet("/cards/{code}", Handle)
        .AllowAnonymous()
        .WithTags("Pokemon")
        .WithName("GetCard")
        .WithSummary("What the server knows about the Pokémon on a picture. It needs no account.")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<CardResponse>, ProblemHttpResult>> Handle(
        string code, IQueryHandler<GetCardQuery, CardResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetCardQuery(code), cancellationToken)).ToOk();
}
