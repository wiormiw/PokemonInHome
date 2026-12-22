namespace PokemonInHome.Application.Sightings;

/// <summary>A complete upload. Dispose deletes it, unless <see cref="Keep"/> was called.</summary>
public interface IReceivedFile : IDisposable
{
    long Size { get; }

    /// <summary>The SHA-256 of the content.</summary>
    string Hash { get; }

    /// <summary>Gives it to the import with this hash.</summary>
    void Keep();
}
