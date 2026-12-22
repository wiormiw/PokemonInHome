using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Trades.OfferTrade;

namespace PokemonInHome.Api.Endpoints.Trades;

internal static class OfferTradeEndpoint
{
    public static void Map(IEndpointRouteBuilder trades) => trades
        .MapPost("/", Handle)
        .WithName("OfferTrade")
        .WithSummary("Offer one of my Pokémon for one of another player")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Created<IdResponse>, ProblemHttpResult>> Handle(
        TradeRequest request, ICommandHandler<OfferTradeCommand, IdResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new OfferTradeCommand(request.OfferedPokemonId, request.RequestedPokemonId), cancellationToken)).ToCreated(_ => "/api/trades");
}
