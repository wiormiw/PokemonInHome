using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats.ListChats;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class ListChatsEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapGet("/chats", Handle)
        .WithName("ListChats")
        .WithSummary("My chats with friends, my groups and the invites, each with its last message");

    private static async Task<Results<Ok<ChatsResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<ListChatsQuery, ChatsResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListChatsQuery(), cancellationToken)).ToOk();
}
