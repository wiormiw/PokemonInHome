using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Passport;
using PokemonInHome.Application.Passport.GetPassport;

namespace PokemonInHome.Api.Endpoints.Passport;

internal static class GetPassportEndpoint
{
    public static void Map(IEndpointRouteBuilder passport) => passport
        .MapGet("/", Handle)
        .WithName("GetPassport")
        .WithSummary("The trainer ID, the hometown and the open regions");

    private static async Task<Results<Ok<PassportResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetPassportQuery, PassportResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetPassportQuery(), cancellationToken)).ToOk();
}
