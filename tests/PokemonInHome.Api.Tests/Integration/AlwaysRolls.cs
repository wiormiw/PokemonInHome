namespace PokemonInHome.Api.Tests.Integration;

/// <summary>Dice with one result. 0 always catches. 0.99 always misses, and the Pokémon stays.</summary>
internal sealed class AlwaysRolls(double value) : Random
{
    public override double NextDouble() => value;

    public override int Next(int maxValue) => 0;

    public override int Next(int minValue, int maxValue) => minValue;
}
