using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Application.Trades;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class TradeTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<HttpResponseMessage> Offer(TestPlayer player, Guid offered, Guid requested) =>
        player.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = offered, requestedPokemonId = requested }, Ct);

    private static async Task<Guid> Offered(TestPlayer player, Guid offered, Guid requested) =>
        (await (await Offer(player, offered, requested)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

    private static Task<HttpResponseMessage> Act(TestPlayer player, Guid trade, string action) =>
        player.Client.PostAsync($"/api/trades/{trade}/{action}", null, Ct);

    private static async Task<TradesResponse> Trades(TestPlayer player) =>
        (await player.Client.GetFromJsonAsync<TradesResponse>("/api/trades", Ct)).ShouldNotBeNull();

    private static Task<OwnedPokemon> Pokemon(WebApplicationFactory<Program> host, Guid id) =>
        host.QueryAsync(db => db.Set<OwnedPokemon>().SingleAsync(pokemon => pokemon.Id == new OwnedPokemonId(id), Ct));

    private static Task<PokedexResponse> CaughtTwo(TestPlayer player) => TestHost.EventuallyAsync(
        async () => (await player.Client.GetFromJsonAsync<PokedexResponse>("/api/pokedex", Ct))!, pokedex => pokedex.Caught == 2);

    [Fact]
    public async Task An_accepted_trade_swaps_owners_and_updates_both_pokedexes()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var (pikachu, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120));
        var trade = await Offered(ash, pikachu, staryu);

        await (await Act(misty, trade, "accept")).ShouldBe(HttpStatusCode.NoContent);

        var (gotPikachu, gotStaryu) = (await Pokemon(factory, pikachu), await Pokemon(factory, staryu));
        (gotPikachu.OwnerId!.Value.Value, gotPikachu.OriginalTrainerId.Value).ShouldBe((misty.Id, ash.Id));
        (gotStaryu.OwnerId!.Value.Value, gotStaryu.OriginalTrainerId.Value).ShouldBe((ash.Id, misty.Id));
        (await CaughtTwo(ash)).Entries.Select(entry => entry.SpeciesId).ShouldBe([25, 120]);
        (await CaughtTwo(misty)).Entries.Select(entry => entry.SpeciesId).ShouldBe([25, 120]);
    }

    [Fact]
    public async Task Both_players_see_the_trade_open_and_then_closed()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var trade = await Offered(ash, await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120));

        foreach (var player in new[] { ash, misty })
        {
            var open = (await Trades(player)).Open.ShouldHaveSingleItem();
            (open.Id, open.Proposer, open.Recipient, open.State).ShouldBe((trade, ash.TrainerName, misty.TrainerName, "Open"));
            (open.Offered.SpeciesId, open.Requested.SpeciesId).ShouldBe((25, 120));
        }
        await (await Act(misty, trade, "reject")).ShouldBe(HttpStatusCode.NoContent);

        var after = await Trades(ash);
        after.Open.ShouldBeEmpty();
        after.Closed.ShouldHaveSingleItem().State.ShouldBe("Rejected");
    }

    [Fact]
    public async Task An_accepted_trade_cancels_other_offers_for_either_pokemon()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty, brock);
        var (pikachu, staryu, onix) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120), await factory.CatchAsync(brock, 95));
        var trade = await Offered(ash, pikachu, staryu);
        await Offered(brock, onix, pikachu);
        await Offered(brock, onix, staryu);
        await Offered(misty, staryu, onix);

        await (await Act(misty, trade, "accept")).ShouldBe(HttpStatusCode.NoContent);

        var brocks = await Trades(brock);
        brocks.Open.ShouldBeEmpty();
        brocks.Closed.Select(closed => closed.State).ShouldBe(["Cancelled", "Cancelled", "Cancelled"]);
    }

    [Fact]
    public async Task Two_offers_for_one_pokemon_accepted_together_complete_once()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty, brock);
        var (pikachu, staryu, onix) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120), await factory.CatchAsync(brock, 95));
        var (toMisty, toBrock) = (await Offered(ash, pikachu, staryu), await Offered(ash, pikachu, onix));

        var responses = await Task.WhenAll(Act(misty, toMisty, "accept"), Act(brock, toBrock, "accept"));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.NoContent, HttpStatusCode.Conflict], ignoreOrder: true);
        var mistyWon = responses[0].StatusCode == HttpStatusCode.NoContent;
        (await Pokemon(factory, pikachu)).OwnerId!.Value.Value.ShouldBe(mistyWon ? misty.Id : brock.Id);
        (await Pokemon(factory, staryu)).OwnerId!.Value.Value.ShouldBe(mistyWon ? ash.Id : misty.Id);
        (await Pokemon(factory, onix)).OwnerId!.Value.Value.ShouldBe(mistyWon ? brock.Id : ash.Id);
    }

    [Fact]
    public async Task An_offer_made_while_a_trade_commits_goes_to_the_new_owner()
    {
        var late = new LateOffer();
        await using var host = factory.WithServices(services => services.AddSingleton(late).AddInTransactionHandler<TradeAccepted, OffersDuringTheTrade>());
        using var ash = await host.CreatePlayerAsync();
        using var misty = await host.CreatePlayerAsync();
        using var brock = await host.CreatePlayerAsync();
        await host.MeetAsync(ash, misty, brock);
        var (pikachu, staryu, onix) = (await host.CatchAsync(ash, 25), await host.CatchAsync(misty, 120), await host.CatchAsync(brock, 95));
        var trade = await Offered(ash, pikachu, staryu);
        // The accepted trade cancelled its conflicts already, and did not commit yet. Now Brock asks for the Pikachu.
        late.Send = () => Offer(brock, onix, pikachu);

        await (await Act(misty, trade, "accept")).ShouldBe(HttpStatusCode.NoContent);
        await (await late.Response.ShouldNotBeNull()).ShouldBe(HttpStatusCode.Created);

        (await Trades(ash)).Open.ShouldBeEmpty("the Pikachu left Ash");
        (await Trades(brock)).Open.ShouldHaveSingleItem().Recipient.ShouldBe(misty.TrainerName);
    }

    [Fact]
    public async Task The_same_offer_can_be_open_one_time()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var (pikachu, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120));

        var responses = await Task.WhenAll(Offer(ash, pikachu, staryu), Offer(ash, pikachu, staryu));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.Created, HttpStatusCode.Conflict], ignoreOrder: true);
        (await (await Offer(ash, pikachu, staryu)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("trade.already_offered");
        await (await Act(ash, (await Trades(ash)).Open.ShouldHaveSingleItem().Id, "cancel")).ShouldBe(HttpStatusCode.NoContent);
        await Offered(ash, pikachu, staryu);
    }

    [Fact]
    public async Task A_player_has_at_most_20_open_offers()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var pikachu = await factory.CatchAsync(ash, 25);
        for (var i = 1; i <= 20; i++) await Offered(ash, pikachu, await factory.CatchAsync(misty, i));

        var refused = await Offer(ash, pikachu, await factory.CatchAsync(misty, 21));

        (await refused.ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("trade.too_many_open");
    }

    [Fact]
    public async Task A_failing_in_transaction_handler_rolls_the_trade_back()
    {
        await using var host = factory.WithServices(services => services.AddInTransactionHandler<TradeAccepted, Refuses>());
        using var ash = await host.CreatePlayerAsync();
        using var misty = await host.CreatePlayerAsync();
        await host.MeetAsync(ash, misty);
        var (pikachu, staryu) = (await host.CatchAsync(ash, 25), await host.CatchAsync(misty, 120));
        var trade = await Offered(ash, pikachu, staryu);

        await (await Act(misty, trade, "accept")).ShouldBe(HttpStatusCode.InternalServerError);

        (await Pokemon(host, pikachu)).OwnerId!.Value.Value.ShouldBe(ash.Id);
        (await Pokemon(host, staryu)).OwnerId!.Value.Value.ShouldBe(misty.Id);
        (await Trades(ash)).Open.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task A_trade_survives_a_failing_notifier_and_retries()
    {
        var notifier = new FailsOnce();
        await using var host = factory.WithServices(services => services.AddSingleton<IGameNotifier>(notifier));
        using var ash = await host.CreatePlayerAsync();
        using var misty = await host.CreatePlayerAsync();
        await host.MeetAsync(ash, misty);
        var (pikachu, staryu) = (await host.CatchAsync(ash, 25), await host.CatchAsync(misty, 120));
        var trade = await Offered(ash, pikachu, staryu);

        await (await Act(misty, trade, "accept")).ShouldBe(HttpStatusCode.NoContent);

        (await Pokemon(host, pikachu)).OwnerId!.Value.Value.ShouldBe(misty.Id);
        await TestHost.EventuallyAsync(() => Task.FromResult(notifier.Completed.Distinct().Count()), players => players == 2);
        notifier.Failed.ShouldBeTrue();
    }

    [Fact]
    public async Task A_pokemon_that_moved_cannot_be_traded()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty, brock);
        var (pikachu, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120));
        var trade = await Offered(ash, pikachu, staryu);
        // An offer that is made while a different trade commits is not cancelled by it. Make that state directly.
        await factory.QueryAsync(async db =>
        {
            (await db.Set<OwnedPokemon>().SingleAsync(pokemon => pokemon.Id == new OwnedPokemonId(pikachu), Ct)).TransferTo(new PlayerId(brock.Id));
            return await db.SaveChangesAsync(Ct);
        });

        (await (await Act(misty, trade, "accept")).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("trade.pokemon_moved");

        (await Pokemon(factory, staryu)).OwnerId!.Value.Value.ShouldBe(misty.Id);
    }

    [Fact]
    public async Task A_third_player_cannot_see_or_accept_the_trade()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var stranger = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var trade = await Offered(ash, await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120));

        (await Trades(stranger)).Open.ShouldBeEmpty();
        foreach (var action in new[] { "accept", "reject", "cancel" })
            (await (await Act(stranger, trade, action)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("trade.not_found");
    }

    [Fact]
    public async Task Requesting_my_own_pokemon_is_400()
    {
        using var ash = await factory.CreatePlayerAsync();
        var (pikachu, bulbasaur) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 1));

        var problem = await (await Offer(ash, pikachu, bulbasaur)).ShouldBe(HttpStatusCode.BadRequest);

        problem.GetProperty("errors").TryGetProperty("requestedPokemonId", out _).ShouldBeTrue();
        (await Trades(ash)).Open.ShouldBeEmpty();
        await (await Offer(ash, pikachu, Guid.NewGuid())).ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Offer_accept_reject_and_cancel_notify_over_signalr()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var (pikachu, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120));
        await using var ashes = await HubProbe.ConnectAsync(host, ash);
        await using var mistys = await HubProbe.ConnectAsync(host, misty);

        var rejected = await Offered(ash, pikachu, staryu);
        await mistys.WaitFor($"TradeOffered {rejected}");
        await (await Act(misty, rejected, "reject")).ShouldBe(HttpStatusCode.NoContent);
        await ashes.WaitFor($"TradeClosed {rejected}");

        var cancelled = await Offered(ash, pikachu, staryu);
        await (await Act(ash, cancelled, "cancel")).ShouldBe(HttpStatusCode.NoContent);
        await mistys.WaitFor($"TradeClosed {cancelled}");

        var accepted = await Offered(ash, pikachu, staryu);
        await (await Act(misty, accepted, "accept")).ShouldBe(HttpStatusCode.NoContent);
        await ashes.WaitFor($"TradeCompleted {accepted}");
        await mistys.WaitFor($"TradeCompleted {accepted}");
    }

    private sealed class LateOffer
    {
        public Func<Task<HttpResponseMessage>>? Send { get; set; }

        public Task<HttpResponseMessage>? Response { get; set; }
    }

    private sealed class OffersDuringTheTrade(LateOffer late) : IInTransactionHandler<TradeAccepted>
    {
        public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
        {
            late.Response = late.Send!();
            // The offer must wait for this trade, so it cannot be ready here.
            await Task.WhenAny(late.Response, Task.Delay(500, cancellationToken));
        }
    }

    private sealed class Refuses : IInTransactionHandler<TradeAccepted>
    {
        public Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken) => throw new InvalidOperationException("Refused by the test.");
    }

    private sealed class FailsOnce : IGameNotifier
    {
        public bool Failed { get; private set; }

        public ConcurrentQueue<PlayerId> Completed { get; } = [];

        public Task PokedexChanged(PlayerId player, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task FriendsChanged(PlayerId player, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task FeedChanged(IReadOnlyCollection<PlayerId> players, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task ChatChanged(IReadOnlyCollection<PlayerId> players, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task TradeOffered(PlayerId player, Guid tradeId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task TradeClosed(PlayerId player, Guid tradeId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task GiftReceived(PlayerId player, Guid pokemonId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task SightingsImported(PlayerId player, Guid importId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task BattleChallenged(PlayerId player, Guid battleId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task BattleChanged(PlayerId player, Guid battleId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task TradeCompleted(PlayerId player, Guid tradeId, CancellationToken cancellationToken)
        {
            if (!Failed)
            {
                Failed = true;
                throw new InvalidOperationException("Failed one time by the test.");
            }
            Completed.Enqueue(player);
            return Task.CompletedTask;
        }
    }
}
