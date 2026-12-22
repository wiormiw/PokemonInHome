namespace PokemonInHome.Domain.Encounters;

/// <summary>The individual values of one Pokémon, 0-31 for each stat. They make two Pokémon of one species different.</summary>
public sealed record Ivs(int Hp, int Attack, int Defense, int SpecialAttack, int SpecialDefense, int Speed)
{
    public static Ivs Roll(Random random)
    {
        return new Ivs(Next(), Next(), Next(), Next(), Next(), Next());

        int Next() => random.Next(EncounterRules.MaxIv + 1);
    }
}
