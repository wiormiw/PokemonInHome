namespace PokemonInHome.Mobile.Tests;

public sealed class BattleRulesTests
{
    private static Fighter One(int slot, int hp, int heals = 2) => new(slot, Guid.Empty, 25, "Electric", null, hp, 100, false, false, ["Quick", "Primary", "Heal"], heals);

    private static readonly Battle Start = new(Guid.Empty, "Active", 1, DateTimeOffset.UtcNow,
        new BattleSide("Red", false, 1, [One(1, 80), One(2, 0), One(3, 50)]), new BattleSide("Blue", false, 1, [One(1, 100), One(2, 100)]), null, []);

    [Theory]
    [InlineData("Pending", null, null)]
    [InlineData("Active", null, null)]
    [InlineData("Declined", "No battle with Blue this time", null)]
    [InlineData("Expired", "Blue did not answer in time", null)]
    [InlineData("NoTeam", "Blue has no Pokémon yet, so there is no battle", "Red wants to battle with you. Catch a Pokémon first")]
    public void Both_hear_how_the_question_for_a_battle_ended(string state, string? asker, string? asked)
    {
        var battle = Start with { State = state };
        (BattleRules.NewsOf(battle, "Red"), BattleRules.NewsOf(battle, "Blue")).ShouldBe((asker, asked));
    }

    [Fact]
    public void Who_fainted_cannot_come_in() =>
        BattleRules.MovesOf(Start.Challenger).ShouldBe(["Quick", "Primary", "Heal", "SwitchTo3"]);

    [Fact]
    public void Without_a_rest_left_there_is_no_rest() =>
        BattleRules.MovesOf(Start.Challenger with { Team = [One(1, 80, heals: 0)] }).ShouldBe(["Quick", "Primary"]);

    [Fact]
    public void An_attack_hurts_the_other_side_and_never_below_zero()
    {
        var after = BattleRules.Apply(Start, new TurnEvent("Attack", true, 1, "Electric", 130, 1, false, null));

        BattleRules.ActiveOf(after.Opponent).Hp.ShouldBe(0);
        after.Challenger.ShouldBe(Start.Challenger);
    }

    [Fact]
    public void A_rest_heals_the_own_side_and_never_above_the_maximum() =>
        BattleRules.ActiveOf(BattleRules.Apply(Start, new TurnEvent("Heal", true, 1, null, null, null, null, 50)).Challenger).Hp.ShouldBe(100);

    [Fact]
    public void A_switch_brings_in_another_one_that_is_not_slow_any_more()
    {
        var slow = BattleRules.Apply(Start, new TurnEvent("Slowed", false, 1, null, null, null, null, null));
        BattleRules.ActiveOf(slow.Opponent).IsSlowed.ShouldBeTrue();

        var after = BattleRules.Apply(slow, new TurnEvent("Switch", false, 2, null, null, null, null, null));

        after.Opponent.ActiveSlot.ShouldBe(2);
        after.Opponent.Team.ShouldAllBe(one => !one.IsSlowed);
    }
}
