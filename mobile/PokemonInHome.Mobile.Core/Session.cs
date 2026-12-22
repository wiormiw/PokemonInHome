namespace PokemonInHome.Mobile;

/// <summary>Who is signed in, and where.</summary>
public sealed record Session(string Server, string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);
