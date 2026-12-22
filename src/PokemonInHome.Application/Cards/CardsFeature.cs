using PokemonInHome.Application.Cards.GetCard;
using PokemonInHome.Application.Cards.MakeCard;
using PokemonInHome.Application.Pipeline;

namespace PokemonInHome.Application.Cards;

internal static class CardsFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddCommand<MakeCardCommand, CardCodeResponse, MakeCardHandler>();
        services.AddQuery<GetCardQuery, CardResponse, GetCardHandler>();
    }
}
