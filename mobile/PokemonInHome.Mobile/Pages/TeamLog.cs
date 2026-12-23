namespace PokemonInHome.Phone.Pages;

/// <summary>One side of a finished battle.</summary>
public sealed record TeamLog(string Head, IReadOnlyList<Shown> Team);
