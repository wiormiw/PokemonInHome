namespace PokemonInHome.Mobile;

/// <summary>On a phone this is the encrypted storage of the system.</summary>
public interface ISessionStore
{
    Task<Session?> ReadAsync();

    /// <summary>Null forgets it.</summary>
    Task WriteAsync(Session? session);
}
