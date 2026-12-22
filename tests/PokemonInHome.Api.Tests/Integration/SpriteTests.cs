using System.Collections.Concurrent;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.EntityFrameworkCore;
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

    [Fact]
    public async Task The_download_job_fetches_every_missing_picture_and_continues_after_a_refusal()
    {
        factory.CreateApiClient().Dispose();
        const string bucket = "all-sprites";
        var s3 = factory.Services.GetRequiredService<IAmazonS3>();
        await s3.PutBucketAsync(bucket, Ct);
        await s3.PutObjectAsync(new PutObjectRequest { BucketName = bucket, Key = "sprites/25.png", ContentBody = "our own picture" }, Ct);
        var source = new Source { Refuses = 1, Lacks = "shiny/26.png" };
        await using var small = factory.WithServices(services => { source.Replace(services); services.AddSingleton<TimeProvider>(new HastyClock()); });
        // All 386 species take a minute.
        await small.QueryAsync(db => db.Database.ExecuteSqlAsync($"DELETE FROM species WHERE id > 26", Ct));
        await using var host = small.WithWebHostBuilder(builder => builder.UseSetting("S3:Bucket", bucket).UseSetting("S3:DownloadSprites", "true"));
        using var visitor = host.CreateClient(ApiFactory.HttpsClient);

        // 26 species, 8 pictures each, without the one that the source lacks.
        var saved = await TestHost.EventuallyAsync(SavedAsync, keys => keys.Count >= (26 * 8) - 1);

        saved.Count.ShouldBe((26 * 8) - 1);
        saved.ShouldContain("sprites/animated/back/shiny/26.gif");
        source.Asked.ShouldNotContain("25.png", "it was there already");
        // A refusal also ends the three others that are on their way. They come again.
        source.Given.Count.ShouldBeLessThanOrEqualTo((26 * 8) - 1 + 3);
        (await visitor.GetStringAsync("/api/sprites/25.png", Ct)).ShouldBe("our own picture");

        async Task<List<string>> SavedAsync()
        {
            List<string> keys = [];
            await foreach (var one in s3.Paginators.ListObjectsV2(new ListObjectsV2Request { BucketName = bucket }).S3Objects.WithCancellation(Ct)) keys.Add(one.Key);
            return keys;
        }
    }

    /// <summary>The real clock, but nobody waits for minutes.</summary>
    private sealed class HastyClock : TimeProvider
    {
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) =>
            base.CreateTimer(callback, state, dueTime == TimeSpan.FromMinutes(10) ? TimeSpan.FromMilliseconds(50) : dueTime, period);
    }

    private sealed class Source : HttpMessageHandler
    {
        private const string Folder = "/generation-v/black-white/";

        public ConcurrentQueue<string> Asked { get; } = [];

        public ConcurrentQueue<string> Given { get; } = [];

        public HttpStatusCode Answer { get; init; } = HttpStatusCode.OK;

        /// <summary>So many first requests get a refusal that a retry does not help.</summary>
        public int Refuses { get; init; }

        public string? Lacks { get; init; }

        public void Replace(IServiceCollection services) => services.AddHttpClient("ISpriteFiles").ConfigurePrimaryHttpMessageHandler(() => this);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            var name = path[(path.IndexOf(Folder, StringComparison.Ordinal) + Folder.Length)..];
            Asked.Enqueue(name);
            if (Asked.Count <= Refuses) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden));
            if (name == Lacks) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            Given.Enqueue(name);
            return Task.FromResult(new HttpResponseMessage(Answer) { Content = new StringContent($"picture of {name}") });
        }
    }
}
