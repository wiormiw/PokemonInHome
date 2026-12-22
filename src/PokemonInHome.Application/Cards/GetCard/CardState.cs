namespace PokemonInHome.Application.Cards.GetCard;

public enum CardState
{
    /// <summary>It is still with the trainer who caught it.</summary>
    WithTrainer,
    /// <summary>After a gift or a trade. The new trainer did not ask to be public, so the card has no name for them.</summary>
    WithSomebodyElse,
    /// <summary>It was released.</summary>
    Free,
}
