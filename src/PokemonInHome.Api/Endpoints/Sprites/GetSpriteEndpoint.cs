using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Sprites.GetSprite;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Sprites;

internal static class GetSpriteEndpoint
{
    public static void Map(IEndpointRouteBuilder api) => api
        .MapGet("/sprites/{**name}", Handle)
        .AllowAnonymous()
        // One look at the Pokédex asks for hundreds, and they would use up the requests of the player.
        .DisableRateLimiting()
        .WithTags("Species")
        .WithName("GetSprite")
        .WithSummary("The picture of a Pokémon: 25.png, back/25.png, shiny/25.png, back/shiny/25.png, and the same under animated/ with .gif.")
        .Produces<byte[]>(StatusCodes.Status200OK, "image/png", "image/gif")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<FileContentHttpResult, ProblemHttpResult>> Handle(
        string name, HttpResponse response, IQueryHandler<GetSpriteQuery, byte[]> handler, CancellationToken cancellationToken)
    {
        return await handler.Handle(new GetSpriteQuery(name), cancellationToken) switch
        {
            byte[] picture => Picture(picture),
            Error error => error.ToProblem(),
        };

        FileContentHttpResult Picture(byte[] bytes)
        {
            // 30 days, so our own pictures can replace these one day.
            response.Headers.CacheControl = "public, max-age=2592000";
            return TypedResults.Bytes(bytes, name.EndsWith(".gif", StringComparison.Ordinal) ? "image/gif" : "image/png");
        }
    }
}
