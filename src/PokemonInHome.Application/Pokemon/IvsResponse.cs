namespace PokemonInHome.Application.Pokemon;

public sealed record IvsResponse(int Hp, int Attack, int Defense, int SpecialAttack, int SpecialDefense, int Speed);
