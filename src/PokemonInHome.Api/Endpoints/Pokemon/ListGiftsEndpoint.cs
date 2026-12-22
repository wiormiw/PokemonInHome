using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Pokemon.ListGifts;

namespace PokemonInHome.Api.Endpoints.Pokemon;

internal static class ListGiftsEndpoint
{
    public static void Map(IEndpointRouteBuilder api) => api
        .MapGet("/gifts", Handle)
        .WithTags("Pokemon")
        .WithName("ListGifts")
        .WithSummary("The last 20 Pokémon that friends gave to me in 30 days, newest first");

    private static async Task<Results<Ok<GiftResponse[]>, ProblemHttpResult>> Handle(
        IQueryHandler<ListGiftsQuery, GiftResponse[]> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListGiftsQuery(), cancellationToken)).ToOk();
}
