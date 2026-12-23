using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class FriendsModel(Game game) : ListModel(game)
{
    public override bool Wants(string news) => news is "Connected" or "FriendsChanged" or "ChatChanged";

    public override async Task LoadAsync()
    {
        var friends = Game.Api.GetAsync<List<Friend>>("/friends");
        var chats = Game.Api.GetAsync<GroupList>("/chats");
        await Task.WhenAll(friends, chats);
        var all = friends.Result;
        Head = all.Count == 0 ? "Nobody is here yet. Ask a friend for the name or the ID on their passport" : $"{all.Count(one => one.IsOnline)} of {all.Count(one => one.State == "Friend")} are playing now";
        Rows =
        [
            .. all.Where(one => one.State == "AskedYou").Select(RowOf),
            .. chats.Result.Groups.OrderByDescending(one => one.IsInvite).ThenBy(one => one.Name, StringComparer.CurrentCultureIgnoreCase).Select(RowOf),
            .. all.Where(one => one.State != "AskedYou").OrderByDescending(one => one.State == "Friend").ThenByDescending(one => one.IsOnline).ThenBy(one => one.TrainerName, StringComparer.CurrentCultureIgnoreCase).Select(RowOf),
        ];
    }

    private Row RowOf(Group one) => one.IsInvite
        ? new(one.Name, $"Group chat of {string.Join(", ", one.Members)}. They invite you",
            "Join", () => AskAsync(() => Game.Api.PostAsync($"/groups/{one.Id}/join"), $"You are in {one.Name} now"),
            "No", () => AskAsync(() => Game.Api.DeleteAsync($"/groups/{one.Id}/members/{Uri.EscapeDataString(Game.Me.TrainerName)}")))
        : new(one.Name, $"Group chat, {one.Members.Count} {(one.Members.Count == 1 ? "trainer" : "trainers")}", OnOpen: () => OpenAsync(one));

    private static Task OpenAsync(Group one) => Shell.Current.GoToAsync("chat", new ShellNavigationQueryParameters { ["group"] = one });

    private Row RowOf(Friend one) => one.State switch
    {
        "AskedYou" => new(one.TrainerName, "Wants to be your friend",
            "Yes", () => AskAsync(() => Game.Api.PostAsync("/friends", new TrainerRequest(one.TrainerName)), $"You and {one.TrainerName} are friends now"),
            "No", () => AskAsync(() => RemoveAsync(one.TrainerName)), Face: Game.FaceOf(one)),
        "Asked" => new(one.TrainerName, "Did not answer yet", No: "Take it back", OnNo: () => AskAsync(() => RemoveAsync(one.TrainerName)), Face: Game.FaceOf(one)),
        _ => new(one.TrainerName, one.IsOnline ? "Is playing now" : "Is away", OnOpen: () => MoreAsync(one), Face: Game.FaceOf(one)),
    };

    private Task RemoveAsync(string name) => Game.Api.DeleteAsync($"/friends/{Uri.EscapeDataString(name)}");

    private async Task MoreAsync(Friend one)
    {
        const string talk = "Talk", trade = "Offer a trade", battle = "Battle", remove = "Remove from friends", block = "Block";
        var name = one.TrainerName;
        List<Choice> choices = [new(talk, IsMain: true), new(trade)];
        // The server only takes a challenge for somebody who is there.
        if (one.IsOnline) choices.Add(new(battle));
        switch (await Ask.OneAsync(name, one.IsOnline ? "Is playing now" : "Is away. You can battle when you both play", [.. choices, new(remove), new(block, IsDanger: true)], face: Game.FaceOf(one)))
        {
            case talk:
                await Shell.Current.GoToAsync("chat", new ShellNavigationQueryParameters { ["who"] = name });
                break;
            case trade:
                await Offers.TradeAsync(this, name);
                break;
            case battle:
                await Offers.BattleAsync(this, name);
                break;
            case remove when await Ask.SureAsync($"Remove {name}?", "The chat goes away for both of you", "Remove"):
                await AskAsync(() => RemoveAsync(name));
                break;
            case block when await Ask.SureAsync($"Block {name}?", "You are not friends any more, and this trainer cannot ask you again. You can change your mind in the settings", "Block"):
                await AskAsync(() => Game.Api.PostAsync("/blocks", new TrainerRequest(name)), $"You blocked {name}");
                break;
        }
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        var name = await Ask.TextAsync("Add a friend", "Both are on the first page of their passport", "Trainer name or ID", "Ask", 30);
        if (!string.IsNullOrEmpty(name)) await AskAsync(() => Game.Api.PostAsync("/friends", new TrainerRequest(name)), $"You asked {name}");
    }

    [RelayCommand]
    private async Task StartAsync()
    {
        var name = await Ask.TextAsync("Start a group", "Up to 20 trainers can talk there. You invite them in the chat", "Name of the group", "Start", 30);
        if (string.IsNullOrEmpty(name)) return;
        Created? made = null;
        if (await RunAsync(async () => made = await Game.Api.PostAsync<Created>("/groups", new GroupRequest(name)))) await OpenAsync(new Group(made!.Id, name, false, [Game.Me.TrainerName], []));
    }
}
