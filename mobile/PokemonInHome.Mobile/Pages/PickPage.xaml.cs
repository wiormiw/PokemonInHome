namespace PokemonInHome.Phone.Pages;

/// <summary>Choose one Pokémon, or a team in its order.</summary>
public partial class PickPage : GamePage
{
    private readonly PickModel _model;

    private PickPage(PickModel model) : base(model)
    {
        _model = model;
        InitializeComponent();
    }

    /// <summary>The chosen ones, or null when the player goes back. The box is mine without a trainer.</summary>
    public static async Task<IReadOnlyList<Kin>?> AskAsync(Game game, string head, string line, int max, string? trainer = null, IReadOnlyList<Guid>? last = null)
    {
        var model = new PickModel(game, head, line, max, trainer, last ?? []);
        await Shell.Current.Navigation.PushModalAsync(new PickPage(model));
        var team = await model.Answer;
        await Shell.Current.Navigation.PopModalAsync();
        return team;
    }

    protected override bool OnBackButtonPressed()
    {
        _model.BackCommand.Execute(null);
        return true;
    }
}
