using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class SignInModel(Game game) : Model(game)
{
    public static readonly string[] Regions = ["Kanto", "Johto", "Hoenn"];

    /// <summary>False while the app looks if somebody is signed in.</summary>
    [ObservableProperty]
    public partial bool IsReady { get; set; }

    /// <summary>There is a session, but no answer.</summary>
    [ObservableProperty]
    public partial bool IsStuck { get; set; }

    [ObservableProperty]
    public partial string Server { get; set; } = Preferences.Get("server", "http://localhost:5080");

    [ObservableProperty]
    public partial string Email { get; set; } = "";

    [ObservableProperty]
    public partial string Password { get; set; } = "";

    [ObservableProperty]
    public partial string TrainerName { get; set; } = "";

    [ObservableProperty]
    public partial string Hometown { get; set; } = Regions[0];

    [ObservableProperty, NotifyPropertyChangedFor(nameof(GoText), nameof(OtherText), nameof(PasswordLabel))]
    public partial bool IsNew { get; set; }

    public string GoText => IsNew ? "Start the adventure" : "Go on";

    public string OtherText => IsNew ? "I have an account" : "I am new here";

    public string PasswordLabel => IsNew ? "Password, 10 characters or more" : "Password";

    public override async Task LoadAsync()
    {
        IsStuck = await Game.Api.SessionAsync() is not null;
        IsReady = !IsStuck;
        if (!IsStuck) return;
        if (await Game.EnterAsync()) App.Show<AppShell>();
    }

    private static App App => (App)Application.Current!;

    [RelayCommand]
    private Task AgainAsync() => RunAsync(LoadAsync);

    [RelayCommand]
    private void Other() => IsNew = !IsNew;

    [RelayCommand]
    private Task GoAsync() => RunAsync(async () =>
    {
        var server = ServerAddress.Parse(Server) ?? throw new ApiException(0, "", "This address needs https, or a server at home");
        if (string.IsNullOrWhiteSpace(Email) || Password.Length == 0) throw new ApiException(0, "", "Fill in your email and your password");
        Preferences.Set("server", server);
        if (IsNew) await Game.Api.RegisterAsync(server, new RegisterRequest(Email.Trim(), Password, TrainerName.Trim(), Hometown));
        // From here the account exists, so a second try only signs in.
        IsNew = false;
        await Game.Api.SignInAsync(server, Email.Trim(), Password);
        Password = "";
        if (await Game.EnterAsync()) App.Show<AppShell>();
    });
}
