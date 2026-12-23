namespace PokemonInHome.Mobile;

/// <summary>One thing at a time on a screen. What the player asks waits for a read, and a second tap does nothing.</summary>
public sealed class Turns
{
    private Task<bool>? _reading;
    private bool _isTaken;

    public Task<bool> ReadAsync(Func<Task<bool>> read) => _isTaken ? Task.FromResult(false) : _reading = TakeAsync(read);

    public async Task<bool> AskAsync(Func<Task<bool>> ask)
    {
        while (_isTaken && _reading is { IsCompleted: false } reading) await reading.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext);
        return !_isTaken && await TakeAsync(ask);
    }

    private async Task<bool> TakeAsync(Func<Task<bool>> what)
    {
        _isTaken = true;
        try
        {
            return await what();
        }
        finally
        {
            _isTaken = false;
        }
    }
}
