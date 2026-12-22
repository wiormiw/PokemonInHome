using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Trades;
using PokemonInHome.Application.Trades.ListTrades;

namespace PokemonInHome.Api.Endpoints.Trades;

internal static class ListTradesEndpoint
{
    public static void Map(IEndpointRouteBuilder trades) => trades
        .MapGet("/", Handle)
        .WithName("ListTrades")
        .WithSummary("My open trades, sent and received, and the 20 that closed last");

    private static async Task<Results<Ok<TradesResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<ListTradesQuery, TradesResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListTradesQuery(), cancellationToken)).ToOk();
}
