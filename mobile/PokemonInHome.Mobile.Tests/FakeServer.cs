using System.Text;

namespace PokemonInHome.Mobile.Tests;

/// <summary>Answers what the test says, and remembers what the app asked.</summary>
internal sealed class FakeServer(Func<HttpRequestMessage, HttpResponseMessage> answer) : HttpMessageHandler
{
    public List<string> Asked { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        lock (Asked) Asked.Add($"{request.Method} {request.RequestUri!.PathAndQuery} {request.Headers.Authorization?.Parameter}".Trim());
        await Task.Yield();
        return answer(request);
    }

    public static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    public static HttpResponseMessage Problem(HttpStatusCode status, string code) => Json($$"""{"status":{{(int)status}},"code":"{{code}}","detail":"No."}""", status);

    public (ApiClient Api, MemoryStore Store) SignedIn(string token = "old")
    {
        var store = new MemoryStore { Session = new Session("https://game.test", token, "refresh", DateTimeOffset.UtcNow.AddMinutes(10)) };
        return (new ApiClient(new HttpClient(this), store), store);
    }
}
