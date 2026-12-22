using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats.ReportMessage;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class ReportMessageEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapPost("/messages/{id:guid}/report", Handle)
        .WithName("ReportMessage")
        .WithSummary("Tell the people who run the game about a message")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<ReportMessageCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ReportMessageCommand(id), cancellationToken)).ToNoContent();
}
