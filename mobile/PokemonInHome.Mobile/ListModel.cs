using CommunityToolkit.Mvvm.ComponentModel;

namespace PokemonInHome.Phone;

/// <summary>A screen that is one list with a line above it.</summary>
public abstract partial class ListModel(Game game) : Model(game)
{
    [ObservableProperty]
    public partial IReadOnlyList<Row> Rows { get; set; } = [];

    [ObservableProperty]
    public partial string Head { get; set; } = "";

    /// <summary>What to do when the list is empty.</summary>
    [ObservableProperty]
    public partial string Empty { get; set; } = "";

    /// <summary>Asks the server for something, and then reads the list again. Also after a refusal: somebody else can be the reason.</summary>
    protected async Task AskAsync(Func<Task> what, string? words = null)
    {
        var isDone = await RunAsync(what);
        if (isDone && words is not null) Says.Short(words);
        var trouble = Trouble;
        await ReadAsync();
        Trouble ??= trouble;
    }
}
