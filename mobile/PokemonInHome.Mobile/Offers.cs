namespace PokemonInHome.Phone;

/// <summary>What starts from a friend, a chat or a battle: the same steps everywhere.</summary>
internal static class Offers
{
    public static async Task TradeAsync(Model model, string name)
    {
        if (await Pages.PickPage.AskAsync(model.Game, $"The box of {name}", "Which one would you like to have?", 1, name) is not [var get]) return;
        if (await Pages.PickPage.AskAsync(model.Game, "What do you give?", $"{name} gets it for {get.Name}", 1) is not [var give]) return;
        if (await model.RunAsync(() => model.Game.Api.PostAsync("/trades", new TradeRequest(give.One.Id, get.One.Id)))) Says.Short($"{name} knows about it now");
    }

    public static async Task BattleAsync(Model model, string name)
    {
        if (await TeamAsync(model.Game, name) is not { } team) return;
        var game = model.Game;
        await model.RunAsync(async () =>
        {
            game.Asked = (await game.Api.PostAsync<Created>("/battles", new ChallengeRequest(name, team))).Id;
            // The answer can be there already, and its news came before the app knew the id.
            await game.ReadAnswerAsync();
            if (game.Asked is not null) Says.Short($"{name} has 5 minutes to answer");
        });
    }

    /// <summary>Up to three of mine, with the last team already chosen.</summary>
    public static async Task<IReadOnlyList<Guid>?> TeamAsync(Game game, string other)
    {
        IReadOnlyList<Guid> last = [];
        try
        {
            last = (await game.Api.GetAsync<BattleRecord>("/battles")).LastTeam;
        }
        catch (ApiException)
        {
            // Then the player chooses all of them.
        }
        return (await Pages.PickPage.AskAsync(game, "Choose your team", $"One to three against {other}. The first one goes first", BattleRules.MaxTeam, last: last))?.Select(one => one.One.Id).ToList();
    }

    public static async Task<string?> FriendAsync(Model model, string head, Func<Friend, bool> isRight, string? picture = null)
    {
        List<Friend> friends = [];
        if (!await model.RunAsync(async () => friends = [.. (await model.Game.Api.GetAsync<List<Friend>>("/friends")).Where(one => one.State == "Friend" && isRight(one))])) return null;
        if (friends.Count > 0) return await Ask.OneAsync(head, null, [.. friends.Select(one => new Choice(one.TrainerName))], picture);
        model.Trouble = "There is no friend for this yet";
        return null;
    }
}
