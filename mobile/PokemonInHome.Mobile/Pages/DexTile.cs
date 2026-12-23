using System.Windows.Input;

namespace PokemonInHome.Phone.Pages;

/// <summary>Caught ones have a picture and a name, seen ones a shape, and the others only their number.</summary>
public sealed record DexTile(string Name, string Number, string? Picture, bool IsShadow, bool HasShiny, ICommand Command)
{
    public bool IsUnknown => Picture is null;

    /// <summary>The command is always a new one, and nobody sees it.</summary>
    public bool Equals(DexTile? other) => other is not null && (Name, Number, Picture, IsShadow, HasShiny) == (other.Name, other.Number, other.Picture, other.IsShadow, other.HasShiny);

    public override int GetHashCode() => Number.GetHashCode(StringComparison.Ordinal);
}
