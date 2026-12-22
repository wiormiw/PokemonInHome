using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Encounters;

public static class PlaceLevels
{
    /// <summary>The lowest and the highest level in a place. A walk near the town is easy, and deep water is not.</summary>
    public static (int Min, int Max) Of(Place place) => place switch
    {
        Place.Meadow or Place.Town => (2, 20),
        Place.Forest or Place.Shore => (5, 25),
        Place.Mountain => (10, 35),
        Place.Cave => (15, 40),
        Place.Sea => (25, 50),
        _ => throw new ArgumentOutOfRangeException(nameof(place), place, null),
    };
}
