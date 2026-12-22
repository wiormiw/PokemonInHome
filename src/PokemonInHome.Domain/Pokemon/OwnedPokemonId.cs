namespace PokemonInHome.Domain.Pokemon;

public readonly record struct OwnedPokemonId(Guid Value)
{
    public static OwnedPokemonId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
