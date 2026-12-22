using Microsoft.AspNetCore.Hosting;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The API serves the built web client, so both have one origin.</summary>
public sealed class ClientTests(ApiFactory factory) : IDisposable
{
    private const string Page = "<!doctype html><title>the game</title>";

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("client");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => _root.Delete(recursive: true);

    private HttpClient Browser()
    {
        var assets = _root.CreateSubdirectory("_app/immutable");
        File.WriteAllText(Path.Combine(_root.FullName, "index.html"), Page);
        File.WriteAllText(Path.Combine(assets.FullName, "start.js"), "go()");
        return factory.WithWebHostBuilder(host => host.UseSetting(WebHostDefaults.WebRootKey, _root.FullName)).CreateClient();
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/card/ABCDE23456")]
    public async Task Each_page_opens_without_an_account(string path)
    {
        using var browser = Browser();

        var response = await browser.GetAsync(path, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(Ct)).ShouldBe(Page);
        // The page names the files of this version, so an old copy would ask for files that are gone.
        response.Headers.CacheControl!.NoCache.ShouldBeTrue();
    }

    [Fact]
    public async Task Files_with_a_hash_in_the_name_stay_in_the_browser()
    {
        using var browser = Browser();

        var response = await browser.GetAsync("/_app/immutable/start.js", Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.CacheControl!.ToString().ShouldBe("public, max-age=31536000, immutable");
        (await browser.GetAsync("/_app/immutable/old.js", Ct)).StatusCode.ShouldNotBe(HttpStatusCode.OK, "a page is not a script");
    }

    [Theory]
    [InlineData("/api/nothing")]
    [InlineData("/hubs/nothing")]
    public async Task A_wrong_api_path_is_a_problem_and_not_a_page(string path)
    {
        using var browser = Browser();

        var response = await browser.GetAsync(path, Ct);

        (await response.ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("not_found");
    }
}
