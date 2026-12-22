using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class PokemonModel(Game game) : Model(game), IQueryAttributable
{
    private Owned _one = null!;

    [ObservableProperty]
    public partial string? Picture { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string About { get; set; } = "";

    [ObservableProperty]
    public partial string Story { get; set; } = "";

    public override bool Wants(string news) => false;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _one = (Owned)query["one"];
        var species = Game.SpeciesOf(_one.SpeciesId);
        Picture = Sprite.Of(_one.SpeciesId, _one.IsShiny);
        Name = Game.NameOf(_one.SpeciesId, _one.Nickname);
        About = $"{(_one.IsShiny ? "Shiny " : "")}{species.Name}, level {_one.Level}, {species.Type1}{(species.Type2 is { } second ? $" and {second}" : "")}";
        Story = $"{_one.Nature.Name} by nature. {_one.OriginalTrainer} caught it on {_one.CaughtAt.LocalDateTime.ToString("D", CultureInfo.CurrentCulture)}";
    }

    [RelayCommand]
    private async Task RenameAsync()
    {
        var name = await Screen.DisplayPromptAsync("A new name", "Leave it empty for its own name", "Save", "Cancel", maxLength: 20, initialValue: _one.Nickname ?? "");
        if (name is null) return;
        name = name.Trim().Length == 0 ? null : name.Trim();
        if (!await RunAsync(() => Game.Api.PutAsync($"/pokemon/{_one.Id}/nickname", new NicknameRequest(name)))) return;
        _one = _one with { Nickname = name };
        Name = Game.NameOf(_one.SpeciesId, name);
    }

    [RelayCommand]
    private async Task GiveAsync()
    {
        string[] friends = [];
        if (!await RunAsync(async () => friends = [.. (await Game.Api.GetAsync<List<Friend>>("/friends")).Where(one => one.State == "Friend").Select(one => one.TrainerName)])) return;
        if (friends.Length == 0)
        {
            Trouble = "Find a friend first";
            return;
        }
        var to = await Screen.DisplayActionSheetAsync($"Who gets {Name}?", "Cancel", null, friends);
        if (!friends.Contains(to) || !await SureAsync($"Give {Name} to {to}?", "You do not get it back", "Give it")) return;
        if (await RunAsync(() => Game.Api.PostAsync($"/pokemon/{_one.Id}/gift", new TrainerRequest(to)))) await AwayAsync($"{to} has it now");
    }

    [RelayCommand]
    private async Task ReleaseAsync()
    {
        if (!await SureAsync($"Let {Name} go?", "It goes back to the wild, and you cannot undo this", "Let it go")) return;
        if (await RunAsync(() => Game.Api.DeleteAsync($"/pokemon/{_one.Id}"))) await AwayAsync($"Goodbye, {Name}");
    }

    private static Task AwayAsync(string words)
    {
        Says.Short(words);
        return Shell.Current.GoToAsync("..");
    }
}
