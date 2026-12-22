using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends.ListBlocks;

namespace PokemonInHome.Api.Endpoints.Friends;

internal static class ListBlocksEndpoint
{
    public static void Map(IEndpointRouteBuilder friends) => friends
        .MapGet("/", Handle)
        .WithName("ListBlocks")
        .WithSummary("The trainers that I blocked");

    private static async Task<Results<Ok<string[]>, ProblemHttpResult>> Handle(
        IQueryHandler<ListBlocksQuery, string[]> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListBlocksQuery(), cancellationToken)).ToOk();
}
