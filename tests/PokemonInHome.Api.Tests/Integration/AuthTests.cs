using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class AuthTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string NewEmail() => $"{Guid.NewGuid():N}@example.com";

    private static Task<HttpResponseMessage> Register(HttpClient client, string email, string trainerName, string password = TestPlayer.Password) =>
        client.PostAsJsonAsync("/api/auth/register", new { email, password, trainerName, hometown = "Kanto" }, Ct);

    private static Task<HttpResponseMessage> Login(HttpClient client, string email, string password = TestPlayer.Password, bool bearer = false) =>
        client.PostAsJsonAsync($"/api/auth/login?bearer={bearer}", new { email, password }, Ct);

    private static async Task<HttpResponseMessage> Me(HttpClient client, string? bearer = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        if (bearer is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        return await client.SendAsync(request, Ct);
    }

    [Fact]
    public async Task Register_then_cookie_login_reaches_a_protected_route()
    {
        using var client = factory.CreateApiClient();
        var (email, name) = (NewEmail(), ApiFactory.NewTrainerName());
        var id = (await (await Register(client, email, name)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

        var login = await Login(client, email);

        (await login.ShouldBe(HttpStatusCode.OK)).ValueKind.ShouldBe(JsonValueKind.Undefined, "a cookie sign-in shows no token to JavaScript");
        var cookie = login.Headers.GetValues("Set-Cookie").ShouldHaveSingleItem();
        cookie.ShouldContain("httponly");
        cookie.ShouldContain("secure");
        cookie.ShouldContain("samesite=lax");
        var me = await (await Me(client)).ShouldBe(HttpStatusCode.OK);
        me.GetProperty("id").GetGuid().ShouldBe(id);
        me.GetProperty("trainerName").GetString().ShouldBe(name);
    }

    [Fact]
    public async Task Bearer_login_returns_tokens_that_reach_a_protected_route()
    {
        using var player = await factory.CreatePlayerAsync();
        using var client = factory.CreateApiClient();

        var login = await Login(client, player.Email, bearer: true);

        login.Headers.Contains("Set-Cookie").ShouldBeFalse();
        var token = (await login.ShouldBe(HttpStatusCode.OK)).GetProperty("accessToken").GetString();
        (await (await Me(client, token)).ShouldBe(HttpStatusCode.OK)).GetProperty("id").GetGuid().ShouldBe(player.Id);
    }

    [Fact]
    public async Task Refresh_gives_a_new_access_token()
    {
        using var player = await factory.CreatePlayerAsync();
        using var client = factory.CreateApiClient();
        var refreshToken = (await (await Login(client, player.Email, bearer: true)).ShouldBe(HttpStatusCode.OK)).GetProperty("refreshToken").GetString();

        var refreshed = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken }, Ct);

        var token = (await refreshed.ShouldBe(HttpStatusCode.OK)).GetProperty("accessToken").GetString();
        await (await Me(client, token)).ShouldBe(HttpStatusCode.OK);
        var garbage = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = "garbage" }, Ct);
        (await garbage.ShouldBe(HttpStatusCode.Unauthorized)).Code().ShouldBe("account.sign_in_failed");
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_give_the_same_answer()
    {
        using var player = await factory.CreatePlayerAsync();
        using var client = factory.CreateApiClient();

        var wrong = await (await Login(client, player.Email, "wrong password")).ShouldBe(HttpStatusCode.Unauthorized);
        var unknown = await (await Login(client, NewEmail())).ShouldBe(HttpStatusCode.Unauthorized);

        wrong.Code().ShouldBe("account.sign_in_failed");
        unknown.GetProperty("detail").GetString().ShouldBe(wrong.GetProperty("detail").GetString());
        unknown.Code().ShouldBe(wrong.Code());
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account()
    {
        using var player = await factory.CreatePlayerAsync();
        using var client = factory.CreateApiClient();
        for (var attempt = 0; attempt < 5; attempt++)
            await (await Login(client, player.Email, "wrong password")).ShouldBe(HttpStatusCode.Unauthorized);

        await (await Login(client, player.Email)).ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Names_that_differ_only_in_case_conflict()
    {
        using var client = factory.CreateApiClient();
        var (name, secondEmail) = (ApiFactory.NewTrainerName(), NewEmail());
        await (await Register(client, NewEmail(), name.ToUpperInvariant())).ShouldBe(HttpStatusCode.Created);

        var second = await Register(client, secondEmail, name.ToLowerInvariant());

        (await second.ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("player.name_taken");
        await using var scope = factory.Services.CreateAsyncScope();
        (await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.AnyAsync(user => user.Email == secondEmail, Ct))
            .ShouldBeFalse("a refused registration leaves no account");
    }

    [Fact]
    public async Task Two_simultaneous_registrations_of_one_name_give_one_player()
    {
        using var client = factory.CreateApiClient();
        var name = ApiFactory.NewTrainerName();

        var responses = await Task.WhenAll(Register(client, NewEmail(), name), Register(client, NewEmail(), name));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.Created, HttpStatusCode.Conflict], ignoreOrder: true);
    }

    [Fact]
    public async Task An_email_can_register_one_time()
    {
        using var player = await factory.CreatePlayerAsync();
        using var client = factory.CreateApiClient();

        var second = await Register(client, player.Email.ToUpperInvariant(), ApiFactory.NewTrainerName());

        (await second.ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("account.email_taken");
    }

    [Theory]
    [InlineData("password", "ash@example.com", "short", "Ash")]
    [InlineData("email", "not an email", TestPlayer.Password, "Ash")]
    [InlineData("trainerName", "ash@example.com", TestPlayer.Password, "Ash Ketchum")]
    public async Task A_bad_field_is_a_validation_error_on_that_field(string field, string email, string password, string trainerName)
    {
        using var client = factory.CreateApiClient();

        var problem = await (await Register(client, email, trainerName, password)).ShouldBe(HttpStatusCode.BadRequest);

        problem.Code().ShouldBe("validation");
        problem.GetProperty("errors").EnumerateObject().Select(error => error.Name).ShouldBe([field]);
    }

    [Fact]
    public async Task An_unknown_property_is_refused_not_ignored()
    {
        using var client = factory.CreateApiClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "a@example.com", password = "x", isAdmin = true }, Ct);

        (await response.ShouldBe(HttpStatusCode.BadRequest)).Code().ShouldBe("bad_request");
    }

    [Theory]
    [InlineData("login", """{"email":null,"password":"x"}""", HttpStatusCode.BadRequest)]
    [InlineData("login", """{"email":"a@example.com","password":null}""", HttpStatusCode.BadRequest)]
    [InlineData("login", """{"email":"a\u0000@example.com","password":"x"}""", HttpStatusCode.Unauthorized)]
    [InlineData("register", """{"email":"a@example.com","password":null,"trainerName":"Ash"}""", HttpStatusCode.BadRequest)]
    [InlineData("register", """{"email":"a\u0000@example.com","password":"correct horse battery","trainerName":"NulAsh"}""", HttpStatusCode.BadRequest)]
    public async Task A_malformed_body_is_never_a_500(string route, string json, HttpStatusCode expected)
    {
        using var client = factory.CreateApiClient();
        using var body = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        await (await client.PostAsync($"/api/auth/{route}", body, Ct)).ShouldBe(expected);
    }

    [Fact]
    public async Task A_request_without_sign_in_is_401_and_not_a_redirect()
    {
        using var client = factory.CreateApiClient();

        (await (await Me(client)).ShouldBe(HttpStatusCode.Unauthorized)).Code().ShouldBe("unauthorized");
        await (await Me(client, "garbage")).ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Logout_clears_the_cookie()
    {
        using var player = await factory.CreatePlayerAsync();

        await (await player.Client.PostAsync("/api/auth/logout", null, Ct)).ShouldBe(HttpStatusCode.NoContent);

        await (await Me(player.Client)).ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Sign_in_attempts_have_their_own_rate_limit()
    {
        using var player = await factory.CreatePlayerAsync();
        await using var strict = factory.WithWebHostBuilder(host => host.UseSetting("ApiLimits:AuthRequestsPerMinute", "2"));
        using var client = strict.CreateClient(ApiFactory.HttpsClient);

        await (await Login(client, player.Email)).ShouldBe(HttpStatusCode.OK);
        await (await Login(client, player.Email)).ShouldBe(HttpStatusCode.OK);

        (await (await Login(client, player.Email)).ShouldBe(HttpStatusCode.TooManyRequests)).Code().ShouldBe("too_many_requests");
        await (await Me(client)).ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task The_health_endpoints_are_public()
    {
        using var client = factory.CreateApiClient();

        await (await client.GetAsync("/health/live", Ct)).Content.ReadAsStringAsync(Ct);
        (await client.GetAsync("/health/ready", Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
