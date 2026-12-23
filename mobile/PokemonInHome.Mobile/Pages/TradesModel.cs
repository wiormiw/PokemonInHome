using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class TradesModel(Game game) : ListModel(game)
{
    public override bool Wants(string news) => news is "Connected" or "TradeOffered" or "TradeCompleted" or "TradeClosed";

    public override async Task LoadAsync()
    {
        var trades = await Game.Api.GetAsync<Trades>("/trades");
        Head = trades.Open.Count > 0 ? "These wait for an answer" : "No offer is open";
        Rows = [.. trades.Open.Select(OpenRow), .. trades.Closed.Select(ClosedRow)];
    }

    private bool IsMine(Trade one) => one.Proposer == Game.Me.TrainerName;

    private Row RowOf(Trade one, string name, string about) => new(name, about,
        OnOpen: () => Shell.Current.GoToAsync("trade", new ShellNavigationQueryParameters { ["trade"] = one }),
        Pictures: [.. (IsMine(one) ? (ShownPokemon[])[one.Offered, one.Requested] : [one.Requested, one.Offered]).Select(it => new Shown(Sprite.Of(it.SpeciesId, it.IsShiny), IsOut: one.State is "Rejected" or "Cancelled"))]);

    private Row OpenRow(Trade one) => IsMine(one)
        ? RowOf(one, $"You asked {one.Recipient}", $"Your {Game.NameOf(one.Offered)} for {Game.NameOf(one.Requested)}")
        : RowOf(one, $"{one.Proposer} asks you", $"Your {Game.NameOf(one.Requested)} for {Game.NameOf(one.Offered)}");

    private Row ClosedRow(Trade one)
    {
        var (other, get, give) = IsMine(one) ? (one.Recipient, one.Requested, one.Offered) : (one.Proposer, one.Offered, one.Requested);
        return RowOf(one, other, one.State switch
        {
            "Accepted" => $"You got {Game.NameOf(get)} for {Game.NameOf(give)}",
            "Cancelled" => "The trade was called off",
            _ => IsMine(one) ? $"{other} kept {Game.NameOf(get)}" : $"You kept {Game.NameOf(give)}",
        });
    }

    [RelayCommand]
    private async Task StartAsync()
    {
        if (await Offers.FriendAsync(this, "Who do you trade with?", _ => true) is not { } name) return;
        await Offers.TradeAsync(this, name);
        var trouble = Trouble;
        await ReadAsync();
        Trouble ??= trouble;
    }
}
