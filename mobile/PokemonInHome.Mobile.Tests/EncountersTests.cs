namespace PokemonInHome.Mobile.Tests;

public sealed class EncountersTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;
    private static readonly Encounter Wild = new(Guid.CreateVersion7(), 25, 7, Now.AddMinutes(4), false);

    private static string Box(DateTimeOffset caughtAt) =>
        $$"""{"items":[{"id":"{{Guid.Empty}}","speciesId":25,"level":7,"caughtAt":"{{caughtAt:O}}","isShiny":false,"originalTrainer":"Red","nature":{"name":"Hardy"} }],"totalCount":1}""";

    private static async Task<(ThrowResult Result, FakeServer Server)> ThrowWithLostAnswer(Func<HttpRequestMessage, HttpResponseMessage> after)
    {
        var server = new FakeServer(request => request.Method == HttpMethod.Post ? throw new HttpRequestException("lost") : after(request));
        return (await new Encounters(server.SignedIn().Api).ThrowAsync(Wild), server);
    }

    [Fact]
    public async Task A_lost_answer_never_throws_a_second_time()
    {
        var (result, server) = await ThrowWithLostAnswer(request => request.RequestUri!.AbsolutePath.EndsWith("/active", StringComparison.Ordinal)
            ? FakeServer.Problem(HttpStatusCode.NotFound, "encounter.none_active") : FakeServer.Json(Box(Now)));

        result.Outcome.ShouldBe("Caught");
        server.Asked.Count(one => one.StartsWith("POST", StringComparison.Ordinal)).ShouldBe(1);
    }

    [Fact]
    public async Task An_older_catch_of_the_same_kind_does_not_count() =>
        (await ThrowWithLostAnswer(request => request.RequestUri!.AbsolutePath.EndsWith("/active", StringComparison.Ordinal)
            ? FakeServer.Problem(HttpStatusCode.NotFound, "encounter.none_active") : FakeServer.Json(Box(Now.AddHours(-1))))).Result.Outcome.ShouldBe("Fled");

    [Fact]
    public async Task It_can_still_stand_there() =>
        (await ThrowWithLostAnswer(_ => FakeServer.Json($$"""{"id":"{{Wild.Id}}","speciesId":25,"level":7,"expiresAt":"{{Wild.ExpiresAt:O}}","isShiny":false}"""))).Result.Outcome.ShouldBe("Lost");

    [Fact]
    public async Task Looking_too_soon_waits_and_looks_again()
    {
        var tries = 0;
        var server = new FakeServer(_ => ++tries < 3 ? FakeServer.Problem(HttpStatusCode.Conflict, "encounter.too_soon")
            : FakeServer.Json($$"""{"id":"{{Wild.Id}}","speciesId":25,"level":7,"expiresAt":"{{Wild.ExpiresAt:O}}","isShiny":false}"""));

        (await new Encounters(server.SignedIn().Api) { Pause = TimeSpan.Zero }.LookAsync("Meadow")).SpeciesId.ShouldBe(25);
    }

    private static string One(Guid id) => $$"""{"id":"{{id}}","speciesId":150,"level":50,"expiresAt":"{{Now.AddMinutes(4):O}}","isShiny":false}""";

    [Theory, InlineData(HttpStatusCode.BadGateway, "proxy"), InlineData(HttpStatusCode.Conflict, "encounter.no_legend")]
    public async Task A_legend_is_not_lost_with_its_answer(HttpStatusCode status, string code)
    {
        var legend = Guid.CreateVersion7();
        var server = new FakeServer(request => request.Method == HttpMethod.Post ? FakeServer.Problem(status, code) : FakeServer.Json(One(legend)));

        (await new Encounters(server.SignedIn().Api).MeetLegendAsync(known: Wild.Id)).Id.ShouldBe(legend);
    }

    [Fact]
    public async Task The_last_wild_one_is_not_taken_for_a_legend()
    {
        var server = new FakeServer(request => request.Method == HttpMethod.Post ? FakeServer.Problem(HttpStatusCode.Conflict, "encounter.no_legend") : FakeServer.Json(One(Wild.Id)));

        (await Should.ThrowAsync<ApiException>(() => new Encounters(server.SignedIn().Api).MeetLegendAsync(known: Wild.Id))).Code.ShouldBe("encounter.no_legend");
    }

    [Fact]
    public async Task Without_an_answer_no_legend_is_near() =>
        (await new Encounters(new FakeServer(_ => throw new HttpRequestException("lost")).SignedIn().Api).IsLegendNearAsync()).ShouldBeFalse();
}
