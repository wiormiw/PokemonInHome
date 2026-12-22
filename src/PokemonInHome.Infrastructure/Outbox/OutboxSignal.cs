using System.Threading.Channels;

namespace PokemonInHome.Infrastructure.Outbox;

/// <summary>
/// Wakes the outbox processor of this instance after a commit, so a message does not wait for the next poll.
/// It is only a hint: the messages are in Postgres, and the poll finds them when the signal is lost or came from a different instance.
/// </summary>
internal sealed class OutboxSignal
{
    // One waiting signal is enough: the processor then reads all new messages.
    private readonly Channel<bool> _signals = Channel.CreateBounded<bool>(new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });
    private Task<bool>? _waiting;

    public void Send() => _signals.Writer.TryWrite(true);

    /// <summary>Ends after a signal or after the time. Only the processor calls it, one call at a time.</summary>
    public async Task WaitAsync(TimeSpan time, TimeProvider clock, CancellationToken cancellationToken)
    {
        // Keep the wait of the last call, or each quiet poll leaves one more behind.
        _waiting ??= _signals.Reader.WaitToReadAsync(CancellationToken.None).AsTask();
        await Task.WhenAny(_waiting, Task.Delay(time, clock, cancellationToken));
        if (!_waiting.IsCompleted) return;
        _signals.Reader.TryRead(out _);
        _waiting = null;
    }
}
