namespace PokemonInHome.Phone;

/// <summary>A small Pokémon beside words. One that is out of the battle is pale.</summary>
public sealed record Shown(string Picture, string Name = "", string About = "", bool IsOut = false)
{
    public double Opacity => IsOut ? .35 : 1;
}
