using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Battles;

/// <summary>All the numbers of a battle, in one place. Stats and damage use the formulas of the games.</summary>
public static class BattleRules
{
    public const int MaxTeam = 3;

    /// <summary>Everyone fights at this level, so a Pokémon that was caught at level 2 has a chance.</summary>
    public const int Level = 50;

    /// <summary>After this the battle is a draw. Two players who only switch cannot keep their Pokémon in it forever.</summary>
    public const int MaxTurns = 100;

    public const int QuickPower = 40;
    public const int StrongPower = 80;
    public const double StrongAccuracy = 0.9;

    /// <summary>An attack of its own type does more damage.</summary>
    private const double SameTypeBonus = 1.5;

    public static readonly TimeSpan ChallengeTime = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan TurnTime = TimeSpan.FromSeconds(60);

    public static int HpOf(int baseValue, int iv) => (2 * baseValue + iv) * Level / 100 + Level + 10;

    public static int StatOf(int baseValue, int iv) => (2 * baseValue + iv) * Level / 100 + 5;

    /// <summary>The roll is 0 to 1, for 85% to 100% of the damage.</summary>
    public static int Damage(Fighter attacker, Fighter target, PokemonType type, int power, double effectiveness, double roll)
    {
        if (effectiveness == 0) return 0;
        var (attack, defense) = IsPhysical(type) ? (attacker.Attack, target.Defense) : (attacker.SpecialAttack, target.SpecialDefense);
        var sameType = type == attacker.Type1 || type == attacker.Type2 ? SameTypeBonus : 1;
        var damage = ((2.0 * Level / 5 + 2) * power * attack / defense / 50 + 2) * sameType * effectiveness * (0.85 + 0.15 * roll);
        return Math.Max(1, (int)damage);
    }

    /// <summary>The type decides it, the same as in the first games.</summary>
    private static bool IsPhysical(PokemonType type) => type is PokemonType.Normal or PokemonType.Fighting or PokemonType.Poison or PokemonType.Ground
        or PokemonType.Flying or PokemonType.Bug or PokemonType.Rock or PokemonType.Ghost or PokemonType.Steel;
}
