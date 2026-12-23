using CommunityToolkit.Mvvm.ComponentModel;

namespace PokemonInHome.Phone;

/// <summary>The state of one screen. It asks one thing at a time, and shows the refusal of the server.</summary>
public abstract partial class Model(Game game) : ObservableObject
{
    private readonly Turns _turns = new();

    public Game Game { get; } = game;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsFree))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasTrouble))]
    public partial string? Trouble { get; set; }

    public bool IsFree => !IsBusy;

    public bool HasTrouble => Trouble is not null;

    /// <summary>Each time that the screen appears.</summary>
    public virtual Task LoadAsync() => Task.CompletedTask;

    /// <summary>Live news while the screen is open.</summary>
    public virtual bool Wants(string news) => news == "Connected";

    public Task<bool> ReadAsync() => _turns.ReadAsync(() => TryAsync(LoadAsync));

    /// <summary>False when it did not work, and then the words are on the screen.</summary>
    public Task<bool> RunAsync(Func<Task> what) => _turns.AskAsync(() => TryAsync(what));

    private async Task<bool> TryAsync(Func<Task> what)
    {
        IsBusy = true;
        Trouble = null;
        try
        {
            await what();
            return true;
        }
        catch (ApiException error)
        {
            Trouble = error.Message;
            return false;
        }
        catch (Exception error)
        {
            // A mistake in the app. The screen stays usable, and the log of the phone has the reason.
            Android.Util.Log.Error("PokemonInHome", error.ToString());
            Trouble = "Something went wrong in the app. Try it again";
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
