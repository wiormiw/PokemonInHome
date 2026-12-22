using System.Diagnostics;
using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using NpgsqlTypes;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Sightings;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>
/// Imports the uploaded files, one at a time in each instance. One task parses and another one writes to Postgres.
/// The channel between them holds two batches: when the database is slow, the parser waits, so memory stays small.
/// Each batch is one transaction: its rows (COPY), the counts, and the position in the file. A crash loses at most the open batch,
/// and the next run continues at the saved position.
/// </summary>
internal sealed partial class SightingImporter(
    IServiceScopeFactory scopes, SightingFiles files, IOptions<SightingOptions> options, TimeProvider clock, ILogger<SightingImporter> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var isFirst = true;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (isFirst) await RemoveForgottenFilesAsync(stoppingToken);
                isFirst = false;
                foreach (var id in await RunningAsync(stoppingToken)) await ImportWhenFreeAsync(id, stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                // The position is saved, so the next round continues there.
                Failed(logger, exception);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            await Task.Delay(options.Value.PollInterval, clock, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private async Task<List<SightingImportId>> RunningAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<SightingImport>()
            .Where(import => import.State == ImportState.Running).OrderBy(import => import.CreatedAt).Select(import => import.Id)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// A Postgres lock keeps the other instances away from this import. It ends with the connection, so also after a crash.
    /// It only saves work: the row version of the import is what makes a second writer impossible.
    /// </summary>
    private async Task ImportWhenFreeAsync(SightingImportId id, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;
        var key = BitConverter.ToInt64(id.Value.ToByteArray(), 8);
        await db.OpenConnectionAsync(cancellationToken);
        if (!await db.SqlQuery<bool>($"SELECT pg_try_advisory_lock({key}) AS \"Value\"").SingleAsync(cancellationToken)) return;
        try
        {
            await ImportAsync(id, cancellationToken);
        }
        finally
        {
            // The connection goes back to the pool and stays open, so the lock needs an explicit end.
            await db.ExecuteSqlAsync($"SELECT pg_advisory_unlock({key})", CancellationToken.None);
        }
    }

    private async Task ImportAsync(SightingImportId id, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var import = await db.Set<SightingImport>().SingleAsync(one => one.Id == id, cancellationToken);
        // Another instance finished it between the list and the lock.
        if (import.State != ImportState.Running) return;

        var path = files.PathOf(import.Hash);
        if (!File.Exists(path))
        {
            import.LoseFile();
            await db.SaveChangesAsync(cancellationToken);
            FileLost(logger, id);
            return;
        }

        var species = await scope.ServiceProvider.GetRequiredService<SpeciesCatalog>().ListAsync(cancellationToken);
        var parser = new SightingParser(species.Select(one => KeyValuePair.Create(one.Name, (short)one.Id)));
        var started = Stopwatch.GetTimestamp();

        await using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 0, useAsync: true))
        {
            var channel = Channel.CreateBounded<SightingBatch>(new BoundedChannelOptions(2) { SingleReader = true, SingleWriter = true });
            using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var reading = Task.Run(() => SightingReader.ReadAsync(file, import.Position, parser, options.Value.BatchSize, channel.Writer, stop.Token), CancellationToken.None);
            try
            {
                await foreach (var batch in channel.Reader.ReadAllAsync(cancellationToken))
                {
                    using (batch) await SaveAsync(id, batch, cancellationToken);
                }
            }
            finally
            {
                // After a failed save the reader can wait for a free place. It must end before the file closes.
                await stop.CancelAsync();
                await reading;
                while (channel.Reader.TryRead(out var left)) left.Dispose();
            }
        }
        File.Delete(path);
        var seconds = Stopwatch.GetElapsedTime(started).TotalSeconds;
        Imported(logger, id, seconds);
    }

    private async Task SaveAsync(SightingImportId id, SightingBatch batch, CancellationToken cancellationToken)
    {
        // A new DbContext for each batch, so nothing piles up in the change tracker.
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var import = await db.Set<SightingImport>().SingleAsync(one => one.Id == id, cancellationToken);
        var connection = (NpgsqlConnection)db.Database.GetDbConnection();

        await CopyAsync(connection, id, import.Rows, batch.Rows, cancellationToken);
        await CountAsync(db, batch.Rows.Span, cancellationToken);
        import.Advance(batch.End, batch.Rows.Length, batch.Rejected);
        if (batch.IsLast) import.Complete();

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task CopyAsync(
        NpgsqlConnection connection, SightingImportId id, long rowsBefore, ReadOnlyMemory<Sighting> rows, CancellationToken cancellationToken)
    {
        await using var copy = await connection.BeginBinaryImportAsync(
            "COPY sightings (import_id, row, species_id, latitude, longitude, seen_at) FROM STDIN (FORMAT BINARY)", cancellationToken);
        for (var i = 0; i < rows.Length; i++)
        {
            var sighting = rows.Span[i];
            await copy.StartRowAsync(cancellationToken);
            await copy.WriteAsync(id.Value, NpgsqlDbType.Uuid, cancellationToken);
            await copy.WriteAsync(rowsBefore + i + 1, NpgsqlDbType.Bigint, cancellationToken);
            await copy.WriteAsync((int)sighting.SpeciesId, NpgsqlDbType.Integer, cancellationToken);
            await copy.WriteAsync(sighting.Latitude, NpgsqlDbType.Double, cancellationToken);
            await copy.WriteAsync(sighting.Longitude, NpgsqlDbType.Double, cancellationToken);
            await copy.WriteAsync(sighting.SeenAt, NpgsqlDbType.TimestampTz, cancellationToken);
        }
        await copy.CompleteAsync(cancellationToken);
    }

    private static Task<int> CountAsync(AppDbContext db, ReadOnlySpan<Sighting> rows, CancellationToken cancellationToken)
    {
        // Sorted, so two imports lock the counts in the same order and cannot wait for each other.
        SortedDictionary<int, long> counts = [];
        foreach (ref readonly var row in rows) counts[row.SpeciesId] = counts.GetValueOrDefault(row.SpeciesId) + 1;
        return db.Database.ExecuteSqlAsync($"""
            INSERT INTO sighting_counts (species_id, count)
            SELECT * FROM unnest({counts.Keys.ToArray()}, {counts.Values.ToArray()})
            ON CONFLICT (species_id) DO UPDATE SET count = sighting_counts.count + excluded.count
            """, cancellationToken);
    }

    /// <summary>Files of uploads that stopped in the middle, or whose save failed. A day is longer than any upload.</summary>
    private async Task RemoveForgottenFilesAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var waiting = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<SightingImport>()
            .Where(import => import.State == ImportState.Running).Select(import => import.Hash).ToListAsync(cancellationToken);
        var needed = waiting.Select(files.PathOf).ToHashSet();
        foreach (var path in files.OlderThan(clock.GetUtcNow().UtcDateTime.AddDays(-1)).Where(path => !needed.Contains(path))) File.Delete(path);
    }

    [LoggerMessage(EventId = 400, Level = LogLevel.Information, Message = "Import {ImportId} is complete after {Seconds:0.0} s")]
    private static partial void Imported(ILogger logger, SightingImportId importId, double seconds);

    [LoggerMessage(EventId = 401, Level = LogLevel.Error, Message = "The file of import {ImportId} is lost. Upload the same file to continue")]
    private static partial void FileLost(ILogger logger, SightingImportId importId);

    [LoggerMessage(EventId = 402, Level = LogLevel.Error, Message = "An import stopped. It continues at its saved position")]
    private static partial void Failed(ILogger logger, Exception exception);
}
