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

    /// <summary>Dark to the bottom of the screen in both themes.</summary>
    protected virtual bool IsNight => false;

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // The buttons of the bar come after the binding context, and do not take it by themselves.
        foreach (var item in ToolbarItems) item.BindingContext = Model;
        // Without this a screen on top of another one shows the menu, and not the way back.
        // shortcut: MAUI shows the menu icon again after a return from the background, but it still goes back. Do not set Shell.FlyoutIcon for it: that crashes.
        if (!Shell.GetTabBarIsVisible(this)) Shell.SetBackButtonBehavior(this, new BackButtonBehavior { IconOverride = "back.png" });
        Dress();
        Model.Game.Heard += Hear;
        _ = Model.ReadAsync();
    }

    /// <summary>The theme can change while the page is open.</summary>
    public void Dress()
    {
        MainActivity.Bars(isClockDark: false, areButtonsDark: !Shell.GetTabBarIsVisible(this) && !IsNight && Application.Current!.RequestedTheme != AppTheme.Dark);
    }

    /// <summary>Nobody leaves a boat on its way.</summary>
    protected override bool OnBackButtonPressed() => Model.Game.Engine.IsAway || base.OnBackButtonPressed();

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
