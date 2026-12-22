namespace PokemonInHome.Application.Sprites;

/// <summary>The pictures of the Pokémon.</summary>
public interface ISpriteFiles
{
    /// <summary>The bytes of the picture, or null when there is none with this name.</summary>
    Task<byte[]?> ReadAsync(string name, CancellationToken cancellationToken);
}
