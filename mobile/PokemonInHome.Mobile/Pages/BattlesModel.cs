namespace PokemonInHome.Phone.Pages;

public sealed class BattlesModel(Game game) : ListModel(game)
{
    public override bool Wants(string news) => news is "Connected" or "BattleChallenged" or "BattleChanged";

    /// <summary>Up to three of mine, with the last team already chosen.</summary>
    public static async Task<IReadOnlyList<Guid>?> TeamAsync(Game game, string other)
    {
        IReadOnlyList<Guid> last = [];
        try
        {
            last = (await game.Api.GetAsync<BattleRecord>("/battles")).LastTeam;
        }
        catch (ApiException)
        {
            // Then the player chooses all of them.
        }
        return (await PickPage.AskAsync(game, "Choose your team", $"One to three against {other}. The first one goes first", BattleRules.MaxTeam, last: last))?.Select(one => one.One.Id).ToList();
    }

    public override async Task LoadAsync()
    {
        var record = await Game.Api.GetAsync<BattleRecord>("/battles");
        var me = Game.Me.TrainerName;
        Head = record.Won + record.Lost + record.Drawn == 0 && record.Open.Count == 0
            ? "No battles yet. Choose a friend who is playing now"
            : $"{record.Won} won, {record.Lost} lost{(record.Drawn > 0 ? $", {record.Drawn} without a winner" : "")}";
        Rows = [.. record.Open.Select(one => OpenRow(one, me)), .. record.Finished.Select(one => new Row(one.Challenger == me ? one.Opponent : one.Challenger, one.Winner is null ? "Nobody won" : one.Winner == me ? "You won" : "You lost"))];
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
        if (await TeamAsync(Game, other) is not { } team) return;
        if (await RunAsync(() => Game.Api.PostAsync($"/battles/{id}/accept", new TeamRequest(team)))) await GoAsync(id);
    }

    private static Task GoAsync(Guid id) => Shell.Current.GoToAsync("battle", new ShellNavigationQueryParameters { ["id"] = id });
}
