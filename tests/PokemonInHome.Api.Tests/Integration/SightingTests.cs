using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Sightings;
using PokemonInHome.Infrastructure.Sightings;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class SightingTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Row(string species, int second = 0) => $"{species},35.6586,139.7454,2026-12-22T08:{second / 60 % 60:00}:{second % 60:00}Z";

    private static async Task<HttpResponseMessage> Upload(TestPlayer player, string csv) =>
        await player.Client.PostAsync("/api/sightings/imports", new StringContent(csv, Encoding.UTF8, "text/csv"), Ct);

    private static async Task<Uri> Accepted(TestPlayer player, string csv)
    {
        var response = await Upload(player, csv);
        await response.ShouldBe(HttpStatusCode.Accepted);
        return response.Headers.Location.ShouldNotBeNull();
    }

    private static Task<JsonElement> Finished(TestPlayer player, Uri import, string state = "Completed") => TestHost.EventuallyAsync(
        async () => await (await player.Client.GetAsync(import, Ct)).ShouldBe(HttpStatusCode.OK), one => one.GetProperty("state").GetString() == state);

    private static async Task<JsonElement> Statistics(TestPlayer player) => await (await player.Client.GetAsync("/api/sightings", Ct)).ShouldBe(HttpStatusCode.OK);

    private static JsonElement Of(JsonElement statistics, int species) =>
        statistics.GetProperty("species").EnumerateArray().Single(one => one.GetProperty("speciesId").GetInt32() == species);

    /// <summary>Its own database, so the counts are exact. The batches are small, so one file needs many.</summary>
    private WebApplicationFactory<Program> SmallBatches(Action<IServiceCollection>? change = null) =>
        factory.WithServices(change ?? (_ => { })).WithWebHostBuilder(builder => builder.UseSetting("Sightings:BatchSize", "10"));

    [Fact]
    public async Task An_import_counts_the_good_rows_and_skips_the_bad_ones()
    {
        await using var host = SmallBatches();
        using var player = await host.CreatePlayerAsync();
        var rows = Enumerable.Range(0, 95).Select(i => Row(i < 90 ? "Pidgey" : "nidoran♀", i))
            .Append("Agumon,1,1,2026-12-22T08:00:00Z").Append("Mew,91,0,2026-12-22T08:00:00Z").Append("Mew,0,0,yesterday").Append("Mew")
            .Append(Row("Mew"));

        var import = await Accepted(player, "species,latitude,longitude,seen_at\r\n" + string.Join("\r\n", rows));

        var done = await Finished(player, import);
        (done.GetProperty("rows").GetInt64(), done.GetProperty("rejected").GetInt64(), done.GetProperty("percent").GetInt32()).ShouldBe((96, 4, 100));
        var statistics = await TestHost.EventuallyAsync(() => Statistics(player), one => one.GetProperty("total").GetInt64() == 96);
        (Of(statistics, 16).GetProperty("count").GetInt64(), Of(statistics, 16).GetProperty("rarity").GetString()).ShouldBe((90, "Common"));
        Of(statistics, 29).GetProperty("count").GetInt64().ShouldBe(5);
        (Of(statistics, 150).GetProperty("count").GetInt64(), Of(statistics, 150).GetProperty("rarity").GetString()).ShouldBe((0, "Unseen"));
        (await host.QueryAsync(db => db.Database.SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM sightings").SingleAsync(Ct))).ShouldBe(96);
    }

    [Theory]
    [InlineData(95)]
    // The last batch is empty, so the import continues at the end of the file.
    [InlineData(90)]
    public async Task A_crash_in_the_last_batch_continues_there_and_counts_nothing_two_times(int rows)
    {
        var crash = new CrashOnce();
        await using var host = SmallBatches(services => services.AddSingleton(crash).AddInTransactionHandler<SightingsImported, CrashesAtTheEnd>());
        using var player = await host.CreatePlayerAsync();

        var import = await Accepted(player, string.Concat(Enumerable.Range(0, rows).Select(i => Row("Pidgey", i) + '\n')));

        (await Finished(player, import)).GetProperty("rows").GetInt64().ShouldBe(rows);
        crash.Happened.ShouldBeTrue();
        (await host.QueryAsync(db => db.Database.SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM sightings").SingleAsync(Ct))).ShouldBe(rows);
        (await host.QueryAsync(db => db.Database.SqlQuery<long>($"SELECT sum(count)::bigint AS \"Value\" FROM sighting_counts").SingleAsync(Ct))).ShouldBe(rows);
    }

    [Fact]
    public async Task The_same_file_counts_one_time()
    {
        await using var host = SmallBatches();
        using var player = await host.CreatePlayerAsync();
        var csv = Row("Pikachu");

        var responses = await Task.WhenAll(Upload(player, csv), Upload(player, csv));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.Accepted, HttpStatusCode.Conflict], ignoreOrder: true);
        (await (await Upload(player, csv)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("import.already_imported");
    }

    [Fact]
    public async Task An_import_with_a_lost_file_fails_and_the_same_file_continues_it()
    {
        await using var host = SmallBatches();
        using var player = await host.CreatePlayerAsync();
        var csv = string.Join('\n', Enumerable.Range(0, 30).Select(i => Row("Pidgey", i)));
        // The state after the storage was lost in the middle: 10 rows are in, and there is no file.
        var hash = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(csv)));
        var lost = SightingImport.Start(new(player.Id), csv.Length, hash, fileKey: Guid.NewGuid());
        lost.Advance(10 * (Row("Pidgey").Length + 1), 10, 0);
        await host.QueryAsync(async db => { db.Add(lost); return await db.SaveChangesAsync(Ct); });
        var import = new Uri($"/api/sightings/imports/{lost.Id}", UriKind.Relative);
        await Finished(player, import, "Failed");

        (await Accepted(player, csv)).ShouldBe(import);

        (await Finished(player, import)).GetProperty("rows").GetInt64().ShouldBe(30);
        (await host.QueryAsync(db => db.Database.SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM sightings").SingleAsync(Ct))).ShouldBe(20, "the test did not write the first 10");
    }

    [Fact]
    public async Task Forgotten_files_are_removed_and_needed_ones_stay()
    {
        await using var host = factory.WithWebHostBuilder(builder => builder.UseSetting("S3:Bucket", $"test-{Guid.NewGuid():N}"));
        var files = host.Services.GetRequiredService<SightingFiles>();
        await using var forgotten = await files.ReceiveAsync(new MemoryStream([1]), Ct);
        await using var needed = await files.ReceiveAsync(new MemoryStream([2]), Ct);
        (forgotten.Size, forgotten.Hash).ShouldBe((1, Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData([1]))));

        await files.DeleteForgottenAsync(new HashSet<Guid>(), DateTime.UtcNow.AddDays(-1), Ct);
        (await files.OpenAsync(forgotten.Key, 0, Ct)).ShouldNotBeNull("it is new, so its import can still come");
        await files.DeleteForgottenAsync(new HashSet<Guid> { needed.Key }, DateTime.UtcNow.AddDays(1), Ct);

        (await files.OpenAsync(forgotten.Key, 0, Ct)).ShouldBeNull();
        (await files.OpenAsync(needed.Key, 0, Ct)).ShouldNotBeNull();
    }

    [Fact]
    public async Task Only_an_importer_uploads_and_only_they_see_the_import()
    {
        using var player = await factory.CreatePlayerAsync();
        using var stranger = await factory.CreatePlayerAsync();
        var import = await Accepted(player, Row($"{Guid.NewGuid()}"));
        await (await stranger.Client.GetAsync(import, Ct)).ShouldBe(HttpStatusCode.NotFound);
        await (await Upload(player, "")).ShouldBe(HttpStatusCode.BadRequest);

        await using var closed = factory.WithWebHostBuilder(builder => builder.UseSetting("Sightings:Importers:0", $"{Guid.NewGuid()}"));
        using var nobody = await closed.CreatePlayerAsync();
        (await (await Upload(nobody, Row("Pikachu"))).ShouldBe(HttpStatusCode.Forbidden)).Code().ShouldBe("forbidden");
    }

    [Fact]
    public async Task The_uploader_hears_when_it_is_done()
    {
        await using var host = factory.OnKestrel();
        using var player = await factory.CreatePlayerAsync();
        await using var device = await HubProbe.ConnectAsync(host, player);

        var import = await Accepted(player, Row($"{Guid.NewGuid()}"));

        await device.WaitFor($"SightingsImported {import.ToString().Split('/')[^1]}");
    }

    private sealed class CrashOnce
    {
        public bool Happened { get; set; }
    }

    private sealed class CrashesAtTheEnd(CrashOnce crash) : IInTransactionHandler<SightingsImported>
    {
        public Task Handle(SightingsImported domainEvent, CancellationToken cancellationToken)
        {
            if (crash.Happened) return Task.CompletedTask;
            crash.Happened = true;
            throw new InvalidOperationException("Crashed one time by the test.");
        }
    }
}
