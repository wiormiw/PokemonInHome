using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Passport.ChangeLook;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Passport;

internal static class ChangeLookEndpoint
{
    public static void Map(IEndpointRouteBuilder passport) => passport
        .MapPut("/look", Handle)
        .WithName("ChangeLook")
        .WithSummary("What the trainer looks like: hair, clothes and colors. Friends see it.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        LookRequest look, ICommandHandler<ChangeLookCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(
            new ChangeLookCommand(new TrainerLook(
                look.Body, look.Skin, look.Eyes, look.Hair, look.HairColor, look.Hat, look.Shirt, look.ShirtColor, look.Pants, look.PantsColor, look.Shoes)),
            cancellationToken)).ToNoContent();
}
