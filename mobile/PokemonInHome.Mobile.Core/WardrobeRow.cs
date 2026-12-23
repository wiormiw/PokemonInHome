namespace PokemonInHome.Mobile;

/// <summary>One part of a look. It has colors, or clothes that the trainer tries on.</summary>
public sealed record WardrobeRow(string Part, string Title, IReadOnlyList<string> Names, IReadOnlyList<string>? Colors = null);
