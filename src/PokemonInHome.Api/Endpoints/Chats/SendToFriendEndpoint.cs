using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats;
using PokemonInHome.Application.Chats.SendMessage;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class SendToFriendEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapPost("/friends/{trainerName}/messages", Handle)
        .WithName("SendToFriend")
        .WithSummary("Write to a friend, or show one of my Pokémon")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Created<IdResponse>, ProblemHttpResult>> Handle(
        string trainerName, MessageRequest request, ICommandHandler<SendMessageCommand, IdResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new SendMessageCommand(new ChatTarget(trainerName, null), request.Text, request.PokemonId), cancellationToken)).ToCreated(_ => $"/api/friends/{trainerName}/messages");
}
