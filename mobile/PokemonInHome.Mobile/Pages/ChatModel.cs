using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class ChatModel(Game game) : Model(game), IQueryAttributable
{
    /// <summary>Newest first, like the server.</summary>
    private IReadOnlyList<Message> _here = [];

    [ObservableProperty]
    public partial string Who { get; set; } = "";

    [ObservableProperty]
    public partial string Draft { get; set; } = "";

    [ObservableProperty]
    public partial bool HasOlder { get; set; }

    /// <summary>Oldest first. It only changes where something is new, so the list does not jump.</summary>
    public ObservableCollection<ChatLine> Lines { get; } = [];

    /// <summary>Null in the chat with a friend.</summary>
    private Group? _group;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _group = query.TryGetValue("group", out var group) ? (Group)group : null;
        Who = _group?.Name ?? (string)query["who"];
    }

    public override bool Wants(string news) => news is "Connected" or "ChatChanged";

    public override async Task LoadAsync()
    {
        var page = await PageAsync(1);
        if (_here.Count == 0) HasOlder = page.Count == Chats.PageSize;
        Show(Chats.Newest(_here, page));
    }

    private string Path => _group is { } group ? $"/groups/{group.Id}/messages" : $"/friends/{Uri.EscapeDataString(Who)}/messages";

    private async Task<IReadOnlyList<Message>> PageAsync(int number) => (await Game.Api.GetAsync<Page<Message>>($"{Path}?page={number}&pageSize={Chats.PageSize}")).Items;

    private void Show(IReadOnlyList<Message> here)
    {
        _here = here;
        ChatLine[] lines = [.. here.Reverse().Select(one => new ChatLine(one, one.From == Game.Me.TrainerName, one.Pokemon is { } shown ? $"Look, {Game.NameOf(shown)}, level {shown.Level}" : one.Text ?? "", one.Pokemon is { } it ? Sprite.Of(it.SpeciesId, it.IsShiny) : null, _group is not null && one.From != Game.Me.TrainerName ? one.From : null))];
        var first = Lines.Count == 0 ? -1 : Array.FindIndex(lines, one => one.One.Id == Lines[0].One.Id);
        if (first < 0) Lines.Clear();
        for (var i = 0; i < first; i++) Lines.Insert(i, lines[i]);
        foreach (var line in lines.Skip(Lines.Count)) Lines.Add(line);
    }

    [RelayCommand]
    private Task OlderAsync() => RunAsync(async () =>
    {
        var page = await PageAsync((_here.Count / Chats.PageSize) + 1);
        HasOlder = page.Count == Chats.PageSize;
        var known = _here.Select(one => one.Id).ToHashSet();
        Show([.. _here, .. page.Where(one => !known.Contains(one.Id))]);
    });

    [RelayCommand]
    private async Task SendAsync()
    {
        var text = Draft.Trim();
        if (text.Length == 0) return;
        await RunAsync(async () =>
        {
            await Chats.SayAsync(Game.Api, Path, Game.Me.TrainerName, new MessageRequest(text), _here);
            Draft = "";
            await LoadAsync();
        });
    }

    [RelayCommand]
    private async Task MoreAsync()
    {
        const string show = "Show a Pokémon", trade = "Offer a trade", battle = "Battle", invite = "Invite a friend", who = "Who is here", leave = "Leave the group";
        Choice[] choices = _group is null ? [new(show, IsMain: true), new(trade), new(battle)] : [new(show, IsMain: true), new(invite), new(who), new(leave, IsDanger: true)];
        switch (await Ask.OneAsync(Who, null, choices))
        {
            case show:
                await ShowAsync();
                break;
            case trade:
                await Offers.TradeAsync(this, Who);
                break;
            case battle:
                await Offers.BattleAsync(this, Who);
                break;
            case invite:
                await InviteAsync();
                break;
            case who:
                await MembersAsync();
                break;
            case leave when await Ask.SureAsync($"Leave {Who}?", "Only a member can invite you again", "Leave"):
                if (await RunAsync(() => Game.Api.DeleteAsync(MemberPath(Game.Me.TrainerName)))) await Shell.Current.GoToAsync("..");
                break;
        }
    }

    private async Task ShowAsync()
    {
        if (await PickPage.AskAsync(Game, "Who do you show?", $"{Who} sees its picture and its level", 1) is not [var one]) return;
        await RunAsync(async () =>
        {
            await Chats.SayAsync(Game.Api, Path, Game.Me.TrainerName, new MessageRequest(null, one.One.Id), _here);
            await LoadAsync();
        });
    }

    private string MemberPath(string name) => $"/groups/{_group!.Id}/members/{Uri.EscapeDataString(name)}";

    /// <summary>Who is in the group can change while the chat is open.</summary>
    private Task<bool> ReadGroupAsync() => RunAsync(async () => _group = (await Game.Api.GetAsync<GroupList>("/chats")).Groups.FirstOrDefault(one => one.Id == _group!.Id) ?? _group);

    private async Task InviteAsync()
    {
        if (!await ReadGroupAsync()) return;
        if (await Offers.FriendAsync(this, "Who do you invite?", one => !_group!.Members.Contains(one.TrainerName) && !_group.Invited.Contains(one.TrainerName)) is not { } name) return;
        if (await RunAsync(() => Game.Api.PostAsync($"/groups/{_group!.Id}/invites", new TrainerRequest(name)))) Says.Short($"{name} can join now");
    }

    private async Task MembersAsync()
    {
        if (!await ReadGroupAsync()) return;
        var (group, me) = (_group!, Game.Me.TrainerName);
        var words = string.Join(", ", group.Members) + (group.Invited.Count > 0 ? $". Did not answer yet: {string.Join(", ", group.Invited)}" : "");
        // The first member can send the others away.
        Choice[] others = group.Members[0] == me ? [.. group.Members.Concat(group.Invited).Where(one => one != me).Select(one => new Choice($"Send {one} away"))] : [];
        if (await Ask.OneAsync(group.Name, words, others) is not { } chosen) return;
        var name = chosen["Send ".Length..^" away".Length];
        if (await Ask.SureAsync($"Send {name} away?", "You can invite this trainer again later", "Send away")) await RunAsync(() => Game.Api.DeleteAsync(MemberPath(name)));
    }

    [RelayCommand]
    private async Task ReportAsync(ChatLine line)
    {
        if (line.IsMine || !await Ask.SureAsync("Report this message?", "The team of the game reads it. The other trainer does not see who reported it", "Report")) return;
        if (await RunAsync(() => Game.Api.PostAsync($"/messages/{line.One.Id}/report"))) Says.Short("Thank you. Somebody will read it");
    }
}
