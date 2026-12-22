namespace PokemonInHome.Application.Species;

public sealed record SpeciesResponse(
    int Id, string Name, string Type1, string? Type2,
    int Hp, int Attack, int Defense, int SpecialAttack, int SpecialDefense, int Speed, int CaptureRate);
