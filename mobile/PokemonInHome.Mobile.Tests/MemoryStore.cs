namespace PokemonInHome.Mobile.Tests;

internal sealed class MemoryStore : ISessionStore
{
    public Session? Session { get; set; }

    public Task<Session?> ReadAsync() => Task.FromResult(Session);

    public Task WriteAsync(Session? session)
    {
        Session = session;
        return Task.CompletedTask;
    }
}
