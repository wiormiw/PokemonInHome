namespace PokemonInHome.Phone;

/// <summary>A picture with sharp pixels: a Pokémon by its name, or something that the engine drew.</summary>
public sealed class Sprite : View
{
    public static readonly BindableProperty NameProperty = BindableProperty.Create(nameof(Name), typeof(string), typeof(Sprite));

    public static readonly BindableProperty IsShadowProperty = BindableProperty.Create(nameof(IsShadow), typeof(bool), typeof(Sprite), false);

    public static readonly BindableProperty DrawingProperty = BindableProperty.Create(nameof(Drawing), typeof(byte[]), typeof(Sprite));

    /// <summary>A small picture, used in place of a name. The old one stays until the new one is ready.</summary>
    public byte[]? Drawing
    {
        get => (byte[]?)GetValue(DrawingProperty);
        set => SetValue(DrawingProperty, value);
    }

    /// <summary>How many pictures are side by side in the drawing. They play one after the other, in one second.</summary>
    public int Frames { get; set; } = 1;

    /// <summary>Only its shape, for one that was seen but not caught.</summary>
    public bool IsShadow
    {
        get => (bool)GetValue(IsShadowProperty);
        set => SetValue(IsShadowProperty, value);
    }

    /// <summary>The name on the server, for example shiny/25.png.</summary>
    public string? Name
    {
        get => (string?)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    public static string Of(int speciesId, bool isShiny, bool isBack = false) => $"{(isBack ? "back/" : "")}{(isShiny ? "shiny/" : "")}{speciesId}.png";
}
