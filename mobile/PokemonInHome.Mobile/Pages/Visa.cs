using System.Windows.Input;

namespace PokemonInHome.Phone.Pages;

/// <summary>One region in the passport. The stamp of a fresh one falls on the page.</summary>
public sealed record Visa(string Region, string Text, bool IsOpen, string Stamp, string? GoText, ICommand Command, bool IsFresh)
{
    public bool CanGo => GoText is not null;

    /// <summary>Each region has its own ink, and nobody stamps straight.</summary>
    public Color Ink => Color.FromArgb(Region switch { "Johto" => "#8f5414", "Hoenn" => "#1a6b60", _ => "#a33b2c" });

    public double Turn => Region switch { "Johto" => 5, "Hoenn" => -3, _ => -7 };
}
