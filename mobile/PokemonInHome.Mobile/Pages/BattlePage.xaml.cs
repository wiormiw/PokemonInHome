namespace PokemonInHome.Phone.Pages;

public partial class BattlePage : GamePage
{
    public BattlePage(Game game) : base(new BattleModel(game))
    {
        InitializeComponent();
        ((BattleModel)Model).Strikes = StrikeAsync;
    }

    private async Task StrikeAsync(bool isMine, bool isHit, string sound)
    {
        var (from, to, way) = isMine ? (Mine, Its, 1) : (Its, Mine, -1);
        await from.TranslateToAsync(26 * way, -12 * way, 140, Easing.CubicIn);
        Model.Game.Engine.Sound(sound);
        await from.TranslateToAsync(0, 0, 160, Easing.CubicOut);
        if (!isHit) return;
        foreach (var far in (int[])[9, -8, 5, 0]) await to.TranslateToAsync(far, 0, 60);
    }

    protected override void OnDisappearing()
    {
        ((BattleModel)Model).IsAway = true;
        Model.Game.Engine.AtPlaceAgain();
        base.OnDisappearing();
    }
}
