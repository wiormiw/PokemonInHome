using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Core;
using Serilog.Events;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class ObservabilityTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Each_request_is_logged_one_time_with_its_trace()
    {
        factory.CreateApiClient().Dispose();
        var sink = new MemorySink();
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<ILogEventSink>(sink)));
        using var client = host.CreateClient(ApiFactory.HttpsClient);

        await (await client.GetAsync("/api/auth/me", Ct)).ShouldBe(HttpStatusCode.Unauthorized);

        var log = sink.Events.Where(entry => entry.Properties.ContainsKey("RequestPath") && entry.Properties.ContainsKey("Elapsed")).ShouldHaveSingleItem();
        log.RenderMessage(null).ShouldContain("/api/auth/me");
        log.TraceId.ShouldNotBeNull();
    }

    [Fact]
    public async Task The_outbox_poll_is_not_traced()
    {
        var commands = new ConcurrentQueue<string>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == "Npgsql",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = activity => commands.Enqueue(string.Join(' ', activity.TagObjects.Select(tag => tag.Value))),
        };
        ActivitySource.AddActivityListener(listener);

        // The registration shows that the listener hears commands. The test host polls many times in this second.
        using var player = await factory.CreatePlayerAsync();
        await Task.Delay(TimeSpan.FromSeconds(1), Ct);

        commands.ShouldContain(command => command.Contains("players", StringComparison.Ordinal));
        commands.ShouldNotContain(command => command.Contains("SKIP LOCKED", StringComparison.Ordinal));
    }

    private sealed class MemorySink : ILogEventSink
    {
        public ConcurrentQueue<LogEvent> Events { get; } = [];

        public void Emit(LogEvent logEvent) => Events.Enqueue(logEvent);
    }
}
