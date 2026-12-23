namespace PokemonInHome.Mobile;

/// <summary>The same as client/src/lib/battles.ts.</summary>
public static class BattleRules
{
    public const int MaxTeam = 3;

    public static Fighter ActiveOf(BattleSide side) => side.Team.First(one => one.Slot == side.ActiveSlot);

    /// <summary>What the player can do now. The same rules as Battle.IsPossible on the server.</summary>
    public static IReadOnlyList<string> MovesOf(BattleSide side)
    {
        var active = ActiveOf(side);
        return
        [
            .. (active.Moves ?? []).Where(one => one != "Heal" || active.HealsLeft > 0),
            .. side.Team.Where(one => one.Slot != active.Slot && one.Hp > 0).Select(one => $"SwitchTo{one.Slot}"),
        ];
    }

    /// <summary>How the question for a battle ended, in words for this player. Null when there is nothing to say.</summary>
    public static string? NewsOf(Battle battle, string me)
    {
        var (asker, asked) = (battle.Challenger.Trainer, battle.Opponent.Trainer);
        if (me != asker) return battle.State == "NoTeam" ? $"{asker} wants to battle with you. Catch a Pokémon first" : null;
        return battle.State switch
        {
            "Declined" => $"No battle with {asked} this time",
            "Expired" => $"{asked} did not answer in time",
            "NoTeam" => $"{asked} has no Pokémon yet, so there is no battle",
            _ => null,
        };
    }

    /// <summary>False when a battle ends without a turn: somebody gave up, or the time was over.</summary>
    public static bool HasNewTurn(Battle before, Battle after) =>
        (after.Turn > before.Turn || after.State == "Finished") && !after.LastTurn.SequenceEqual(before.LastTurn);

    /// <summary>The battle after one step of a turn, so the screen can show the steps one by one.</summary>
    public static Battle Apply(Battle battle, TurnEvent step)
    {
        if (step.Kind == "Faint") return battle;
        // Only an attack changes the other side.
        var isChallenger = step.ByChallenger == (step.Kind != "Attack");
        var side = isChallenger ? battle.Challenger : battle.Opponent;
        var changed = side with
        {
            ActiveSlot = step.Kind == "Switch" ? step.Slot : side.ActiveSlot,
            Team = [.. side.Team.Select(one => one.Slot != side.ActiveSlot ? one : one with
            {
                Hp = Math.Clamp(one.Hp - (step.Damage ?? 0) + (step.Healed ?? 0), 0, one.MaxHp),
                IsSlowed = step.Kind == "Slowed" || (step.Kind != "Switch" && one.IsSlowed),
            })],
        };
        return isChallenger ? battle with { Challenger = changed } : battle with { Opponent = changed };
    }

    /// <summary>The name of an attack, and what it is good for.</summary>
    public static (string Name, string Hint) AttackOf(string attack, Species species, int healsLeft) => attack switch
    {
        "Quick" => ("Quick", "Weak, goes first"),
        "Primary" => (species.Type1, "Strong"),
        "Secondary" => (species.Type2 ?? "", "Strong"),
        "Heavy" => ($"Heavy {species.Type1}", "Best, can miss"),
        "Cover" => (species.Cover, "Good against its enemies"),
        "Slow" => ($"Slowing {species.Type1}", "Weak, the other one gets slow"),
        "Heal" => ("Rest", $"Heals half, {healsLeft} left"),
        _ => (attack, ""),
    };
}
