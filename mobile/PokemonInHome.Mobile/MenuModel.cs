using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone;

/// <summary>The menu at the side of the game.</summary>
public sealed partial class MenuModel(Game game) : ObservableObject
{
    private Passport _me = game.Me;

    [ObservableProperty]
    public partial ImageSource? Face { get; set; } = game.Engine.Face(game.Me.TrainerId, game.Me.Look);

    [ObservableProperty]
    public partial string Name { get; set; } = game.Me.TrainerName;

    [ObservableProperty]
    public partial string About { get; set; } = game.Me.Region;

    public async Task ReadAsync()
    {
        if (_me != game.Me) Face = game.Engine.Face((_me = game.Me).TrainerId, _me.Look);
        try
        {
            var caught = (await game.Api.GetAsync<Pokedex>("/pokedex")).Entries.Count(one => one.CaughtAt is not null);
            About = $"In {game.Me.Region}, {caught} of {game.Species.Count} caught";
        }
        catch (ApiException)
        {
            // The menu works without the number.
        }
    }

    [RelayCommand]
    private static async Task GoAsync(string route)
    {
        Shell.Current.FlyoutIsPresented = false;
        await Shell.Current.GoToAsync(route);
    }
}
