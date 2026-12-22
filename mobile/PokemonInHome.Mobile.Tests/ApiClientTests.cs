namespace PokemonInHome.Mobile.Tests;

public sealed class ApiClientTests
{
    private const string NewTokens = """{"tokenType":"Bearer","accessToken":"new","expiresIn":900,"refreshToken":"refresh2"}""";

    private static bool IsRefresh(HttpRequestMessage request) => request.RequestUri!.AbsolutePath == "/api/auth/refresh";

    [Fact]
    public async Task Two_questions_with_an_old_token_ask_for_a_new_one_only_once()
    {
        var server = new FakeServer(request =>
            IsRefresh(request) ? FakeServer.Json(NewTokens)
            : request.Headers.Authorization?.Parameter == "new" ? FakeServer.Json("[]")
            : new HttpResponseMessage(HttpStatusCode.Unauthorized));
        var (api, store) = server.SignedIn();

        await Task.WhenAll(api.GetAsync<List<Friend>>("/friends"), api.GetAsync<List<Friend>>("/friends"));

        server.Asked.Count(one => one.Contains("/auth/refresh", StringComparison.Ordinal)).ShouldBe(1);
        store.Session!.RefreshToken.ShouldBe("refresh2");
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task A_refused_refresh_signs_out(HttpStatusCode status)
    {
        var server = new FakeServer(request => new HttpResponseMessage(IsRefresh(request) ? status : HttpStatusCode.Unauthorized));
        var (api, store) = server.SignedIn();
        var wasTold = 0;
        api.SignedOut += () => wasTold++;

        (await Should.ThrowAsync<ApiException>(() => api.GetAsync<List<Friend>>("/friends"))).Status.ShouldBe(401);

        store.Session.ShouldBeNull();
        wasTold.ShouldBe(1);
    }

    [Fact]
    public async Task A_lost_connection_does_not_sign_out()
    {
        var server = new FakeServer(request => IsRefresh(request) ? throw new HttpRequestException("no network") : new HttpResponseMessage(HttpStatusCode.Unauthorized));
        var (api, store) = server.SignedIn();

        (await Should.ThrowAsync<ApiException>(() => api.GetAsync<List<Friend>>("/friends"))).Code.ShouldBe("offline");

        store.Session.ShouldNotBeNull();
    }

    [Fact]
    public async Task A_refused_form_says_what_is_wrong_with_the_field()
    {
        var server = new FakeServer(_ => FakeServer.Json("""{"status":400,"code":"validation","title":"Bad","errors":{"nickname":["At most 12 characters."]}}""", HttpStatusCode.BadRequest));
        var (api, _) = server.SignedIn();

        var error = await Should.ThrowAsync<ApiException>(() => api.PutAsync("/pokemon/1/nickname", new NicknameRequest("a very long one")));

        error.Message.ShouldBe("At most 12 characters");
        error.Code.ShouldBe("validation");
    }

    [Fact]
    public async Task An_answer_that_is_not_json_is_a_problem_of_the_game()
    {
        var server = new FakeServer(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("<html>") });
        var (api, _) = server.SignedIn();

        (await Should.ThrowAsync<ApiException>(() => api.PostAsync("/battles/1/forfeit"))).Message.ShouldBe("The game has a problem on its side");
    }
}
