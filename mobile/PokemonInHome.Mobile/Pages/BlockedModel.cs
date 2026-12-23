namespace PokemonInHome.Phone.Pages;

public sealed class BlockedModel(Game game) : ListModel(game)
{
    public override async Task LoadAsync()
    {
        var names = await Game.Api.GetAsync<List<string>>("/blocks");
        Head = "They cannot ask you for anything, and you cannot write to each other";
        Empty = "You blocked nobody. To block a trainer, open them in your friends";
        Rows = [.. names.Select(name => new Row(name, "Does not hear that you blocked them", "Unblock", () => AskAsync(() => Game.Api.DeleteAsync($"/blocks/{Uri.EscapeDataString(name)}"), $"{name} can ask you again")))];
    }
}
