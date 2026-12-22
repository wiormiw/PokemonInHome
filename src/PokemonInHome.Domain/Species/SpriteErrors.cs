using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Species;

/// <summary>All refusals about pictures, in one place. The codes are public API: do not change them.</summary>
public static class SpriteErrors
{
    public static NotFoundError NotFound => new("sprite.not_found", "There is no such picture.");
}
