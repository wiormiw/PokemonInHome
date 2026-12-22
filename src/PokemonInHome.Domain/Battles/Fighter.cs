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

    /// <summary>The attacks that it can use here. A change in the box counts for the next battle.</summary>
    public IReadOnlyList<BattleAction> Moves { get; private init; } = [];

    public int HealsLeft { get; private set; }

    public bool IsSlowed { get; private set; }

    public int SpeedNow => IsSlowed ? Speed / 2 : Speed;

    public bool HasFainted => Hp == 0;

    public static Fighter From(OwnedPokemon pokemon, PokemonSpecies species)
    {
        var hp = BattleRules.HpOf(species.Hp, pokemon.Ivs.Hp);
        var nature = pokemon.Nature;
        return new Fighter
        {
            PokemonId = pokemon.Id,
            SpeciesId = species.Id,
            IsShiny = pokemon.IsShiny,
            Type1 = species.Type1,
            Type2 = species.Type2,
            MaxHp = hp,
            Hp = hp,
            Moves = pokemon.Moves ?? MoveRules.FirstOf(species.Type2),
            HealsLeft = MoveRules.MaxHeals,
            Attack = nature.On(Stat.Attack, BattleRules.StatOf(species.Attack, pokemon.Ivs.Attack)),
            Defense = nature.On(Stat.Defense, BattleRules.StatOf(species.Defense, pokemon.Ivs.Defense)),
            SpecialAttack = nature.On(Stat.SpecialAttack, BattleRules.StatOf(species.SpecialAttack, pokemon.Ivs.SpecialAttack)),
            SpecialDefense = nature.On(Stat.SpecialDefense, BattleRules.StatOf(species.SpecialDefense, pokemon.Ivs.SpecialDefense)),
            Speed = nature.On(Stat.Speed, BattleRules.StatOf(species.Speed, pokemon.Ivs.Speed)),
        };
    }

    internal void Join(BattleId battle, bool isChallenger, int slot) => (BattleId, IsChallenger, Slot) = (battle, isChallenger, slot);

    internal void Take(int damage) => Hp = Math.Max(0, Hp - damage);

    /// <summary>The HP that came back.</summary>
    internal int Rest()
    {
        HealsLeft--;
        var healed = Math.Min(MaxHp / 2, MaxHp - Hp);
        Hp += healed;
        return healed;
    }

    internal void SlowDown() => IsSlowed = true;

    internal void GoOut() => IsSlowed = false;
}
