using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>Passwords and emails, with a real mail server that keeps what it gets.</summary>
public sealed partial class PasswordTests(ApiFactory factory)
{
    private const string Next = "a different password";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<HttpResponseMessage> Login(HttpClient client, string email, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new { email, password }, Ct);

    /// <summary>Waits until this address has so many emails with this subject, and gives the newest link.</summary>
    private async Task<(string Id, string Token)> LinkAsync(string email, string subject, int count = 1)
    {
        using var mail = new HttpClient { BaseAddress = factory.Mailbox };
        var found = await TestHost.EventuallyAsync(
            async () => (await mail.GetFromJsonAsync<System.Text.Json.JsonElement>($"/api/v1/search?query={Uri.EscapeDataString($"to:{email} subject:\"{subject}\"")}", Ct)).GetProperty("messages"),
            messages => messages.GetArrayLength() >= count);
        found.GetArrayLength().ShouldBe(count);
        var message = await mail.GetFromJsonAsync<System.Text.Json.JsonElement>($"/api/v1/message/{found[0].GetProperty("ID").GetString()}", Ct);
        var link = Link().Match(message.GetProperty("Text").GetString()!);
        return (link.Groups["id"].Value, Uri.UnescapeDataString(link.Groups["token"].Value));
    }

    [GeneratedRegex(@"https://game\.test/account#do=(?:reset|confirm)&id=(?<id>[0-9a-f-]+)&token=(?<token>\S+)")]
    private static partial Regex Link();

    [Fact]
    public async Task A_new_account_gets_an_email_whose_link_confirms_the_address()
    {
        using var player = await factory.CreatePlayerAsync();
        var before = await (await player.Client.GetAsync("/api/auth/account", Ct)).ShouldBe(HttpStatusCode.OK);
        (before.GetProperty("email").GetString(), before.GetProperty("isConfirmed").GetBoolean()).ShouldBe((player.Email, false));

        var (id, token) = await LinkAsync(player.Email, "Confirm your email");
        using var visitor = factory.CreateApiClient();
        (await visitor.PostAsJsonAsync("/api/auth/email/confirm", new { id, token = "wrong" }, Ct)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await visitor.PostAsJsonAsync("/api/auth/email/confirm", new { id, token }, Ct)).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        (await (await player.Client.GetAsync("/api/auth/account", Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("isConfirmed").GetBoolean().ShouldBeTrue();
    }

    [Fact]
    public async Task A_forgotten_password_is_replaced_with_the_link_from_the_email_and_the_link_works_one_time()
    {
        using var player = await factory.CreatePlayerAsync();
        using var visitor = factory.CreateApiClient();
        // Five wrong passwords lock the account. The owner of the mailbox gets in anyway.
        for (var i = 0; i < 5; i++) await Login(visitor, player.Email, "not the password");

        (await visitor.PostAsJsonAsync("/api/auth/password/forgot", new { player.Email }, Ct)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var (id, token) = await LinkAsync(player.Email, "Choose a new password");

        (await (await visitor.PostAsJsonAsync("/api/auth/password/reset", new { id, token, password = "short" }, Ct)).ShouldBe(HttpStatusCode.BadRequest))
            .GetProperty("errors").TryGetProperty("password", out _).ShouldBeTrue();
        (await visitor.PostAsJsonAsync("/api/auth/password/reset", new { id, token, password = Next }, Ct)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await visitor.PostAsJsonAsync("/api/auth/password/reset", new { id, token, password = "one more password" }, Ct)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        (await Login(visitor, player.Email, TestPlayer.Password)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await Login(visitor, player.Email, Next)).StatusCode.ShouldBe(HttpStatusCode.OK);
        await LinkAsync(player.Email, "Your password changed");
    }

    [Fact]
    public async Task Asking_again_at_once_sends_no_second_email_and_an_unknown_address_gets_the_same_answer()
    {
        using var player = await factory.CreatePlayerAsync();
        using var visitor = factory.CreateApiClient();

        foreach (var email in (string[])[player.Email, player.Email, $"{Guid.NewGuid():N}@example.com", "a\0b@example.com"])
            (await visitor.PostAsJsonAsync("/api/auth/password/forgot", new { email }, Ct)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        await LinkAsync(player.Email, "Choose a new password");
        await Task.Delay(500, Ct);

        await LinkAsync(player.Email, "Choose a new password");
    }

    [Fact]
    public async Task A_new_password_needs_the_old_one_keeps_this_device_and_signs_out_the_others()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var player = await host.CreatePlayerAsync();
        using var other = host.CreateClient(ApiFactory.HttpsClient);
        (await Login(other, player.Email, TestPlayer.Password)).StatusCode.ShouldBe(HttpStatusCode.OK);

        (await (await player.Client.PostAsJsonAsync("/api/auth/password", new { current = "not the password", password = Next }, Ct)).ShouldBe(HttpStatusCode.BadRequest))
            .GetProperty("errors").TryGetProperty("current", out _).ShouldBeTrue();
        (await player.Client.PostAsJsonAsync("/api/auth/password", new { current = TestPlayer.Password, password = Next }, Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
        clock.Offset = TimeSpan.FromMinutes(2);

        (await player.Client.GetAsync("/api/auth/me", Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await other.GetAsync("/api/auth/me", Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await Login(other, player.Email, Next)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
