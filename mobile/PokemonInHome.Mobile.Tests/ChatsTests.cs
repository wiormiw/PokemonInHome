namespace PokemonInHome.Mobile.Tests;

public sealed class ChatsTests
{
    private static Message Say(int number) => new(new Guid(number, 0, 0, new byte[8]), "Red", $"{number}", null, DateTimeOffset.UnixEpoch);

    private static List<Message> Say(int from, int to) => [.. Enumerable.Range(to, from - to + 1).Reverse().Select(number => Say(number))];

    [Fact]
    public void A_new_page_goes_in_front_of_the_ones_that_are_here() =>
        Chats.Newest(Say(40, 1), Say(42, 13)).Count.ShouldBe(42);

    [Fact]
    public void With_a_gap_between_them_it_starts_again() =>
        Chats.Newest(Say(10, 1), Say(80, 51)).Count.ShouldBe(30);

    [Fact]
    public async Task Another_shown_Pokemon_is_not_the_one_that_got_lost()
    {
        var page = $$"""{"items":[{"id":"{{Guid.NewGuid()}}","from":"Red","pokemon":{"id":"{{Guid.NewGuid()}}","speciesId":25,"level":5,"isShiny":false},"at":"2026-12-23T10:00:00Z"}],"totalCount":1}""";
        var (api, _) = new FakeServer(request => request.Method == HttpMethod.Post ? throw new HttpRequestException("lost") : FakeServer.Json(page)).SignedIn();

        await Should.ThrowAsync<ApiException>(() => Chats.SayAsync(api, "/groups/1/messages", "Red", new MessageRequest(null, Guid.NewGuid()), []));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task After_a_lost_answer_it_looks_if_the_message_arrived(bool isThere)
    {
        var page = isThere ? $$"""{"items":[{"id":"{{Guid.NewGuid()}}","from":"Red","text":"Hi","at":"2026-12-23T10:00:00Z"}],"totalCount":1}""" : """{"items":[],"totalCount":0}""";
        var server = new FakeServer(request => request.Method == HttpMethod.Post ? throw new HttpRequestException("lost") : FakeServer.Json(page));
        var (api, _) = server.SignedIn();

        var say = () => Chats.SayAsync(api, "/friends/Blue/messages", "Red", new MessageRequest("Hi"), []);

        if (isThere) await Should.NotThrowAsync(say);
        else (await Should.ThrowAsync<ApiException>(say)).Status.ShouldBe(0);
    }
}
