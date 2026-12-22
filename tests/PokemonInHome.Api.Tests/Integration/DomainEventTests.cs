using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Species;
using PokemonInHome.Infrastructure.Outbox;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The two kinds of domain event, with extra handlers in the real app.</summary>
public sealed class DomainEventTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Encounter EncounterOf(Guid player) =>
        Encounter.Start(new PlayerId(player), new SpeciesId(25), 5, new Ivs(0, 0, 0, 0, 0, 0), DateTimeOffset.UtcNow);

    private static async Task<(int Encounters, int Seen, int Outbox)> Saved(AppDbContext db) =>
        (await db.Set<Encounter>().CountAsync(Ct), await db.Set<PokedexEntry>().CountAsync(Ct), await db.OutboxMessages.CountAsync(Ct));

    [Fact]
    public async Task A_failing_in_transaction_handler_rolls_everything_back()
    {
        await using var host = factory.WithServices(services => services.AddInTransactionHandler<EncounterStarted, Refuses>());
        using var player = await host.CreatePlayerAsync();

        await (await player.Client.PostAsync("/api/encounters", null, Ct)).ShouldBe(HttpStatusCode.InternalServerError);

        (await host.QueryAsync(Saved)).ShouldBe((0, 0, 0));
    }

    [Fact]
    public async Task Events_raised_by_in_transaction_handlers_are_also_handled()
    {
        var friend = new Friend();
        await using var host = factory.WithServices(services => services.AddSingleton(friend).AddInTransactionHandler<EncounterStarted, StartsOneForAFriend>());
        using var player = await host.CreatePlayerAsync();
        using var other = await host.CreatePlayerAsync();
        friend.Id = other.Id;

        await (await player.Client.PostAsync("/api/encounters", null, Ct)).ShouldBe(HttpStatusCode.Created);

        // The second encounter raised its own event: its species is seen, and it has its own outbox row.
        (await host.QueryAsync(Saved)).ShouldBe((2, 2, 2));
    }

    [Fact]
    public async Task An_endless_event_chain_stops_after_10_rounds()
    {
        var rounds = new Rounds();
        await using var host = factory.WithServices(services => services.AddSingleton(rounds).AddInTransactionHandler<EncounterStarted, NeverStops>());
        using var player = await host.CreatePlayerAsync();

        await (await player.Client.PostAsync("/api/encounters", null, Ct)).ShouldBe(HttpStatusCode.InternalServerError);

        rounds.Count.ShouldBe(10);
        (await host.QueryAsync(Saved)).ShouldBe((0, 0, 0));
    }

    [Fact]
    public async Task A_failing_outbox_handler_leaves_the_change_and_retries()
    {
        var rounds = new Rounds();
        await using var host = factory.WithServices(services => services.AddSingleton(rounds).AddOutboxHandler<EncounterStarted, FailsOnce>());
        using var player = await host.CreatePlayerAsync();

        await (await player.Client.PostAsync("/api/encounters", null, Ct)).ShouldBe(HttpStatusCode.Created);

        var message = await TestHost.EventuallyAsync(
            () => host.QueryAsync(db => db.OutboxMessages.AsNoTracking().SingleAsync(Ct)), message => message.ProcessedAt is not null);
        message.Attempts.ShouldBe(1);
        rounds.Count.ShouldBe(2);
        (await host.QueryAsync(Saved)).ShouldBe((1, 1, 1));
    }

    [Fact]
    public async Task A_failed_message_waits_longer_before_each_retry()
    {
        var (rounds, clock) = (new Rounds(), new ShiftedClock());
        await using var host = factory.WithServices(services =>
            services.AddSingleton(rounds).AddSingleton<TimeProvider>(clock).AddOutboxHandler<EncounterStarted, AlwaysFails>());
        using var player = await host.CreatePlayerAsync();
        await (await player.Client.PostAsync("/api/encounters", null, Ct)).ShouldBe(HttpStatusCode.Created);
        Task<OutboxMessage> Failed(int attempts) => TestHost.EventuallyAsync(
            () => host.QueryAsync(db => db.OutboxMessages.AsNoTracking().SingleAsync(Ct)), message => message.Attempts == attempts);
        List<TimeSpan> waits = [];

        for (var attempt = 1; attempt <= 4; attempt++)
        {
            var failed = await Failed(attempt);
            waits.Add(failed.NextAttemptAt.ShouldNotBeNull() - clock.GetUtcNow());
            clock.Offset += TimeSpan.FromMinutes(10);
        }

        waits.ShouldBeInOrder();
        waits[3].ShouldBeGreaterThan(TimeSpan.FromSeconds(10), "a restart of Redis must not use up all attempts");
    }

    [Fact]
    public async Task Outbox_work_links_to_the_request_that_caused_it()
    {
        using var player = await factory.CreatePlayerAsync();
        var trace = ActivityTraceId.CreateRandom();
        ConcurrentQueue<ActivityTraceId> links = [];
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name is "PokemonInHome.Outbox" or "Microsoft.AspNetCore",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = activity => { foreach (var link in activity.Links) links.Enqueue(link.Context.TraceId); },
        };
        ActivitySource.AddActivityListener(listener);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/encounters");
        request.Headers.Add("traceparent", $"00-{trace}-{ActivitySpanId.CreateRandom()}-01");

        await (await player.Client.SendAsync(request, Ct)).ShouldBe(HttpStatusCode.Created);

        await TestHost.EventuallyAsync(() => Task.FromResult(links.Contains(trace)), found => found);
    }

    [Fact]
    public async Task Synchronous_SaveChanges_with_events_throws()
    {
        using var player = await factory.CreatePlayerAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Add(EncounterOf(player.Id));

        Should.Throw<NotSupportedException>(() => db.SaveChanges());
    }

    private sealed class Friend
    {
        public Guid Id { get; set; }
    }

    private sealed class Rounds
    {
        public int Count { get; set; }
    }

    private sealed class Refuses : IInTransactionHandler<EncounterStarted>
    {
        public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken) => throw new InvalidOperationException("Refused by the test.");
    }

    private sealed class StartsOneForAFriend(DbContext db, Friend friend) : IInTransactionHandler<EncounterStarted>
    {
        public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken)
        {
            if (domainEvent.PlayerId != friend.Id) db.Add(EncounterOf(friend.Id));
            return Task.CompletedTask;
        }
    }

    private sealed class NeverStops(DbContext db, Rounds rounds) : IInTransactionHandler<EncounterStarted>
    {
        public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken)
        {
            rounds.Count++;
            db.Add(EncounterOf(Guid.NewGuid()));
            return Task.CompletedTask;
        }
    }

    private sealed class AlwaysFails(Rounds rounds) : IOutboxHandler<EncounterStarted>
    {
        public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken) =>
            throw new InvalidOperationException($"Failure {++rounds.Count} by the test.");
    }

    private sealed class FailsOnce(Rounds rounds) : IOutboxHandler<EncounterStarted>
    {
        public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken) =>
            ++rounds.Count == 1 ? throw new InvalidOperationException("Failed one time by the test.") : Task.CompletedTask;
    }
}
