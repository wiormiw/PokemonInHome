namespace PokemonInHome.Phone;

/// <summary>What all screens share: the player, the Pokédex and the news.</summary>
public sealed class Game
{
    private readonly GameNews _news;
    private Dictionary<int, Species> _species = [];
    private HashSet<Guid> _gifts = [];
    private int _catches;

    public Game(ApiClient api, GameNews news, Engine engine)
    {
        Engine = engine;
        Api = api;
        _news = news;
        news.Heard += (what, id) => MainThread.BeginInvokeOnMainThread(() => _ = HearAsync(what, id));
    }

    public ApiClient Api { get; }

    /// <summary>The battle that I asked for, until there is an answer.</summary>
    public Guid? Asked { get; set; }

    /// <summary>The first words in a new region. Catch says them once.</summary>
    public (string Head, string Line)? Arrival { get; set; }

    public Engine Engine { get; }

    /// <summary>In the order of the Pokédex.</summary>
    public IReadOnlyCollection<Species> Species => _species.Values;

    public ImageSource FaceOf(Friend one) => Engine.Face(one.TrainerId, one.Look);

    public Passport Me { get; private set; } = null!;

    /// <summary>The name of the message, on the thread of the screen.</summary>
    public event Action<string>? Heard;

    /// <summary>Reads what every screen needs. False without a session.</summary>
    public async Task<bool> EnterAsync()
    {
        if (await Api.SessionAsync() is not { } session) return false;
        var species = Api.GetAsync<List<Species>>("/species");
        var gifts = Api.GetAsync<List<Gift>>("/gifts");
        await Task.WhenAll(ReadMeAsync(), species, gifts);
        _species = species.Result.ToDictionary(one => one.Id);
        _gifts = [.. gifts.Result.Select(one => one.Id)];
        _ = _news.StartAsync(session.Server);
        return true;
    }

    public async Task ReadMeAsync() => Me = await Api.GetAsync<Passport>("/passport");

    public Task LeaveAsync() => _news.StopAsync();

    public Species SpeciesOf(int id) => _species[id];

    public string NameOf(int speciesId, string? nickname = null) => nickname ?? _species.GetValueOrDefault(speciesId)?.Name ?? "Pokémon";

    public string NameOf(ShownPokemon one) => (one.IsShiny ? "shiny " : "") + NameOf(one.SpeciesId, one.Nickname);

    public async Task ReadAnswerAsync()
    {
        if (Asked is { } battle) await AnsweredAsync(await Api.GetAsync<Battle>($"/battles/{battle}"));
    }

    /// <summary>The time of the first turn runs already, so a yes opens the battle.</summary>
    private async Task AnsweredAsync(Battle battle)
    {
        // Two messages can come at once.
        if (battle.State == "Pending" || Asked != battle.Id) return;
        Asked = null;
        if (battle.State != "Active")
        {
            if (BattleRules.NewsOf(battle, Me.TrainerName) is { } words) Says.Short(words);
            return;
        }
        Says.Short($"{battle.Opponent.Trainer} said yes");
        if (Shell.Current is { Navigation.ModalStack.Count: 0 } shell) await shell.GoToAsync("battle", new ShellNavigationQueryParameters { ["id"] = battle.Id });
    }

    private async Task HearAsync(string what, Guid? id)
    {
        // The ball still shakes on another device of the player, for example in the browser. Nobody wants to know the end before it.
        // The meeting is news too. Its answer would already have the catch, so the last news counts.
        if (what == "PokedexChanged")
        {
            var turn = ++_catches;
            await Task.Delay(TimeSpan.FromSeconds(4));
            if (turn != _catches) return;
        }

        Heard?.Invoke(what);
        try
        {
            switch (what)
            {
                case "GiftReceived":
                    foreach (var gift in await Api.GetAsync<List<Gift>>("/gifts"))
                        if (_gifts.Add(gift.Id)) Says.Short($"{gift.From} gave you {(gift.IsShiny ? "a shiny " : "")}{NameOf(gift.SpeciesId)}");
                    break;
                case "BattleChallenged":
                    Says.Short(BattleRules.NewsOf(await Api.GetAsync<Battle>($"/battles/{id}"), Me.TrainerName) ?? "Somebody wants to battle with you");
                    break;
                case "BattleChanged" or "Connected":
                    await ReadAnswerAsync();
                    break;
                case "TradeOffered":
                    Says.Short("You have a new trade offer");
                    break;
            }
        }
        catch (ApiException)
        {
            // The gift is in the box also without these words.
        }
    }
}
