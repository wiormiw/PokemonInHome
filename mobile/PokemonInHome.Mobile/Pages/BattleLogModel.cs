using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PokemonInHome.Phone.Pages;

public sealed partial class BattleLogModel(Game game) : Model(game), IQueryAttributable
{
    [ObservableProperty]
    public partial string Head { get; set; } = "";

    [ObservableProperty]
    public partial string Line { get; set; } = "";

    [ObservableProperty]
    public partial IReadOnlyList<TeamLog> Teams { get; set; } = [];

    public override bool Wants(string news) => false;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var one = (FinishedBattle)query["battle"];
        var me = Game.Me.TrainerName;
        var (other, mine, its) = one.Challenger == me ? (one.Opponent, one.ChallengerTeam, one.OpponentTeam) : (one.Challenger, one.OpponentTeam, one.ChallengerTeam);
        Head = one.Winner is null ? "Nobody won" : one.Winner == me ? "You won" : "You lost";
        // Somebody can win with nobody out: the other one gave up, or the time was over.
        var loser = one.Winner is null ? null : one.Winner == me ? its : mine;
        var isGivenUp = loser is not null && !loser.All(it => it.HasFainted);
        Line = $"Against {other}, {one.CreatedAt.LocalDateTime.ToString("f", CultureInfo.CurrentCulture)}{(isGivenUp ? $". {(one.Winner == me ? $"{other}" : "You")} gave up or ran out of time" : "")}";
        Teams = [new("Your team", TeamOf(mine)), new($"The team of {other}", TeamOf(its))];
    }

    private List<Shown> TeamOf(IReadOnlyList<TeamMember> team) =>
        [.. team.Select(one => new Shown(Sprite.Of(one.SpeciesId, one.IsShiny), $"{(one.IsShiny ? "Shiny " : "")}{Game.NameOf(one.SpeciesId)}", one.HasFainted ? "Out" : "Still standing", one.HasFainted))];
}
