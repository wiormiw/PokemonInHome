using PokemonInHome.Phone.Pages;

namespace PokemonInHome.Phone;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => fonts.AddFont("DotGothic16.ttf", "Pixel").AddFont("PressStart2P.ttf", "Big"))
            .ConfigureMauiHandlers(handlers => handlers.AddHandler<Sprite, SpriteHandler>().AddHandler<Button, PixelButtonHandler>());

        Frames.Use();

        builder.Services
            .AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(20) })
            .AddSingleton<ISessionStore, PhoneStore>()
            .AddSingleton<ApiClient>()
            .AddSingleton<Encounters>()
            .AddSingleton<GameNews>()
            .AddSingleton<SpriteFiles>()
            .AddSingleton<Engine>()
            .AddSingleton<Game>()
            .AddTransient<SignInPage>()
            .AddTransient<AppShell>()
            .AddTransient<CatchPage>()
            .AddTransient<BoxPage>()
            .AddTransient<PokemonPage>()
            .AddTransient<FriendsPage>()
            .AddTransient<ChatPage>()
            .AddTransient<BattlesPage>()
            .AddTransient<BattlePage>()
            .AddTransient<TradesPage>()
            .AddTransient<StartPage>()
            .AddTransient<TradePage>()
            .AddTransient<BattleLogPage>()
            .AddTransient<CardPage>()
            .AddTransient<PokedexPage>()
            .AddTransient<LookPage>()
            .AddTransient<PassportPage>()
            .AddTransient<SettingsPage>()
            .AddTransient<BlockedPage>();
        return builder.Build();
    }
}
