using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Pokedex;
using Serilog.Core;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class RealtimeTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task After_a_catch_only_that_player_is_notified()
    {
        await using var host = factory.OnKestrel();
        using var player = await factory.CreatePlayerAsync();
        using var other = await factory.CreatePlayerAsync();
        await using var mine = await HubProbe.ConnectAsync(host, player);
        await using var theirs = await HubProbe.ConnectAsync(host, other);

        await factory.CatchAsync(player, 25);

        // One for the encounter and one for the catch.
        await mine.WaitFor("PokedexChanged", times: 2);
        theirs.Messages.ShouldBeEmpty();
    }

    [Fact]
    public async Task When_notified_the_pokedex_is_already_fresh()
    {
        await using var host = factory.OnKestrel();
        using var player = await factory.CreatePlayerAsync();
        await using var probe = await HubProbe.ConnectAsync(host, player);
        (await player.Client.GetFromJsonAsync<PokedexResponse>("/api/pokedex", Ct))!.Caught.ShouldBe(0);

        await factory.CatchAsync(player, 25);
        await probe.WaitFor("PokedexChanged", times: 2);

        (await player.Client.GetFromJsonAsync<PokedexResponse>("/api/pokedex", Ct))!.Caught.ShouldBe(1);
    }

    [Fact]
    public async Task A_message_goes_out_right_after_the_commit_not_at_the_next_poll()
    {
        await using var host = factory.WithWebHostBuilder(builder => builder
            .UseSetting("ConnectionStrings:appdb", factory.NewDatabase()).UseSetting("Outbox:PollInterval", "00:10:00"));
        using var player = await host.CreatePlayerAsync();
        await host.CatchAsync(player, 25);

        await TestHost.EventuallyAsync(
            () => host.QueryAsync(db => db.OutboxMessages.CountAsync(message => message.ProcessedAt == null, Ct)), waiting => waiting == 0);
    }

    [Fact]
    public async Task A_connection_without_sign_in_is_refused()
    {
        await using var host = factory.OnKestrel();

        var refused = await Should.ThrowAsync<HttpRequestException>(() => HubProbe.ConnectAsync(host, player: null));

        refused.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task A_bearer_token_in_the_query_works_only_for_hubs()
    {
        using var player = await factory.CreatePlayerAsync();
        using var client = factory.CreateApiClient();
        var query = $"access_token={Uri.EscapeDataString(await player.BearerTokenAsync())}";

        await (await client.PostAsync($"/hubs/game/negotiate?negotiateVersion=1&{query}", null, Ct)).ShouldBe(HttpStatusCode.OK);
        await (await client.GetAsync($"/api/pokedex?{query}", Ct)).ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task The_access_token_never_appears_in_the_logs()
    {
        var sink = new MemorySink();
        await using var host = factory.WithServices(services => services.AddSingleton<ILogEventSink>(sink));
        using var player = await host.CreatePlayerAsync();
        using var client = host.CreateClient(ApiFactory.HttpsClient);
        var token = await player.BearerTokenAsync();
        var secret = token[..40];

        await (await client.PostAsync($"/hubs/game/negotiate?negotiateVersion=1&access_token={Uri.EscapeDataString(token)}", null, Ct)).ShouldBe(HttpStatusCode.OK);

        var logs = sink.Events.Select(entry => entry.RenderMessage(null) + string.Join(' ', entry.Properties.Values)).ToList();
        logs.ShouldContain(log => log.Contains("/hubs/game/negotiate", StringComparison.Ordinal));
        logs.ShouldNotContain(log => log.Contains(secret, StringComparison.Ordinal));
    }
}
