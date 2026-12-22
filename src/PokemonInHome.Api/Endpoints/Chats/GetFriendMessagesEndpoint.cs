using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats;
using PokemonInHome.Application.Chats.GetMessages;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class GetFriendMessagesEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapGet("/friends/{trainerName}/messages", Handle)
        .WithName("GetFriendMessages")
        .WithSummary("The chat with a friend from the last 30 days, newest first")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Ok<PagedResponse<MessageResponse>>, ProblemHttpResult>> Handle(
        string trainerName, [AsParameters] PageRequest page, IQueryHandler<GetMessagesQuery, PagedResponse<MessageResponse>> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetMessagesQuery(new ChatTarget(trainerName, null), page.Page, page.PageSize), cancellationToken)).ToOk();
}
