namespace PokemonInHome.Phone;

/// <summary>A screen that reads again when it appears, and when there is news about it.</summary>
public abstract class GamePage : ContentPage
{
    protected GamePage(Model model)
    {
        BindingContext = Model = model;
        ControlTemplate = (ControlTemplate)Application.Current!.Resources["Screen"];
        SafeAreaEdges = SafeAreaEdges.All;
    }

    public Model Model { get; }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // The buttons of the bar come after the binding context, and do not take it by themselves.
        foreach (var item in ToolbarItems) item.BindingContext = Model;
        MainActivity.Clock(isDark: Shell.Current is null && Application.Current!.RequestedTheme != AppTheme.Dark);
        Model.Game.Heard += Hear;
        _ = Model.RunAsync(Model.LoadAsync);
    }

    protected override void OnDisappearing()
    {
        Model.Game.Heard -= Hear;
        base.OnDisappearing();
    }

    private async void Hear(string news)
    {
        if (!Model.Wants(news)) return;
        // Something else is on its way. The news is about what comes after it.
        while (Model.IsBusy) await Task.Delay(100);
        await Model.RunAsync(Model.LoadAsync);
    }
}
