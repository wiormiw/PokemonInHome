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
        var name = await Ask.TextAsync("A new name", "Leave it empty for its own name", "Nickname", "Save", 20, _one.Nickname ?? "", Picture);
        if (name is null) return;
        name = name.Length == 0 ? null : name;
        if (!await RunAsync(() => Game.Api.PutAsync($"/pokemon/{_one.Id}/nickname", new NicknameRequest(name)))) return;
        _one = _one with { Nickname = name };
        Name = Game.NameOf(_one.SpeciesId, name);
    }

    [RelayCommand]
    private Task CardAsync() => Shell.Current.GoToAsync("card", new ShellNavigationQueryParameters { ["pokemon"] = _one.Id });

    [RelayCommand]
    private async Task GiveAsync()
    {
        if (await Offers.FriendAsync(this, $"Who gets {Name}?", _ => true, Picture) is not { } to) return;
        if (!await Ask.SureAsync($"Give {Name} to {to}?", "You do not get it back", "Give it", Picture)) return;
        if (await RunAsync(() => Game.Api.PostAsync($"/pokemon/{_one.Id}/gift", new TrainerRequest(to)))) await AwayAsync($"{to} has it now");
    }

    [RelayCommand]
    private async Task ReleaseAsync()
    {
        if (!await Ask.SureAsync($"Let {Name} go?", "It goes back to the wild, and you cannot undo this", "Let it go", Picture)) return;
        if (await RunAsync(() => Game.Api.DeleteAsync($"/pokemon/{_one.Id}"))) await AwayAsync($"Goodbye, {Name}");
    }

    private static Task AwayAsync(string words)
    {
        Says.Short(words);
        return Shell.Current.GoToAsync("..");
    }
}
