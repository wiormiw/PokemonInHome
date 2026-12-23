using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class CatchModel(Game game, Encounters encounters) : Model(game)
{
    /// <summary>The way back from deep water and caves is the same tap, so all of them are open here.</summary>
    public static readonly string[] Places = ["Meadow", "Forest", "Shore", "Sea", "Mountain", "Cave", "Town"];

    private Encounter? _here;
    private bool _isRead;
    private bool _isBack;
    private Guid? _caught;

    public Func<Task> Appears { get; set; } = () => Task.CompletedTask;

    public Func<Task> Throws { get; set; } = () => Task.CompletedTask;

    /// <summary>True when it is caught.</summary>
    public Func<bool, Task> Ends { get; set; } = _ => Task.CompletedTask;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Scene), nameof(HasLight))]
    public partial string Place { get; set; } = Places[0];

    [ObservableProperty]
    public partial string Head { get; set; } = "Where do you want to look?";

    [ObservableProperty]
    public partial string Line { get; set; } = "Each place has its own Pokémon";

    [ObservableProperty]
    public partial string? Picture { get; set; }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsWalking), nameof(GoText), nameof(Scene), nameof(HasLight))]
    public partial bool IsMeeting { get; set; }

    public bool IsWalking => !IsMeeting;

    public string GoText => IsMeeting ? "Throw the ball" : "Look around";

    /// <summary>A legend is somewhere near.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Scene), nameof(HasLight))]
    public partial bool IsNear { get; set; }

    /// <summary>Nobody sees the sky in a cave.</summary>
    public bool HasLight => IsNear && !IsMeeting && Place != "Cave";

    private bool IsLegend => IsMeeting && Game.SpeciesOf(_here!.SpeciesId).Place is null;

    public string Scene => $"scene_{Place.ToLowerInvariant()}_{(HasLight || (IsLegend && Place != "Cave") ? "legend" : DateTime.Now.Hour is >= 6 and < 18 ? "day" : "night")}.png";

    public override bool Wants(string news) => false;

    public override async Task LoadAsync()
    {
        if (Game.Arrival is { } arrival)
        {
            Game.Arrival = null;
            if (!IsMeeting) (Head, Line, IsCaught) = (arrival.Head, arrival.Line, false);
        }

        if (_isRead)
        {
            if (!IsMeeting) await LookUpAsync();
            return;
        }

        // Android ends the app in a pocket when it needs the memory, and the time of a turn runs on. Only once: Back leaves the battle.
        if (!_isBack)
        {
            var record = await Game.Api.GetAsync<BattleRecord>("/battles");
            _isBack = true;
            if (record.Open.FirstOrDefault(one => one.State == "Active") is { } battle)
            {
                await Shell.Current.GoToAsync("battle", new ShellNavigationQueryParameters { ["id"] = battle.Id });
                return;
            }
        }

        Engine.AtPlace(Place);
        // One can still stand there, from the browser or from before a restart.
        if (await encounters.ActiveAsync() is { } found) await MeetAsync(found);
        else await LookUpAsync();
        _isRead = true;
    }

    [ObservableProperty]
    public partial bool IsCaught { get; set; }

    partial void OnPlaceChanged(string value) => Engine.AtPlace(value, HasLight);

    /// <summary>Each meeting can bring a legend near, or send it away.</summary>
    private async Task LookUpAsync()
    {
        IsNear = await encounters.IsLegendNearAsync();
        Engine.AtPlace(Place, HasLight, isNow: !IsCaught);
    }

    private Engine Engine => Game.Engine;

    [RelayCommand]
    private Task CardAsync() => Shell.Current.GoToAsync("card", new ShellNavigationQueryParameters { ["pokemon"] = _caught!.Value });

    [RelayCommand]
    private async Task LeaveAsync()
    {
        var wasLegend = IsLegend;
        Picture = null;
        IsMeeting = false;
        Engine.Sound("rustle");
        Engine.AtPlaceAgain();
        (Head, Line) = wasLegend ? ("The light is gone", "Look around, and maybe you see it again") : ($"{Name} watches you go", "Where do you want to look now?");
        await LookUpAsync();
    }

    [RelayCommand]
    private Task GoAsync() => RunAsync(IsMeeting ? ThrowAsync : LookAsync);

    [RelayCommand]
    private Task FollowAsync() => RunAsync(async () =>
    {
        IsCaught = false;
        Engine.Sound("rise");
        (Head, Line) = ("You follow the light", "Everything is quiet");
        try
        {
            await MeetAsync(await encounters.MeetLegendAsync(_here?.Id));
        }
        catch (ApiException error)
        {
            if (error.Code == "encounter.no_legend") await LookUpAsync();
            (Head, Line) = error.Code == "encounter.no_legend" ? ("The light is gone", "Look around, and maybe you see it again") : ("The light is weak", "It is still waiting");
            throw;
        }
    });

    private string Name => Game.NameOf(_here!.SpeciesId);

    private async Task LookAsync()
    {
        Picture = null;
        IsCaught = false;
        Engine.Sound("rustle");
        Engine.Bump();
        (Head, Line) = ("Something moves", "Do not make a noise");
        try
        {
            await MeetAsync(await encounters.LookAsync(Place));
        }
        catch (ApiException)
        {
            Engine.AtPlaceAgain();
            (Head, Line) = ("You lost the sound", "Look again");
            throw;
        }
    }

    private async Task MeetAsync(Encounter found)
    {
        _here = found;
        Picture = Sprite.Of(found.SpeciesId, found.IsShiny);
        IsMeeting = true;
        if (IsLegend)
        {
            IsNear = false;
            Engine.AtPlace(Place, isNow: false);
        }

        Engine.Meet(Game.SpeciesOf(found.SpeciesId), found.IsShiny);
        Engine.Sound(IsLegend ? "legend" : found.IsShiny ? "sparkle" : "rise");
        Head = found.IsShiny ? $"A shiny {Name}" : Name;
        Line = $"Level {found.Level}, {(found.InBox > 0 ? $"{found.InBox} in your box" : "not in your box")}";
        await Appears();
    }

    /// <summary>The song of the catch, until the player looks again or it was long enough.</summary>
    private async void Celebrate(Guid at)
    {
        Engine.Caught();
        await Task.Delay(TimeSpan.FromSeconds(9));
        if (_here!.Id == at) Engine.AtPlaceAgain();
    }

    private async Task ThrowAsync()
    {
        var at = _here!;
        var answer = encounters.ThrowAsync(at);
        (Head, Line) = ("Come on", "The ball moves");
        await Throws();
        ThrowResult result;
        try
        {
            result = await answer;
        }
        catch (ApiException)
        {
            await Ends(false);
            (Head, Line) = (Name, "Nobody knows if the ball arrived. Throw again");
            throw;
        }

        var isCaught = result.Outcome == "Caught";
        var wasLegend = IsLegend;
        Engine.Sound(isCaught ? "caught" : result.Outcome is "Missed" or "Lost" ? "free" : "fled");
        if (isCaught) Celebrate(at.Id);
        await Ends(isCaught);
        HapticFeedback.Default.Perform(isCaught ? HapticFeedbackType.LongPress : HapticFeedbackType.Click);
        IsMeeting = result.Outcome is "Missed" or "Lost";
        if (!IsMeeting) Picture = null;
        if (!IsMeeting && !isCaught) Engine.AtPlaceAgain();
        _caught = result.PokemonId;
        IsCaught = isCaught && _caught is not null;
        (Head, Line) = result.Outcome switch
        {
            "Caught" => ($"{Name} is yours", "It waits for you in your box"),
            "Missed" => ($"{Name} came out again", "Throw one more"),
            "Lost" => ("The ball did not arrive", $"{Name} is still here"),
            _ when wasLegend => ("The light is gone", "Look around, and maybe you see it again"),
            _ => ($"{Name} ran away", "There are more of them"),
        };
        if (!IsMeeting) await LookUpAsync();
    }
}
