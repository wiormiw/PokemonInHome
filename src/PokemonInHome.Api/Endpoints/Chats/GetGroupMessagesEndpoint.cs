using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats;
using PokemonInHome.Application.Chats.GetMessages;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class GetGroupMessagesEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapGet("/groups/{id:guid}/messages", Handle)
        .WithName("GetGroupMessages")
        .WithSummary("The chat of a group from the last 30 days, newest first, without blocked trainers")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<PagedResponse<MessageResponse>>, ProblemHttpResult>> Handle(
        Guid id, [AsParameters] PageRequest page, IQueryHandler<GetMessagesQuery, PagedResponse<MessageResponse>> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetMessagesQuery(new ChatTarget(null, id), page.Page, page.PageSize), cancellationToken)).ToOk();
}
