using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class FriendsModel(Game game) : ListModel(game)
{
    public override bool Wants(string news) => news is "Connected" or "FriendsChanged";

    public override async Task LoadAsync()
    {
        var friends = await Game.Api.GetAsync<List<Friend>>("/friends");
        Head = friends.Count == 0 ? "Nobody is here yet. Ask a friend for the name or the ID on their passport" : $"{friends.Count(one => one.IsOnline)} of {friends.Count(one => one.State == "Friend")} are playing now";
        Rows = [.. friends.OrderBy(one => one.State switch { "AskedYou" => 0, "Friend" => 1, _ => 2 }).ThenByDescending(one => one.IsOnline).ThenBy(one => one.TrainerName, StringComparer.CurrentCultureIgnoreCase).Select(RowOf)];
    }

    private Row RowOf(Friend one) => one.State switch
    {
        "AskedYou" => new(one.TrainerName, "Wants to be your friend",
            "Yes", () => AskAsync(() => Game.Api.PostAsync("/friends", new TrainerRequest(one.TrainerName)), $"You and {one.TrainerName} are friends now"),
            "No", () => AskAsync(() => RemoveAsync(one.TrainerName))),
        "Asked" => new(one.TrainerName, "Did not answer yet", No: "Take it back", OnNo: () => AskAsync(() => RemoveAsync(one.TrainerName))),
        _ => new(one.TrainerName, one.IsOnline ? "Is playing now" : "Is away",
            "Talk", () => Shell.Current.GoToAsync("chat", new ShellNavigationQueryParameters { ["who"] = one.TrainerName }),
            "More", () => MoreAsync(one)),
    };

    private Task RemoveAsync(string name) => Game.Api.DeleteAsync($"/friends/{Uri.EscapeDataString(name)}");

    private async Task MoreAsync(Friend one)
    {
        const string trade = "Offer a trade", battle = "Battle", remove = "Remove from friends", block = "Block";
        var name = one.TrainerName;
        // The server only takes a challenge for somebody who is there.
        string[] choices = one.IsOnline ? [trade, battle, remove, block] : [trade, remove, block];
        switch (await Screen.DisplayActionSheetAsync(name, "Cancel", null, choices))
        {
            case trade:
                await TradeAsync(name);
                break;
            case battle:
                await BattleAsync(name);
                break;
            case remove when await SureAsync($"Remove {name}?", "The chat goes away for both of you", "Remove"):
                await AskAsync(() => RemoveAsync(name));
                break;
            case block when await SureAsync($"Block {name}?", "You are not friends any more, and this trainer cannot ask you again", "Block"):
                await AskAsync(() => Game.Api.PostAsync("/blocks", new TrainerRequest(name)));
                break;
        }
    }

    private async Task TradeAsync(string name)
    {
        if (await PickPage.AskAsync(Game, $"The box of {name}", "Which one would you like to have?", 1, name) is not [var get]) return;
        if (await PickPage.AskAsync(Game, "What do you give?", $"{name} gets it for {get.Name}", 1) is not [var give]) return;
        await AskAsync(() => Game.Api.PostAsync("/trades", new TradeRequest(give.One.Id, get.One.Id)), $"{name} knows about it now");
    }

    private async Task BattleAsync(string name)
    {
        if (await BattlesModel.TeamAsync(Game, name) is not { } team) return;
        await AskAsync(() => Game.Api.PostAsync("/battles", new ChallengeRequest(name, team)), $"{name} has 2 minutes to answer");
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        var name = (await Screen.DisplayPromptAsync("Add a friend", "The trainer name or the ID", "Ask", "Cancel", maxLength: 30))?.Trim();
        if (!string.IsNullOrEmpty(name)) await AskAsync(() => Game.Api.PostAsync("/friends", new TrainerRequest(name)), $"You asked {name}");
    }
}
