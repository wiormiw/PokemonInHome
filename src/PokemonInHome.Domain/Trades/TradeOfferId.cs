namespace PokemonInHome.Domain.Trades;

public readonly record struct TradeOfferId(Guid Value)
{
    public static TradeOfferId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
