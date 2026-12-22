using CommunityToolkit.Mvvm.ComponentModel;

namespace PokemonInHome.Phone;

/// <summary>The state of one screen. It asks one thing at a time, and shows the refusal of the server.</summary>
public abstract partial class Model(Game game) : ObservableObject
{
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

    /// <summary>False when it did not work, and then the words are on the screen.</summary>
    public async Task<bool> RunAsync(Func<Task> what)
    {
        if (IsBusy) return false;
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
        finally
        {
            IsBusy = false;
        }
    }

    protected static Page Screen => Shell.Current.CurrentPage;

    protected static Task<bool> SureAsync(string title, string words, string yes) => Screen.DisplayAlertAsync(title, words, yes, "No");
}
