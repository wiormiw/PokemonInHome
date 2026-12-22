using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats.StartGroup;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class StartGroupEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapPost("/groups", Handle)
        .WithName("StartGroup")
        .WithSummary("Start a group. I am its first member.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Created<IdResponse>, ProblemHttpResult>> Handle(
        GroupRequest request, ICommandHandler<StartGroupCommand, IdResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new StartGroupCommand(request.Name), cancellationToken)).ToCreated(_ => "/api/chats");
}
