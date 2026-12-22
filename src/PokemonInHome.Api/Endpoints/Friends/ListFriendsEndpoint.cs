using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends.ListFriends;

namespace PokemonInHome.Api.Endpoints.Friends;

internal static class ListFriendsEndpoint
{
    public static void Map(IEndpointRouteBuilder friends) => friends
        .MapGet("/", Handle)
        .WithName("ListFriends")
        .WithSummary("The trainers that I know, who of them is online, and the open questions");

    private static async Task<Results<Ok<FriendResponse[]>, ProblemHttpResult>> Handle(
        IQueryHandler<ListFriendsQuery, FriendResponse[]> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListFriendsQuery(), cancellationToken)).ToOk();
}
