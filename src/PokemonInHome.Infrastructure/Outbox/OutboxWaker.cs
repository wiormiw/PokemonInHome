using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace PokemonInHome.Infrastructure.Outbox;

/// <summary>Sends the signal when a transaction with new messages is committed. Before the commit the processor cannot see them.</summary>
internal sealed class OutboxWaker(OutboxSignal signal) : DbTransactionInterceptor
{
    public override Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        // The processor also commits, but its messages are sent or have a failed attempt. Without this check it would wake itself forever.
        if (eventData.Context?.ChangeTracker.Entries<OutboxMessage>().Any(entry => entry.Entity is { ProcessedAt: null, Attempts: 0 }) == true) signal.Send();
        return Task.CompletedTask;
    }
}
