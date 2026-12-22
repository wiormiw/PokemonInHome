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

    public void ApplyQueryAttributes(IDictionary<string, object> query) => Who = (string)query["who"];

    public override bool Wants(string news) => news is "Connected" or "ChatChanged";

    public override async Task LoadAsync()
    {
        var page = await PageAsync(1);
        if (_here.Count == 0) HasOlder = page.Count == Chats.PageSize;
        Show(Chats.Newest(_here, page));
    }

    private string Path => $"/friends/{Uri.EscapeDataString(Who)}/messages";

    private async Task<IReadOnlyList<Message>> PageAsync(int number) => (await Game.Api.GetAsync<Page<Message>>($"{Path}?page={number}&pageSize={Chats.PageSize}")).Items;

    private void Show(IReadOnlyList<Message> here)
    {
        _here = here;
        ChatLine[] lines = [.. here.Reverse().Select(one => new ChatLine(one, one.From == Game.Me.TrainerName, one.Pokemon is { } shown ? $"Look, {Game.NameOf(shown)}, level {shown.Level}" : one.Text ?? "", one.Pokemon is { } it ? Sprite.Of(it.SpeciesId, it.IsShiny) : null))];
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
            await Chats.SayAsync(Game.Api, Path, Game.Me.TrainerName, text, _here);
            Draft = "";
            await LoadAsync();
        });
    }

    [RelayCommand]
    private async Task ReportAsync(ChatLine line)
    {
        if (line.IsMine || !await SureAsync("Report this message?", "The team of the game reads it. The other trainer does not see who reported it", "Report")) return;
        if (await RunAsync(() => Game.Api.PostAsync($"/messages/{line.One.Id}/report"))) Says.Short("Thank you. Somebody will read it");
    }
}
