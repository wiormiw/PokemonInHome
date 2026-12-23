using CommunityToolkit.Mvvm.ComponentModel;

namespace PokemonInHome.Phone.Pages;

/// <summary>One choice of the wardrobe: a color, or clothes on the trainer.</summary>
public sealed partial class LookTile(int at, string name, string? color) : ObservableObject
{
    public int At { get; } = at;

    public string Name { get; } = name;

    public Color Paint { get; } = color is null ? Colors.Transparent : Color.FromArgb(color);

    public bool IsColor { get; } = color is not null;

    [ObservableProperty]
    public partial byte[]? Drawing { get; set; }
}
