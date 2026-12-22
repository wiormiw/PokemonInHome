namespace PokemonInHome.Api.Tests.Integration;

/// <summary>A player who registered and signed in through the real endpoints. <see cref="Client"/> has the session cookie.</summary>
public sealed record TestPlayer(Guid Id, string TrainerName, string Email, HttpClient Client) : IDisposable
{
    public const string Password = "correct horse battery";

    public void Dispose() => Client.Dispose();
}
