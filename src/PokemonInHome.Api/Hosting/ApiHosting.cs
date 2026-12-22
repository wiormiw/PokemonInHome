using System.Net;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.WebUtilities;
using PokemonInHome.Api.Http;
using PokemonInHome.Api.Identity;
using Serilog;

namespace PokemonInHome.Api.Hosting;

/// <summary>The HTTP part of the host. Each line names the tip that it follows.</summary>
internal static class ApiHosting
{
    public static WebApplicationBuilder AddApiHosting(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        services.AddOptions<ApiLimitsOptions>().BindConfiguration(ApiLimitsOptions.Section).ValidateDataAnnotations().ValidateOnStart();
        var limits = builder.Configuration.GetSection(ApiLimitsOptions.Section).Get<ApiLimitsOptions>() ?? new ApiLimitsOptions();

        // Shutdown: finish requests within 25 s. The container grace period (compose: stop_grace_period) must be longer (tip 18.08).
        services.Configure<HostOptions>(host => host.ShutdownTimeout = TimeSpan.FromSeconds(25));

        // Problems: one JSON shape for every error (tip 26.04).
        // Each one has a "code", also those that the framework writes: 401 is "unauthorized", 429 is "too_many_requests".
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context => context.ProblemDetails.Extensions.TryAdd(
            "code", ReasonPhrases.GetReasonPhrase(context.HttpContext.Response.StatusCode).Replace(' ', '_').ToLowerInvariant()));
        services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
        // A body or query that cannot bind throws, so the exception handler writes it with its "code", in all environments.
        services.Configure<RouteHandlerOptions>(routes => routes.ThrowOnBadRequest = true);

        // JSON: an unknown or repeated property is an error, not a silent default (tip 22.02).
        services.ConfigureHttpJsonOptions(options =>
        {
            var json = options.SerializerOptions;
            json.Converters.Add(new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false));
            json.NumberHandling = JsonNumberHandling.Strict;
            json.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
            json.AllowDuplicateProperties = false;
            json.RespectNullableAnnotations = true;
            json.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        });

        services.AddPlayerAuthentication(builder.Environment, builder.Configuration, limits);
        services.AddRealtime();

        // Rate limits: a token bucket for each user, or for each IP address without a user (tip 15.10).
        services.AddRateLimiter(rates =>
        {
            rates.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            rates.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context => RateLimitPartition.GetTokenBucketLimiter(
                context.User.FindFirst(HttpCurrentUser.SubjectClaim)?.Value is { } subject
                    ? $"user:{subject}"
                    : $"ip:{context.Connection.RemoteIpAddress}",
                _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = limits.RequestsPerMinute,
                    TokensPerPeriod = limits.RequestsPerMinute,
                    ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                }));
            rates.OnRejected = (rejected, _) =>
            {
                if (rejected.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    rejected.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString(System.Globalization.CultureInfo.InvariantCulture);
                return ValueTask.CompletedTask;
            };
        });

        // Timeouts: a slow request ends and frees its connection (tip 26.01).
        services.AddRequestTimeouts(timeouts => timeouts.DefaultPolicy = new RequestTimeoutPolicy { Timeout = limits.RequestTimeout });

        // Proxies: trust X-Forwarded-For and -Proto only from the known proxies (tip 26.03).
        services.Configure<ForwardedHeadersOptions>(forwarded =>
        {
            forwarded.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            foreach (var proxy in limits.KnownProxies) forwarded.KnownProxies.Add(IPAddress.Parse(proxy));
        });

        services.AddOpenApi();
        return builder;
    }

    /// <summary>The middleware order is important: proxies first, then errors, then auth before the limits that read the user.</summary>
    public static WebApplication UseApiHosting(this WebApplication app)
    {
        app.UseForwardedHeaders();
        // Not for localhost, which other programs on this machine use without HTTPS.
        app.UseHsts();
        app.Use((context, next) =>
        {
            // At the start of the answer, because an error clears the headers that are there before.
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.ContentSecurityPolicy = "frame-ancestors 'none'";
                headers.XContentTypeOptions = "nosniff";
                headers["Referrer-Policy"] = "same-origin";
                return Task.CompletedTask;
            });
            return next(context);
        });
        // One line for each request. It has the path without the query string, because hub tokens are in the query.
        // Without this logger it writes to the static Log.Logger, which is silent here.
        app.UseSerilogRequestLogging(options => options.Logger = app.Services.GetRequiredService<Serilog.ILogger>());
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseClientFiles();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();
        app.UseRequestTimeouts();
        return app;
    }
}
