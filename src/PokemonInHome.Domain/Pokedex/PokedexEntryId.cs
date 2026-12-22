namespace PokemonInHome.Domain.Pokedex;

public readonly record struct PokedexEntryId(Guid Value)
{
    public static PokedexEntryId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
