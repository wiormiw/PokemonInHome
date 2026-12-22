namespace PokemonInHome.Api.Hosting;

/// <summary>Serves the built web client from wwwroot (see deploy/Dockerfile). In development Vite serves it, and this does nothing.</summary>
internal static class ClientHosting
{
    private const string Immutable = "/_app/immutable";

    private static readonly StaticFileOptions Files = new()
    {
        // The names under _app/immutable have a hash of the content. The page itself names the files of one version, so the browser asks for it each time.
        OnPrepareResponse = context => context.Context.Response.Headers.CacheControl =
            context.Context.Request.Path.StartsWithSegments(Immutable) ? "public, max-age=31536000, immutable" : "no-cache",
    };

    /// <summary>Before the authentication, because the sign-in page needs its files.</summary>
    public static void UseClientFiles(this WebApplication app) => app.UseStaticFiles(Files);

    /// <summary>All other paths are pages of the client, but a wrong API path stays a 404.</summary>
    public static void MapClientPages(this WebApplication app)
    {
        app.MapFallbackToFile("index.html", Files).AllowAnonymous().ExcludeFromDescription();
        foreach (var area in (string[])["/api", "/hubs"])
            app.MapFallback(area + "/{**path}", () => TypedResults.Problem(statusCode: StatusCodes.Status404NotFound)).AllowAnonymous().ExcludeFromDescription();
    }
}
