namespace PokemonInHome.Domain.Feed;

public enum FeedKind
{
    /// <summary>The trainer gave SpeciesId and got OtherSpeciesId.</summary>
    Trade,
    /// <summary>The trainer gave SpeciesId to the other one.</summary>
    Gift,
    /// <summary>The trainer won against the other one.</summary>
    BattleWon,
    BattleDrawn,
    LegendCaught,
    /// <summary>A common species in its rare colors. A shiny legend is LegendCaught with IsShiny.</summary>
    ShinyCaught,
    RegionOpened,
}
