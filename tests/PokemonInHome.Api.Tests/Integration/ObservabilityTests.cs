using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Infrastructure.Outbox;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;
using Serilog.Events;
using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Core;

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
        ConcurrentQueue<string> commands = [];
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

    [Fact]
    public async Task A_conflict_is_not_logged_as_an_error()
    {
        var sink = new MemorySink();
        await using var host = factory.WithServices(services => services.AddSingleton<ILogEventSink>(sink));
        using var player = await host.CreatePlayerAsync();
        var name = TrainerName.Create(player.TrainerName).Value.ShouldBeOfType<TrainerName>();

        await Should.ThrowAsync<ConcurrencyException>(() => host.QueryAsync(db =>
        {
            db.Add(Player.Register(PlayerId.New(), name, Region.Kanto));
            return db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }));

        sink.Events.Where(entry => entry.Level >= LogEventLevel.Error).Select(entry => entry.RenderMessage(null)).ShouldBeEmpty();
    }

    [Fact]
    public async Task An_event_type_that_this_version_does_not_know_is_logged()
    {
        var sink = new MemorySink();
        await using var host = factory.WithServices(services => services.AddSingleton<ILogEventSink>(sink));
        using var player = await host.CreatePlayerAsync();

        await host.QueryAsync(db =>
        {
            db.Add(new OutboxMessage("FutureEvent", "{}", DateTimeOffset.UtcNow, null));
            return db.SaveChangesAsync(TestContext.Current.CancellationToken);
        });

        await TestHost.EventuallyAsync(
            () => Task.FromResult(sink.Events.Any(entry => entry.Level == LogEventLevel.Warning && entry.RenderMessage(null).Contains("FutureEvent"))), found => found);
    }
}
