namespace PokemonInHome.Mobile;

/// <summary>What there is to choose, and what the trainer wears now: the number of the choice for each part.</summary>
public sealed record Wardrobe(Dictionary<string, int> Look, IReadOnlyList<WardrobeRow> Rows);
