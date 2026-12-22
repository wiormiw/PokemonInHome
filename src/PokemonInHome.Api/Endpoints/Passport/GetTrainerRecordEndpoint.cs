using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Passport.GetTrainerRecord;

namespace PokemonInHome.Api.Endpoints.Passport;

internal static class GetTrainerRecordEndpoint
{
    public static void Map(IEndpointRouteBuilder passport) => passport
        .MapGet("/record", Handle)
        .WithName("GetTrainerRecord")
        .WithSummary("The first day, and how many Pokémon I caught and traded since then");

    private static async Task<Results<Ok<TrainerRecordResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetTrainerRecordQuery, TrainerRecordResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetTrainerRecordQuery(), cancellationToken)).ToOk();
}
