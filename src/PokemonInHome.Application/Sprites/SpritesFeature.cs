using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Sprites.GetSprite;

namespace PokemonInHome.Application.Sprites;

internal static class SpritesFeature
{
    public static void AddServices(IServiceCollection services) => services.AddQuery<GetSpriteQuery, byte[], GetSpriteHandler>();
}
