using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Tests.Battles;

public sealed class BattleTests
{
    private static readonly PlayerId Ash = PlayerId.New();
    private static readonly PlayerId Misty = PlayerId.New();
    private static readonly DateTimeOffset Now = DateTimeOffset.UnixEpoch;

    private static readonly PokemonSpecies Pikachu = new(new(25), "Pikachu", PokemonType.Electric, null, 35, 55, 40, 50, 50, 90, 190, Place.Meadow);
    /// <summary>With little HP, so one good hit is enough.</summary>
    private static readonly PokemonSpecies Gyarados = new(new(130), "Gyarados", PokemonType.Water, PokemonType.Flying, 20, 125, 79, 60, 100, 81, 45, Place.Meadow);
    private static readonly PokemonSpecies Onix = new(new(95), "Onix", PokemonType.Rock, PokemonType.Ground, 35, 45, 160, 30, 45, 70, 45, Place.Meadow);

    private static Fighter Of(PlayerId owner, PokemonSpecies species, Nature nature = Nature.Hardy, params BattleAction[] moves)
    {
        var encounter = Encounter.Start(owner, species.Id, 5, new Ivs(0, 0, 0, 0, 0, 0), Now, nature: nature);
        encounter.Throw(255, new Rolls(0), Now);
        var pokemon = OwnedPokemon.FromEncounter(encounter, Now);
        if (moves.Length > 0) pokemon.Learn(moves, species).Value.ShouldBeOfType<Success>();
        return Fighter.From(pokemon, species);
    }

    private static Battle Active(PokemonSpecies[] ash, PokemonSpecies[] misty) => Active([.. ash.Select(one => Of(Ash, one))], [.. misty.Select(one => Of(Misty, one))]);

    private static Battle Active(Fighter[] ash, Fighter[] misty)
    {
        var battle = Battle.Challenge(Ash, Misty, ash, Now).Value.ShouldBeOfType<Battle>();
        battle.Accept(Misty, misty, Now).Value.ShouldBeOfType<Success>();
        return battle;
    }

    private static string? Code(Result<Success> result) => (result.Value as Error)?.Code;

    private static void Turn(Battle battle, BattleAction ash, BattleAction misty, double roll = 0)
    {
        var turn = battle.Turn;
        Code(battle.Choose(Ash, turn, ash, new Rolls(roll), Now)).ShouldBeNull();
        Code(battle.Choose(Misty, turn, misty, new Rolls(roll), Now)).ShouldBeNull();
    }

    private static Fighter First(Battle battle, PlayerId player) => battle.TeamOf(player)[0];

    [Fact]
    public void Nothing_happens_until_both_players_chose()
    {
        var battle = Active([Pikachu], [Onix]);

        Code(battle.Choose(Ash, 1, BattleAction.Quick, new Rolls(0), Now)).ShouldBeNull();

        (battle.Turn, First(battle, Misty).Hp).ShouldBe((1, First(battle, Misty).MaxHp));
        Code(battle.Choose(Ash, 1, BattleAction.Primary, new Rolls(0), Now)).ShouldBe("battle.already_chosen");
        Code(battle.Choose(Misty, 2, BattleAction.Quick, new Rolls(0), Now)).ShouldBe("battle.wrong_turn");
    }

    [Fact]
    public void Auto_takes_the_attack_that_does_the_most()
    {
        var battle = Active([Pikachu], [Gyarados]);
        Turn(battle, BattleAction.Auto, BattleAction.Quick);
        battle.LastTurn.First(one => one.ByChallenger).Type.ShouldBe(PokemonType.Electric);

        var rock = Active([Pikachu], [Onix]);
        Turn(rock, BattleAction.Auto, BattleAction.Auto);
        rock.LastTurn.First(one => one.ByChallenger).Type.ShouldBe(PokemonType.Normal, "Electric does nothing to Ground");
        rock.LastTurn.First(one => !one.ByChallenger).Type.ShouldBe(PokemonType.Ground);
    }

    [Fact]
    public void Auto_ends_it_with_the_quick_attack_when_that_is_enough()
    {
        var battle = Active([Pikachu], [Gyarados]);
        // This roll makes each strong attack miss.
        for (var i = 0; i < 5; i++) Turn(battle, BattleAction.Quick, BattleAction.Primary, roll: 0.95);

        Turn(battle, BattleAction.Auto, BattleAction.Primary, roll: 0.95);

        battle.LastTurn[0].Type.ShouldBe(PokemonType.Normal);
        battle.WinnerId.ShouldBe(Ash);
    }

    [Fact]
    public void A_nature_gives_a_tenth_of_one_stat_and_takes_it_from_another()
    {
        var (plain, timid) = (Of(Ash, Pikachu), Of(Ash, Pikachu, Nature.Timid));

        (timid.Speed, timid.Attack).ShouldBe((plain.Speed * 110 / 100, plain.Attack * 90 / 100));
        (timid.Defense, timid.SpecialAttack, timid.SpecialDefense, timid.MaxHp).ShouldBe((plain.Defense, plain.SpecialAttack, plain.SpecialDefense, plain.MaxHp));
        var bashful = Of(Ash, Pikachu, Nature.Bashful);
        (bashful.Attack, bashful.Speed, bashful.SpecialAttack).ShouldBe((plain.Attack, plain.Speed, plain.SpecialAttack), "it gives and takes the same one");
    }

    [Fact]
    public void Only_the_three_attacks_that_it_knows_are_possible()
    {
        var battle = Active([Of(Ash, Gyarados, moves: [BattleAction.Heavy, BattleAction.Cover, BattleAction.Slow])], [Of(Misty, Onix)]);

        Code(battle.Choose(Ash, 1, BattleAction.Quick, new Rolls(0), Now)).ShouldBe("battle.move_not_possible");
        Code(battle.Choose(Ash, 1, BattleAction.Heavy, new Rolls(0), Now)).ShouldBeNull();
    }

    [Fact]
    public void A_heavy_attack_does_more_than_a_strong_one_and_misses_more_often()
    {
        int HitOf(BattleAction action, double roll)
        {
            var battle = Active([Pikachu], [Pikachu]);
            Turn(battle, action, BattleAction.Quick, roll);
            var hit = battle.LastTurn.First(one => one.ByChallenger);
            return hit.Missed ? 0 : hit.Damage;
        }

        HitOf(BattleAction.Heavy, 0).ShouldBeGreaterThan(HitOf(BattleAction.Primary, 0));
        HitOf(BattleAction.Heavy, 0.75).ShouldBe(0);
        HitOf(BattleAction.Primary, 0.75).ShouldBeGreaterThan(0);
    }

    [Fact]
    public void A_rest_heals_half_two_times()
    {
        var battle = Active([Of(Ash, Onix, moves: [BattleAction.Heal, BattleAction.Quick, BattleAction.Primary])], [Of(Misty, Gyarados)]);
        var onix = First(battle, Ash);
        Turn(battle, BattleAction.Heal, BattleAction.Quick);
        // Gyarados is faster, so the first rest heals only what the quick attack did.
        battle.LastTurn[^1].ShouldSatisfyAllConditions(
            rest => (rest.Kind, rest.ByChallenger).ShouldBe((TurnEventKind.Heal, true)), rest => rest.Healed.ShouldBe(battle.LastTurn[0].Damage));
        (onix.Hp, onix.HealsLeft).ShouldBe((onix.MaxHp, 1));

        Turn(battle, BattleAction.Heal, BattleAction.Quick);
        Code(battle.Choose(Ash, battle.Turn, BattleAction.Heal, new Rolls(0), Now)).ShouldBe("battle.move_not_possible");
    }

    [Fact]
    public void A_slowed_one_attacks_later_until_it_goes_out()
    {
        BattleAction[] slow = [BattleAction.Slow, BattleAction.Quick, BattleAction.Primary];
        var battle = Active([Of(Ash, Onix, moves: slow)], [Of(Misty, Pikachu), Of(Misty, Onix)]);
        Turn(battle, BattleAction.Slow, BattleAction.Primary);
        battle.LastTurn.Select(one => (one.Kind, one.ByChallenger)).ShouldBe([(TurnEventKind.Attack, false), (TurnEventKind.Attack, true), (TurnEventKind.Slowed, false)]);
        First(battle, Misty).IsSlowed.ShouldBeTrue();

        Turn(battle, BattleAction.Primary, BattleAction.Primary, roll: 0.95);
        battle.LastTurn.Select(one => one.ByChallenger).ShouldBe([true, false], "now it is the slower one");

        Turn(battle, BattleAction.Primary, BattleAction.SwitchTo2, roll: 0.95);
        First(battle, Misty).IsSlowed.ShouldBeFalse();
    }

    [Fact]
    public void Auto_rests_when_it_is_low()
    {
        var battle = Active([Of(Ash, Pikachu, moves: [BattleAction.Heal, BattleAction.Quick, BattleAction.Cover])], [Of(Misty, Onix)]);
        var pikachu = First(battle, Ash);
        while (pikachu.Hp * 3 >= pikachu.MaxHp) Turn(battle, BattleAction.Quick, BattleAction.Quick);

        Turn(battle, BattleAction.Auto, BattleAction.Quick);

        battle.LastTurn.ShouldContain(one => one.Kind == TurnEventKind.Heal);
    }

    [Theory]
    [InlineData(PokemonType.Grass, null, PokemonType.Rock)]
    [InlineData(PokemonType.Electric, null, PokemonType.Water)]
    public void The_cover_attack_beats_what_beats_it(PokemonType first, PokemonType? second, PokemonType cover) =>
        MoveRules.TypeOf(BattleAction.Cover, first, second).ShouldBe(cover);

    [Fact]
    public void A_pokemon_learns_three_different_attacks_of_its_list()
    {
        var encounter = Encounter.Start(Ash, Pikachu.Id, 5, new Ivs(0, 0, 0, 0, 0, 0), Now);
        encounter.Throw(255, new Rolls(0), Now);
        var pokemon = OwnedPokemon.FromEncounter(encounter, Now);

        foreach (BattleAction[] wrong in new BattleAction[][]
        {
            [BattleAction.Quick, BattleAction.Primary], [BattleAction.Quick, BattleAction.Quick, BattleAction.Primary],
            [BattleAction.Quick, BattleAction.Primary, BattleAction.Secondary], [BattleAction.Quick, BattleAction.Primary, BattleAction.SwitchTo1],
        })
            pokemon.Learn(wrong, Pikachu).Value.ShouldBeOfType<ValidationError>();
        pokemon.Moves.ShouldBeNull();
        pokemon.Learn([BattleAction.Heal, BattleAction.Cover, BattleAction.Slow], Pikachu).Value.ShouldBeOfType<Success>();
        pokemon.Moves.ShouldBe([BattleAction.Heal, BattleAction.Cover, BattleAction.Slow]);
    }

    [Fact]
    public void Type_and_speed_decide_a_turn()
    {
        var battle = Active([Pikachu], [Gyarados]);

        // Electric does 4 times the damage to Water and Flying, and Pikachu is faster.
        Turn(battle, BattleAction.Primary, BattleAction.Primary);

        battle.LastTurn[0].ShouldSatisfyAllConditions(
            hit => (hit.Kind, hit.ByChallenger, hit.Effectiveness).ShouldBe((TurnEventKind.Attack, true, 4)), hit => hit.Damage.ShouldBeGreaterThan(0));
        (battle.State, battle.WinnerId).ShouldBe((BattleState.Finished, Ash));
        battle.LastTurn.Select(one => one.Kind).ShouldBe([TurnEventKind.Attack, TurnEventKind.Faint], "a fainted Pokémon does not hit back");
    }

    [Fact]
    public void Ground_is_immune_to_electric_but_not_to_a_quick_attack()
    {
        var battle = Active([Pikachu], [Onix]);

        Turn(battle, BattleAction.Primary, BattleAction.Quick);
        First(battle, Misty).Hp.ShouldBe(First(battle, Misty).MaxHp);

        Turn(battle, BattleAction.Quick, BattleAction.Quick);
        First(battle, Misty).Hp.ShouldBeLessThan(First(battle, Misty).MaxHp);
    }

    [Fact]
    public void A_quick_attack_is_first_and_a_strong_one_can_miss()
    {
        var battle = Active([Pikachu], [Onix]);

        Turn(battle, BattleAction.Primary, BattleAction.Quick, roll: 0.95);

        battle.LastTurn.Select(one => (one.ByChallenger, one.Missed)).ShouldBe([(false, false), (true, true)]);
    }

    [Fact]
    public void A_switch_is_before_the_attacks_and_the_next_one_comes_after_a_faint()
    {
        var battle = Active([Pikachu], [Gyarados, Onix]);

        Turn(battle, BattleAction.Primary, BattleAction.SwitchTo2);
        (battle.LastTurn[0].Kind, battle.LastTurn[1].Effectiveness).ShouldBe((TurnEventKind.Switch, 0));
        Turn(battle, BattleAction.Primary, BattleAction.SwitchTo1);

        battle.State.ShouldBe(BattleState.Active);
        battle.LastTurn.Select(one => one.Kind).ShouldBe([TurnEventKind.Switch, TurnEventKind.Attack, TurnEventKind.Faint, TurnEventKind.Switch]);
        battle.ActiveSlotOf(Misty).ShouldBe(2);
        Code(battle.Choose(Misty, battle.Turn, BattleAction.SwitchTo1, new Rolls(0), Now)).ShouldBe("battle.move_not_possible", "it fainted");
        Code(battle.Choose(Ash, battle.Turn, BattleAction.Secondary, new Rolls(0), Now)).ShouldBe("battle.move_not_possible", "Pikachu has one type");
    }

    [Fact]
    public void After_the_deadline_the_player_who_chose_wins()
    {
        var late = Now + BattleRules.TurnTime;
        var one = Active([Pikachu], [Onix]);
        one.Choose(Misty, 1, BattleAction.Quick, new Rolls(0), Now);
        one.TimeOut(Now);
        one.State.ShouldBe(BattleState.Active);
        Code(one.Choose(Ash, 1, BattleAction.Quick, new Rolls(0), late)).ShouldBe("battle.too_late");
        one.TimeOut(late);
        (one.State, one.WinnerId).ShouldBe((BattleState.Finished, Misty));

        var nobody = Active([Pikachu], [Onix]);
        nobody.TimeOut(late);
        (nobody.State, nobody.WinnerId).ShouldBe((BattleState.Finished, null));
    }

    [Fact]
    public void A_battle_always_ends()
    {
        var battle = Active([Pikachu, Onix], [Pikachu, Onix]);

        for (var turn = 1; turn <= BattleRules.MaxTurns; turn++)
            Turn(battle, turn % 2 == 1 ? BattleAction.SwitchTo2 : BattleAction.SwitchTo1, turn % 2 == 1 ? BattleAction.SwitchTo2 : BattleAction.SwitchTo1);

        (battle.State, battle.WinnerId).ShouldBe((BattleState.Finished, null));
    }

    [Fact]
    public void Only_the_two_players_act_and_only_in_the_right_state()
    {
        var pending = Battle.Challenge(Ash, Misty, [Of(Ash, Pikachu)], Now).Value.ShouldBeOfType<Battle>();
        Code(pending.Accept(Ash, [Of(Ash, Pikachu)], Now)).ShouldBe("battle.not_allowed");
        Code(pending.Choose(Ash, 1, BattleAction.Quick, new Rolls(0), Now)).ShouldBe("battle.not_active");
        Code(pending.Decline()).ShouldBeNull();
        Code(pending.Accept(Misty, [Of(Misty, Pikachu)], Now)).ShouldBe("battle.not_pending");

        var active = Active([Pikachu], [Onix]);
        Code(active.Forfeit(Ash)).ShouldBeNull();
        active.WinnerId.ShouldBe(Misty);
        Code(active.Forfeit(Misty)).ShouldBe("battle.not_active");
    }

    [Fact]
    public void A_team_has_one_to_three_different_pokemon()
    {
        var pikachu = Of(Ash, Pikachu);
        Battle.Challenge(Ash, Misty, [], Now).Value.ShouldBeOfType<ValidationError>();
        Battle.Challenge(Ash, Misty, [pikachu, pikachu], Now).Value.ShouldBeOfType<ValidationError>();
        Battle.Challenge(Ash, Misty, [.. Enumerable.Range(0, 4).Select(_ => Of(Ash, Pikachu))], Now).Value.ShouldBeOfType<ValidationError>();
        Battle.Challenge(Ash, Ash, [pikachu], Now).Value.ShouldBeOfType<ValidationError>();
    }

    [Theory]
    [InlineData(PokemonType.Water, PokemonType.Fire, null, 2)]
    [InlineData(PokemonType.Fire, PokemonType.Water, null, 0.5)]
    [InlineData(PokemonType.Normal, PokemonType.Ghost, null, 0)]
    [InlineData(PokemonType.Ground, PokemonType.Electric, PokemonType.Steel, 4)]
    [InlineData(PokemonType.Dragon, PokemonType.Fairy, null, 0)]
    [InlineData(PokemonType.Grass, PokemonType.Grass, PokemonType.Poison, 0.25)]
    [InlineData(PokemonType.Fighting, PokemonType.Normal, PokemonType.Flying, 1)]
    public void The_type_chart(PokemonType attack, PokemonType first, PokemonType? second, double effectiveness) =>
        TypeChart.Effectiveness(attack, first, second).ShouldBe(effectiveness);

    private sealed class Rolls(double value) : Random
    {
        public override double NextDouble() => value;
    }
}
