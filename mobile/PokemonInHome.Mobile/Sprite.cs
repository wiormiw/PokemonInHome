namespace PokemonInHome.Phone;

/// <summary>The picture of a Pokémon, with sharp pixels.</summary>
public sealed class Sprite : View
{
    public static readonly BindableProperty NameProperty = BindableProperty.Create(nameof(Name), typeof(string), typeof(Sprite));

    public static readonly BindableProperty IsShadowProperty = BindableProperty.Create(nameof(IsShadow), typeof(bool), typeof(Sprite), false);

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
