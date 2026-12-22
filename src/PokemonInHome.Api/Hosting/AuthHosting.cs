using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using PokemonInHome.Api.Identity;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Staff;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Hosting;

/// <summary>Sign-in with a cookie (web) or with bearer tokens (mobile). Every endpoint needs a player, unless it says AllowAnonymous or asks for a <see cref="Permission"/> (tip 19.04).</summary>
internal static class AuthHosting
{
    public const string RateLimitPolicy = "auth";

    /// <summary>Players who can fill the disk with an import: their ids in "Sightings:Importers", or "*" for all.</summary>
    public const string ImporterPolicy = "importer";

    /// <summary>For players and for the staff. Everything else is for one of them.</summary>
    public const string SignedInPolicy = "signed-in";

    private const string CookieOrBearer = "CookieOrBearer";

    /// <summary>WebSockets cannot send headers, so SignalR clients send the token in the query, and only the hubs read it there.</summary>
    public static readonly PathString Hubs = "/hubs";

    public static IServiceCollection AddPlayerAuthentication(this IServiceCollection services, IHostEnvironment environment, IConfiguration configuration, ApiLimitsOptions limits)
    {
        services.AddAuthentication(CookieOrBearer)
            .AddPolicyScheme(CookieOrBearer, displayName: null, options => options.ForwardDefaultSelector = context =>
                HasBearerHeader(context.Request) || HubToken(context.Request) is not null ? IdentityConstants.BearerScheme : IdentityConstants.ApplicationScheme)
            .AddBearerToken(IdentityConstants.BearerScheme, options =>
            {
                // A bearer token stays valid until it expires, also after a sign-out, so its life is short.
                options.BearerTokenExpiration = TimeSpan.FromMinutes(15);
                options.RefreshTokenExpiration = TimeSpan.FromDays(14);
                options.Events.OnMessageReceived = context =>
                {
                    context.Token = HubToken(context.Request);
                    return Task.CompletedTask;
                };
            })
            .AddCookie(IdentityConstants.ApplicationScheme, options =>
            {
                options.Cookie.Name = "pokemon_in_home";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
                options.ExpireTimeSpan = TimeSpan.FromDays(14);
                // After a new password the other devices are signed out, one minute later at most (SecurityStampValidatorOptions).
                options.Events.OnValidatePrincipal = SecurityStampValidator.ValidatePrincipalAsync;
                // An API answers with a status, not with a redirect to a login page.
                options.Events.OnRedirectToLogin = context => Status(context.Response, StatusCodes.Status401Unauthorized);
                options.Events.OnRedirectToAccessDenied = context => Status(context.Response, StatusCodes.Status403Forbidden);
            });
        var importers = configuration.GetSection("Sightings:Importers").Get<string[]>() ?? [];
        var authorization = services.AddAuthorizationBuilder();
        foreach (var permission in Enum.GetValues<Permission>())
            authorization.AddPolicy($"{permission}", policy => policy.RequireAuthenticatedUser().RequireAssertion(context => RoleOf(context) is { } role && role.May(permission)));
        authorization
            .AddPolicy(SignedInPolicy, policy => policy.RequireAuthenticatedUser())
            .AddPolicy(ImporterPolicy, policy => policy.RequireAuthenticatedUser().RequireAssertion(context => RoleOf(context) is null &&
                (importers.Contains("*") || (context.User.FindFirst(HttpCurrentUser.SubjectClaim)?.Value is { } id && importers.Contains(id)))))
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireAssertion(context => RoleOf(context) is null).Build());
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddScoped<ICurrentStaff, HttpCurrentStaff>();

        // Guessing passwords must be slow: these endpoints have their own limit for each IP address.
        services.AddRateLimiter(rates => rates.AddPolicy(RateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
            $"{context.Connection.RemoteIpAddress}",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = limits.AuthRequestsPerMinute, Window = TimeSpan.FromMinutes(1) })));
        return services;
    }

    /// <summary>Null: a player.</summary>
    private static StaffRole? RoleOf(AuthorizationHandlerContext context) =>
        context.User.FindFirst(IStaffAccounts.RoleClaim) is { Value: var role } ? Enum.Parse<StaffRole>(role) : null;

    private static bool HasBearerHeader(HttpRequest request) =>
        request.Headers.Authorization.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase);

    private static string? HubToken(HttpRequest request) =>
        request.Path.StartsWithSegments(Hubs) && request.Query["access_token"].ToString() is { Length: > 0 } token ? token : null;

    private static Task Status(HttpResponse response, int status)
    {
        response.StatusCode = status;
        return Task.CompletedTask;
    }
}
