using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Events;
using PokemonInHome.Infrastructure.Jobs;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Outbox;

/// <summary>
/// Sends the stored domain events to their handlers, in the order they occurred, at least once.
/// Each round claims a batch with <c>FOR UPDATE SKIP LOCKED</c>, so many replicas can run it without sending a message two times
/// at the same time (tip 17.05). A crash after a handler ran but before the commit sends that message again later,
/// so handlers must be idempotent (tip 17.06).
/// </summary>
internal sealed partial class OutboxProcessor(
    IServiceScopeFactory scopes,
    IOptions<OutboxOptions> options,
    TimeProvider clock,
    OutboxSignal signal,
    ILogger<OutboxProcessor> logger) : Job(clock, logger)
{
    /// <summary>ServiceDefaults exports it.</summary>
    private static readonly ActivitySource Traces = new("PokemonInHome.Outbox");

    protected override async Task<TimeSpan?> RunAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (await ProcessBatch(settings, cancellationToken) < settings.BatchSize) await signal.WaitAsync(settings.PollInterval, Clock, cancellationToken);
        return TimeSpan.Zero;
    }

    /// <returns>The number of messages that the batch claimed.</returns>
    internal async Task<int> ProcessBatch(OutboxOptions settings, CancellationToken cancellationToken)
    {
        // One scope for each batch: a new DbContext, so tracked rows do not pile up (tip 17.01).
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var serializer = scope.ServiceProvider.GetRequiredService<OutboxSerializer>();
        var dispatcher = scope.ServiceProvider.GetRequiredService<OutboxDispatcher>();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var batch = await db.OutboxMessages
            .FromSql($"""
                SELECT * FROM outbox_messages
                WHERE processed_at IS NULL AND attempts < {settings.MaxAttempts} AND (next_attempt_at IS NULL OR next_attempt_at <= {Clock.GetUtcNow()})
                ORDER BY occurred_at, id
                LIMIT {settings.BatchSize}
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);

        foreach (var message in batch)
        {
            // A new trace that links to the request: the request ended already, and a retry can run much later.
            using var activity = Traces.StartActivity($"outbox {message.Type}", ActivityKind.Consumer, parentContext: default,
                links: ActivityContext.TryParse(message.TraceParent, null, out var request) ? [new ActivityLink(request)] : null);
            try
            {
                if (serializer.Deserialize(message.Type, message.Payload) is not { } domainEvent)
                {
                    // An older replica during a rolling deploy can see an event type of the newer version.
                    message.MarkFailed($"This version of the app does not know the event type '{message.Type}'.", Clock.GetUtcNow());
                    UnknownEvent(Logger, message.Id, message.Type, message.Attempts);
                    continue;
                }
                await dispatcher.Dispatch(domainEvent, cancellationToken);
                message.MarkProcessed(Clock.GetUtcNow());
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                activity?.SetStatus(ActivityStatusCode.Error, exception.Message);
                message.MarkFailed(exception.Message, Clock.GetUtcNow());
                if (message.Attempts >= settings.MaxAttempts) DeadLettered(Logger, exception, message.Id, message.Type, message.Attempts);
                else MessageFailed(Logger, exception, message.Id, message.Type, message.Attempts);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return batch.Count;
    }

    [LoggerMessage(EventId = 301, Level = LogLevel.Warning, Message = "Outbox message {MessageId} ({Type}) failed, attempt {Attempts}")]
    private static partial void MessageFailed(ILogger logger, Exception exception, Guid messageId, string type, int attempts);

    [LoggerMessage(EventId = 303, Level = LogLevel.Warning, Message = "Outbox message {MessageId} has the unknown type {Type}, attempt {Attempts}")]
    private static partial void UnknownEvent(ILogger logger, Guid messageId, string type, int attempts);

    [LoggerMessage(EventId = 302, Level = LogLevel.Error, Message = "Outbox message {MessageId} ({Type}) is a dead letter after {Attempts} attempts")]
    private static partial void DeadLettered(ILogger logger, Exception exception, Guid messageId, string type, int attempts);
}
