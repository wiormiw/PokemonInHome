namespace PokemonInHome.Domain.Species;

/// <summary>One of the 151 species of Generation 1. Reference data: it comes with the migrations, and the game never changes it.</summary>
public sealed class PokemonSpecies(
    SpeciesId id, string name, PokemonType type1, PokemonType? type2,
    int hp, int attack, int defense, int specialAttack, int specialDefense, int speed, int captureRate)
{
    public SpeciesId Id { get; private init; } = id;

    public string Name { get; private init; } = name;

    public PokemonType Type1 { get; private init; } = type1;

    public PokemonType? Type2 { get; private init; } = type2;

    public int Hp { get; private init; } = hp;

    public int Attack { get; private init; } = attack;

    public int Defense { get; private init; } = defense;

    public int SpecialAttack { get; private init; } = specialAttack;

    public int SpecialDefense { get; private init; } = specialDefense;

    public int Speed { get; private init; } = speed;

    /// <summary>3 (rare, hard to catch) to 255 (common, easy to catch).</summary>
    public int CaptureRate { get; private init; } = captureRate;
}
