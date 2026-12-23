using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone;

/// <summary>A question on a sheet from below, in the look of the game. The dialogs of Android look like another app.</summary>
public partial class Ask : ContentPage
{
    private readonly TaskCompletionSource<Choice?> _answer = new();

    private Ask(string head, string? words, string leave, IReadOnlyList<Choice> choices, string? picture = null, ImageSource? face = null, (string Name, int Longest, string Text)? field = null)
    {
        (Head, Words, Picture, Face) = (head, words, picture, face);
        if (field is var (name, longest, text)) (FieldName, Longest, Text) = (name, longest, text);
        Choices = [.. choices.Append(new Choice(leave)).Select((one, i) => one with { Command = new RelayCommand(() => _answer.TrySetResult(i == choices.Count ? null : choices[i])) })];
        BindingContext = this;
        InitializeComponent();
    }

    public string Head { get; }

    public string? Words { get; }

    public bool HasWords => Words is not null;

    public string? Picture { get; }

    public bool HasPicture => Picture is not null;

    public ImageSource? Face { get; }

    public bool HasFace => Face is not null;

    public string? FieldName { get; }

    public bool HasField => FieldName is not null;

    public int Longest { get; } = int.MaxValue;

    public string Text { get; set; } = "";

    public IReadOnlyList<Choice> Choices { get; }

    /// <summary>The chosen one, or null when the player goes back.</summary>
    public static async Task<string?> OneAsync(string head, string? words, IReadOnlyList<Choice> choices, string? picture = null, ImageSource? face = null) =>
        (await new Ask(head, words, "Close", choices, picture, face).OpenAsync())?.Text;

    public static async Task<bool> SureAsync(string head, string words, string yes, string? picture = null, bool isDanger = true, string no = "No") =>
        await new Ask(head, words, no, [new Choice(yes, IsDanger: isDanger, IsMain: !isDanger)], picture).OpenAsync() is not null;

    /// <summary>What the player wrote, or null.</summary>
    public static async Task<string?> TextAsync(string head, string? words, string field, string yes, int longest, string text = "", string? picture = null)
    {
        var sheet = new Ask(head, words, "Cancel", [new Choice(yes, IsMain: true)], picture, field: (field, longest, text));
        return await sheet.OpenAsync() is null ? null : sheet.Text.Trim();
    }

    protected override bool OnBackButtonPressed()
    {
        _answer.TrySetResult(null);
        return true;
    }

    private async Task<Choice?> OpenAsync()
    {
        var navigation = Shell.Current.Navigation;
        await navigation.PushModalAsync(this, animated: false);
        Sheet.TranslationY = 80;
        await Task.WhenAll(Shade.FadeToAsync(.6, 160), Sheet.FadeToAsync(1, 160), Sheet.TranslateToAsync(0, 0, 220, Easing.CubicOut));
        if (HasField) Write.Focus();
        var answer = await _answer.Task;
        if (HasField) Write.Unfocus();
        await Task.WhenAll(Shade.FadeToAsync(0, 120), Sheet.FadeToAsync(0, 120), Sheet.TranslateToAsync(0, 60, 140, Easing.CubicIn));
        await navigation.PopModalAsync(animated: false);
        return answer;
    }

    private void Leave(object? sender, TappedEventArgs e) => _answer.TrySetResult(null);

    private void Done(object? sender, EventArgs e) => Choices[0].Command!.Execute(null);
}
