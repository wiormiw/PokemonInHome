using Microsoft.Net.Http.Headers;

namespace PokemonInHome.Api.Http;

/// <summary>For data that changes only with a deploy: the browser keeps it for an hour, and then asks if it is still the same.</summary>
internal static class BrowserCache
{
    /// <summary>The id of the build that has the data. It is the same on all instances of one version.</summary>
    private static readonly EntityTagHeaderValue Version =
        new($"\"{typeof(Infrastructure.DependencyInjection).Assembly.ManifestModule.ModuleVersionId:N}\"");

    public static RouteHandlerBuilder CachedByBrowser(this RouteHandlerBuilder endpoint) => endpoint
        .AddEndpointFilter(async (context, next) =>
        {
            var http = context.HttpContext;
            var unchanged = http.Request.GetTypedHeaders().IfNoneMatch.Any(tag => tag.Compare(Version, useStrongComparison: false));
            var result = unchanged ? TypedResults.StatusCode(StatusCodes.Status304NotModified) : await next(context);

            var headers = http.Response.GetTypedHeaders();
            headers.ETag = Version;
            // Private: the endpoint needs a sign-in, so a shared proxy must not keep the answer.
            headers.CacheControl = new CacheControlHeaderValue { Private = true, MaxAge = TimeSpan.FromHours(1) };
            return result;
        })
        .Produces(StatusCodes.Status304NotModified);
}
