using System.Windows.Input;

namespace PokemonInHome.Phone.Pages;

/// <summary>Caught ones have a picture and a name, seen ones a shape, and the others only their number.</summary>
public sealed record DexTile(string Name, string Number, string? Picture, bool IsShadow, bool HasShiny, ICommand Command)
{
    public bool IsUnknown => Picture is null;
}
