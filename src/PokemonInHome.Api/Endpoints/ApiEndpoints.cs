using PokemonInHome.Api.Endpoints.Auth;

namespace PokemonInHome.Api.Endpoints;

/// <summary>All HTTP endpoints under <c>/api</c>, in a list that you write by hand. A new endpoint needs one line here.</summary>
internal static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        var auth = api.MapGroup("/auth").WithTags("Accounts");
        RegisterEndpoint.Map(auth);
        LoginEndpoint.Map(auth);
        RefreshEndpoint.Map(auth);
        LogoutEndpoint.Map(auth);
        GetMeEndpoint.Map(auth);
        return app;
    }
}
