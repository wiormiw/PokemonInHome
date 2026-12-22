using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The pictures come from our own storage. A stub is the source on the internet, and the storage is real.</summary>
public sealed class SpriteTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_picture_comes_from_the_source_one_time_and_then_from_the_storage()
    {
        var source = new Source();
        await using var host = factory.WithServices(source.Replace);
        using var visitor = host.CreateClient(ApiFactory.HttpsClient);

        var first = await visitor.GetAsync("/api/sprites/animated/back/shiny/25.gif", Ct);
        var second = await visitor.GetAsync("/api/sprites/animated/back/shiny/25.gif", Ct);

        foreach (var answer in (HttpResponseMessage[])[first, second])
        {
            answer.StatusCode.ShouldBe(HttpStatusCode.OK, "the sign-in page shows pictures too");
            answer.Content.Headers.ContentType!.MediaType.ShouldBe("image/gif");
            answer.Headers.CacheControl!.ToString().ShouldBe("public, max-age=2592000");
            (await answer.Content.ReadAsStringAsync(Ct)).ShouldBe("picture of animated/back/shiny/25.gif");
        }
        source.Asked.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task A_picture_that_the_source_does_not_have_is_not_found()
    {
        var source = new Source { Answer = HttpStatusCode.NotFound };
        await using var host = factory.WithServices(source.Replace);
        using var visitor = host.CreateClient(ApiFactory.HttpsClient);

        var answer = await visitor.GetAsync("/api/sprites/26.png", Ct);

        (await answer.ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("sprite.not_found");
        answer.Headers.CacheControl?.MaxAge.ShouldBeNull("the picture can come later");
    }

    [Fact]
    public async Task Any_other_name_never_reaches_the_storage_or_the_source()
    {
        var source = new Source();
        await using var host = factory.WithServices(source.Replace);
        using var visitor = host.CreateClient(ApiFactory.HttpsClient);

        foreach (var name in (string[])["650.png", "0.png", "25.gif", "animated/25.png", "shiny/back/25.png", "..%2F..%2Fsightings%2F25.png", "25.png%0A"])
            (await visitor.GetAsync($"/api/sprites/{name}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound, name);

        source.Asked.ShouldBeEmpty();
    }

    private sealed class Source : HttpMessageHandler
    {
        private const string Folder = "/generation-v/black-white/";

        public ConcurrentQueue<string> Asked { get; } = [];

        public HttpStatusCode Answer { get; init; } = HttpStatusCode.OK;

        public void Replace(IServiceCollection services) => services.AddHttpClient("ISpriteFiles").ConfigurePrimaryHttpMessageHandler(() => this);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            var name = path[(path.IndexOf(Folder, StringComparison.Ordinal) + Folder.Length)..];
            Asked.Enqueue(name);
            return Task.FromResult(new HttpResponseMessage(Answer) { Content = new StringContent($"picture of {name}") });
        }
    }
}
