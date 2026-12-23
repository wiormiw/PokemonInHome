using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class BattlesModel(Game game) : ListModel(game)
{
    /// <summary>The server only takes a challenge for somebody who is there.</summary>
    [RelayCommand]
    private async Task StartAsync()
    {
        if (await Offers.FriendAsync(this, "Who is playing now?", one => one.IsOnline) is { } name) await Offers.BattleAsync(this, name);
        else return;
        var trouble = Trouble;
        await ReadAsync();
        Trouble ??= trouble;
    }

    public override bool Wants(string news) => news is "Connected" or "BattleChallenged" or "BattleChanged";

    public override async Task LoadAsync()
    {
        var record = await Game.Api.GetAsync<BattleRecord>("/battles");
        var me = Game.Me.TrainerName;
        Head = record.Won + record.Lost + record.Drawn == 0 && record.Open.Count == 0
            ? "No battles yet. Choose a friend who is playing now"
            : $"{record.Won} won, {record.Lost} lost{(record.Drawn > 0 ? $", {record.Drawn} without a winner" : "")}";
        Rows = [.. record.Open.Select(one => OpenRow(one, me)), .. record.Finished.Select(one => FinishedRow(one, me))];
    }

    private static Row FinishedRow(FinishedBattle one, string me)
    {
        var (other, mine) = one.Challenger == me ? (one.Opponent, one.ChallengerTeam) : (one.Challenger, one.OpponentTeam);
        var result = one.Winner is null ? "Nobody won" : one.Winner == me ? "You won" : "You lost";
        return new(other, $"{result}, {one.CreatedAt.LocalDateTime:d}", OnOpen: () => Shell.Current.GoToAsync("battlelog", new ShellNavigationQueryParameters { ["battle"] = one }), Pictures: [.. mine.Select(it => new Shown(Sprite.Of(it.SpeciesId, it.IsShiny), IsOut: it.HasFainted))]);
    }

    private Row OpenRow(BattleSummary one, string me)
    {
        var other = one.Challenger == me ? one.Opponent : one.Challenger;
        if (one.State == "Active") return new(other, "The battle is on", "Go in", () => GoAsync(one.Id));
        if (one.Challenger == me) return new(other, "Did not answer yet");
        return new(other, "Wants to battle with you", "Fight", () => AcceptAsync(one.Id, other), "Not now", () => AskAsync(() => Game.Api.PostAsync($"/battles/{one.Id}/decline")));
    }

    private async Task AcceptAsync(Guid id, string other)
    {
        if (await Offers.TeamAsync(Game, other) is not { } team) return;
        if (await RunAsync(() => Game.Api.PostAsync($"/battles/{id}/accept", new TeamRequest(team)))) await GoAsync(id);
    }

    private static Task GoAsync(Guid id) => Shell.Current.GoToAsync("battle", new ShellNavigationQueryParameters { ["id"] = id });
}
