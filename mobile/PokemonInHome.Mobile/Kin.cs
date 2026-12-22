using CommunityToolkit.Mvvm.ComponentModel;

namespace PokemonInHome.Phone;

/// <summary>One Pokémon in a grid.</summary>
public sealed partial class Kin(Owned one, string name) : ObservableObject
{
    public Owned One { get; } = one;

    public string Name { get; } = name;

    public string Picture { get; } = Sprite.Of(one.SpeciesId, one.IsShiny);

    public string About { get; } = $"{(one.IsShiny ? "Shiny, level" : "Level")} {one.Level}";

    /// <summary>The place in a team, from 1. 0 is not chosen.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsChosen))]
    public partial int Place { get; set; }

    public bool IsChosen => Place > 0;
}
