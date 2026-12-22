using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Battles;

/// <summary>A Pokémon in a battle, with its stats from the start of it. Part of <see cref="Battle"/>.</summary>
public sealed class Fighter
{
    private Fighter() { }

    public BattleId BattleId { get; private set; }

    public bool IsChallenger { get; private set; }

    /// <summary>1 to 3.</summary>
    public int Slot { get; private set; }

    public OwnedPokemonId PokemonId { get; private init; }

    public SpeciesId SpeciesId { get; private init; }

    public bool IsShiny { get; private init; }

    public PokemonType Type1 { get; private init; }

    public PokemonType? Type2 { get; private init; }

    public int MaxHp { get; private init; }

    public int Attack { get; private init; }

    public int Defense { get; private init; }

    public int SpecialAttack { get; private init; }

    public int SpecialDefense { get; private init; }

    public int Speed { get; private init; }

    public int Hp { get; private set; }

    public bool HasFainted => Hp == 0;

    public static Fighter From(OwnedPokemon pokemon, PokemonSpecies species)
    {
        var hp = BattleRules.HpOf(species.Hp, pokemon.Ivs.Hp);
        return new Fighter
        {
            PokemonId = pokemon.Id,
            SpeciesId = species.Id,
            IsShiny = pokemon.IsShiny,
            Type1 = species.Type1,
            Type2 = species.Type2,
            MaxHp = hp,
            Hp = hp,
            Attack = BattleRules.StatOf(species.Attack, pokemon.Ivs.Attack),
            Defense = BattleRules.StatOf(species.Defense, pokemon.Ivs.Defense),
            SpecialAttack = BattleRules.StatOf(species.SpecialAttack, pokemon.Ivs.SpecialAttack),
            SpecialDefense = BattleRules.StatOf(species.SpecialDefense, pokemon.Ivs.SpecialDefense),
            Speed = BattleRules.StatOf(species.Speed, pokemon.Ivs.Speed),
        };
    }

    internal void Join(BattleId battle, bool isChallenger, int slot) => (BattleId, IsChallenger, Slot) = (battle, isChallenger, slot);

    internal void Take(int damage) => Hp = Math.Max(0, Hp - damage);
}
