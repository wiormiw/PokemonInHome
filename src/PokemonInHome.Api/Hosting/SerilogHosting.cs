using Serilog;

namespace PokemonInHome.Api.Hosting;

/// <summary>
/// Serilog is the only log pipeline. The levels are in the "Serilog" section of the configuration.
/// The code logs with <c>[LoggerMessage]</c>, not with the Serilog API.
/// </summary>
internal static class SerilogHosting
{
    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
    {
        var exportLogs = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);
        builder.Services.AddSerilog((services, logger) =>
        {
            logger
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .WriteTo.Console(formatProvider: System.Globalization.CultureInfo.InvariantCulture);
            // The sink reads the endpoint, protocol, headers and service name from the OTEL_* variables, which Aspire sets.
            if (exportLogs) logger.WriteTo.OpenTelemetry();
        }, preserveStaticLogger: true);
        return builder;
    }
}
