namespace PokemonInHome.Phone.Pages;

public sealed class TradesModel(Game game) : ListModel(game)
{
    public override bool Wants(string news) => news is "Connected" or "TradeOffered" or "TradeCompleted" or "TradeClosed";

    public override async Task LoadAsync()
    {
        var trades = await Game.Api.GetAsync<Trades>("/trades");
        Head = trades.Open.Count > 0 ? "These wait for an answer" : "No offer is open. Choose a friend to start one";
        Rows = [.. trades.Open.Select(OpenRow), .. trades.Closed.Select(ClosedRow)];
    }

    private bool IsMine(Trade one) => one.Proposer == Game.Me.TrainerName;

    private string About(ShownPokemon one) => $"{Game.NameOf(one)}, level {one.Level}";

    private Row OpenRow(Trade one) => IsMine(one)
        ? new($"You asked {one.Recipient}", $"{About(one.Requested)}, for your {About(one.Offered)}", No: "Take it back", OnNo: () => AskAsync(() => AnswerAsync(one, "cancel")))
        : new($"{one.Proposer} asks you", $"You get {About(one.Offered)}. You give {About(one.Requested)}", "Trade", () => AcceptAsync(one), "No", () => AskAsync(() => AnswerAsync(one, "reject")));

    private Task AnswerAsync(Trade one, string how) => Game.Api.PostAsync($"/trades/{one.Id}/{how}");

    private async Task AcceptAsync(Trade one)
    {
        if (await SureAsync($"Give {Game.NameOf(one.Requested)}?", "Both change their home at once, and you cannot undo this", "Trade"))
            await AskAsync(() => AnswerAsync(one, "accept"), $"{Game.NameOf(one.Offered)} is in your box");
    }

    private Row ClosedRow(Trade one)
    {
        var (other, get, give) = IsMine(one) ? (one.Recipient, one.Requested, one.Offered) : (one.Proposer, one.Offered, one.Requested);
        return new(other, one.State switch
        {
            "Accepted" => $"You got {Game.NameOf(get)} for {Game.NameOf(give)}",
            "Cancelled" => "The trade was called off",
            _ => IsMine(one) ? $"{other} kept {Game.NameOf(get)}" : $"You kept {Game.NameOf(give)}",
        });
    }
}
