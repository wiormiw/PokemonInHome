namespace PokemonInHome.Application.Sightings;

/// <summary>A complete upload. Dispose deletes it, unless <see cref="Keep"/> was called.</summary>
public interface IReceivedFile : IAsyncDisposable
{
    /// <summary>The name of the file in the storage.</summary>
    Guid Key { get; }

    long Size { get; }

    /// <summary>The SHA-256 of the content.</summary>
    string Hash { get; }

    /// <summary>An import has it now.</summary>
    void Keep();
}
