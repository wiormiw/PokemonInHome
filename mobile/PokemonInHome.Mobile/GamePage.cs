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

    /// <summary>A ball rolls in the corner while something is on its way.</summary>
    public virtual bool HasBall => true;

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // The buttons of the bar come after the binding context, and do not take it by themselves.
        foreach (var item in ToolbarItems) item.BindingContext = Model;
        // Without this a screen on top of another one shows the menu, and not the way back.
        if (!Shell.GetTabBarIsVisible(this)) Shell.SetBackButtonBehavior(this, new BackButtonBehavior { IconOverride = "back.png" });
        MainActivity.Clock(isDark: false);
        Model.Game.Heard += Hear;
        _ = Model.ReadAsync();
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
        await Model.ReadAsync();
    }
}
