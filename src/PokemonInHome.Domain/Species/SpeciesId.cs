namespace PokemonInHome.Domain.Species;

/// <summary>The National Pokédex number.</summary>
public readonly record struct SpeciesId(int Value)
{
    public override string ToString() => $"{Value}";
}
