using System.Diagnostics;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Sprites;
using PokemonInHome.Domain.Species;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Storage;

/// <summary>
/// Fetches all pictures that the storage does not have yet, one time after the start. What is there stays, also pictures of our own.
/// It keeps no position: the storage itself says what is missing, so it can stop at any moment and continue later.
/// </summary>
internal sealed partial class SpriteDownloader(IServiceScopeFactory scopes, IAmazonS3 s3, IOptions<S3Options> options, TimeProvider clock, ILogger<SpriteDownloader> logger)
    : BackgroundService
{
    /// <summary>A few at a time, to be polite to the source.</summary>
    private const int AtOnce = 4;
    private static readonly TimeSpan Pause = TimeSpan.FromMinutes(10);

    /// <summary>The pictures that players see first come first.</summary>
    private static readonly string[] Kinds =
        ["animated/{0}.gif", "{0}.png", "animated/back/{0}.gif", "back/{0}.png", "animated/shiny/{0}.gif", "shiny/{0}.png", "animated/back/shiny/{0}.gif", "back/shiny/{0}.png"];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (options.Value.DownloadSprites && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DownloadAsync(stoppingToken);
                return;
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                // The source is down or says that it is too much. More requests now would not help.
                Failed(logger, exception);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            await Task.Delay(Pause, clock, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private async Task DownloadAsync(CancellationToken cancellationToken)
    {
        // A parent that nobody records. Without it, each of the thousands of calls is a trace of its own and hides the real ones.
        using var quiet = new Activity("sprites").Start();
        HashSet<string> saved = [];
        await foreach (var one in s3.Paginators.ListObjectsV2(new ListObjectsV2Request { BucketName = options.Value.Bucket, Prefix = "sprites/" }).S3Objects.WithCancellation(cancellationToken))
            saved.Add(one.Key);

        await using var scope = scopes.CreateAsyncScope();
        var species = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<PokemonSpecies>()
            .OrderBy(one => one.Id).Select(one => one.Id).ToListAsync(cancellationToken);
        string[] missing = [.. Kinds.SelectMany(kind => species.Select(id => kind.Replace("{0}", $"{id.Value}", StringComparison.Ordinal))).Where(name => !saved.Contains($"sprites/{name}"))];
        if (missing.Length == 0) return;

        Started(logger, missing.Length);
        var files = scope.ServiceProvider.GetRequiredService<ISpriteFiles>();
        var unknown = 0;
        await Parallel.ForEachAsync(missing, new ParallelOptions { MaxDegreeOfParallelism = AtOnce, CancellationToken = cancellationToken }, async (name, cancellation) =>
        {
            // Reading it saves it.
            if (await files.ReadAsync(name, cancellation) is null) Interlocked.Increment(ref unknown);
        });
        Done(logger, missing.Length - unknown, unknown);
    }

    [LoggerMessage(EventId = 520, Level = LogLevel.Information, Message = "{Count} pictures are missing in the storage. The download starts")]
    private static partial void Started(ILogger logger, int count);

    [LoggerMessage(EventId = 521, Level = LogLevel.Information, Message = "Downloaded {Count} pictures. The source does not have {Unknown} others")]
    private static partial void Done(ILogger logger, int count, int unknown);

    [LoggerMessage(EventId = 522, Level = LogLevel.Warning, Message = "The download of the pictures stopped. It continues in 10 minutes")]
    private static partial void Failed(ILogger logger, Exception exception);
}
