namespace PokemonInHome.Mobile.Tests;

public sealed class TurnsTests
{
    private readonly Turns _turns = new();
    private readonly TaskCompletionSource _slow = new();
    private int _done;

    [Fact]
    public async Task What_the_player_asks_waits_until_the_screen_has_read()
    {
        var read = _turns.ReadAsync(SlowAsync);
        var ask = _turns.AskAsync(DoAsync);
        _done.ShouldBe(0);

        _slow.SetResult();

        (await read).ShouldBeTrue();
        (await ask).ShouldBeTrue();
        _done.ShouldBe(1);
    }

    [Fact]
    public async Task A_second_tap_does_nothing()
    {
        var first = _turns.AskAsync(SlowAsync);
        (await _turns.AskAsync(DoAsync)).ShouldBeFalse();
        (await _turns.ReadAsync(DoAsync)).ShouldBeFalse();
        _slow.SetResult();

        (await first).ShouldBeTrue();
        _done.ShouldBe(0);
        (await _turns.AskAsync(DoAsync)).ShouldBeTrue();
    }

    private async Task<bool> SlowAsync()
    {
        await _slow.Task;
        return true;
    }

    private Task<bool> DoAsync()
    {
        _done++;
        return Task.FromResult(true);
    }
}
