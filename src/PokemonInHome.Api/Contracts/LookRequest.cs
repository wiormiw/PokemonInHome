namespace PokemonInHome.Api.Contracts;

public sealed record LookRequest
{
    public required int Body { get; init; }
    public required int Skin { get; init; }
    public required int Eyes { get; init; }
    public required int Hair { get; init; }
    public required int HairColor { get; init; }
    public required int Hat { get; init; }
    public required int Shirt { get; init; }
    public required int ShirtColor { get; init; }
    public required int Pants { get; init; }
    public required int PantsColor { get; init; }
    public required int Shoes { get; init; }
}
