namespace PokemonInHome.Phone;

/// <summary>What all screens share: the player, the Pokédex and the news.</summary>
public sealed class Game
{
    private readonly GameNews _news;
    private Dictionary<int, Species> _species = [];
    private HashSet<Guid> _gifts = [];

    public Game(ApiClient api, GameNews news)
    {
        Api = api;
        _news = news;
        news.Heard += what => MainThread.BeginInvokeOnMainThread(() => _ = HearAsync(what));
    }

    public ApiClient Api { get; }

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

    private async Task HearAsync(string what)
    {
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
                    Says.Short("Somebody wants to battle with you");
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
