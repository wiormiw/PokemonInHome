namespace PokemonInHome.Phone.Pages;

/// <summary>The ball of the splash screen drops into the world, and one that you met before comes out.</summary>
public partial class StartPage : GamePage
{
    private readonly StartModel _model;

    public StartPage(Game game) : base(new StartModel(game))
    {
        InitializeComponent();
        _model = (StartModel)Model;
        Scene.Source = $"scene_{Random.Shared.GetItems(["meadow", "forest", "shore", "mountain"], 1)[0]}_{(DateTime.Now.Hour is >= 6 and < 18 ? "day" : "night")}.png";
        Friend.Name = KnownOne();
        Loaded += async (_, _) =>
        {
            await PlayAsync();
            _model.Scene.TrySetResult();
        };
    }

    /// <summary>This scene has a ball already.</summary>
    public override bool HasBall => false;

    private void Skip(object? sender, TappedEventArgs e) => _model.Scene.TrySetResult();

    /// <summary>A picture that the phone has already. The first time there is none, and the ball comes alone.</summary>
    private static string? KnownOne()
    {
        var folder = new DirectoryInfo(Path.Combine(FileSystem.CacheDirectory, "sprites"));
        var files = folder.Exists ? folder.GetFiles("*.png") : [];
        return files.Length == 0 ? null : files[Random.Shared.Next(files.Length)].Name;
    }

    private async Task PlayAsync()
    {
        var engine = Model.Game.Engine;
        const double ground = 150;
        await Task.Delay(200);
        _ = Scene.FadeToAsync(1, 500);
        await Ball.TranslateToAsync(0, -60, 220, Easing.CubicOut);
        foreach (var (up, down) in ((double, uint)[])[(-60, 300), (70, 200), (120, 130)])
        {
            await Ball.TranslateToAsync(0, ground, down, Easing.CubicIn);
            engine.Sound("wobble");
            _ = Ball.RelRotateToAsync(120, down);
            if (up < 120) await Ball.TranslateToAsync(0, up + 60, down, Easing.CubicOut);
            else await Ball.TranslateToAsync(0, ground - 12, 70, Easing.CubicOut);
        }
        await Ball.TranslateToAsync(0, ground, 70, Easing.CubicIn);
        await Ball.RotateToAsync(360, 120);
        await Task.Delay(120);

        engine.Sound("free");
        Light.Opacity = .85;
        _ = Light.FadeToAsync(0, 420);
        if (Friend.Name is not null)
        {
            _ = Ball.FadeToAsync(0, 160);
            (Friend.Scale, Friend.Opacity, Friend.TranslationY) = (.2, 1, ground);
            await Task.WhenAll(Friend.ScaleToAsync(1.08, 260, Easing.CubicOut), Friend.TranslateToAsync(0, 40, 260, Easing.CubicOut));
            await Task.WhenAll(Friend.ScaleToAsync(1, 160), Friend.TranslateToAsync(0, 90, 180, Easing.CubicIn));
        }
        Logo.TranslationY = -120;
        _ = Logo.FadeToAsync(1, 160);
        await Logo.TranslateToAsync(0, 0, 480, Easing.BounceOut);
        engine.Sound("sparkle");
        await Task.Delay(700);
    }
}
