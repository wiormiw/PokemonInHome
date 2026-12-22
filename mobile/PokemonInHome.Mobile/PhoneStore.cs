using System.Text.Json;

namespace PokemonInHome.Phone;

/// <summary>The encrypted storage of the phone.</summary>
internal sealed class PhoneStore : ISessionStore
{
    private const string Key = "session";

    public async Task<Session?> ReadAsync()
    {
        try
        {
            return await SecureStorage.GetAsync(Key) is { } text ? JsonSerializer.Deserialize(text, GameJson.Default.Session) : null;
        }
        catch (Exception error) when (error is JsonException or Java.Lang.Exception)
        {
            // The key of the phone changed, so nobody can read it any more. Sign in again.
            SecureStorage.Remove(Key);
            return null;
        }
    }

    public Task WriteAsync(Session? session)
    {
        if (session is not null) return SecureStorage.SetAsync(Key, JsonSerializer.Serialize(session, GameJson.Default.Session));
        SecureStorage.Remove(Key);
        return Task.CompletedTask;
    }
}
