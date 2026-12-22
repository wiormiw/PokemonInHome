using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Tests.Pokedex;

public sealed class PokedexEntryTests
{
    [Fact]
    public void Catching_again_keeps_the_first_date()
    {
        var first = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);
        var entry = PokedexEntry.See(PlayerId.New(), new SpeciesId(25), first);
        entry.CaughtAt.ShouldBeNull();

        entry.MarkCaught(first.AddMinutes(1));
        entry.MarkCaught(first.AddMinutes(2));

        entry.SeenAt.ShouldBe(first);
        entry.CaughtAt.ShouldBe(first.AddMinutes(1));
    }
}
