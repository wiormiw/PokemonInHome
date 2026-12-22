namespace PokemonInHome.Domain.Encounters;

public readonly record struct EncounterId(Guid Value)
{
    public static EncounterId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
