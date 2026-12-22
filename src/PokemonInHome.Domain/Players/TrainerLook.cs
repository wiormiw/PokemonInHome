namespace PokemonInHome.Domain.Players;

/// <summary>What a trainer looks like. Each number is a place in a list of the client, so new parts go to the end of their list.</summary>
public sealed record TrainerLook(int Skin, int Eyes, int Hair, int HairColor, int Hat, int Shirt, int ShirtColor, int Pants, int PantsColor, int Shoes)
{
    public const int Skins = 5;
    public const int EyeColors = 8;
    /// <summary>0 is no hair.</summary>
    public const int Hairs = 9;
    public const int HairColors = 12;
    /// <summary>0 is no hat.</summary>
    public const int Hats = 4;
    public const int Shirts = 6;
    public const int ShirtColors = 10;
    public const int PantsKinds = 4;
    public const int PantsColors = 10;
    public const int ShoeKinds = 3;
}
