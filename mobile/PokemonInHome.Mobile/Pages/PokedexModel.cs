using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class PokedexModel(Game game) : Model(game)
{
    private const string World = "World";

    public static readonly string[] Regions = [.. SignInModel.Regions, World];

    private Dictionary<int, PokedexEntry> _known = [];

    [ObservableProperty]
    public partial string Region { get; set; } = game.Me.Region;

    [ObservableProperty]
    public partial string Count { get; set; } = "";

    [ObservableProperty]
    public partial ObservableCollection<DexTile> Entries { get; set; } = [];

    public override bool Wants(string news) => news is "Connected" or "PokedexChanged";

    public override async Task LoadAsync()
    {
        _known = (await Game.Api.GetAsync<Pokedex>("/pokedex")).Entries.ToDictionary(one => one.SpeciesId);
        Show();
    }

    partial void OnRegionChanged(string value) => Show();

    private void Show()
    {
        Species[] all = [.. Game.Species.Where(one => Region == World || one.Region == Region)];
        Count = $"{all.Count(IsCaught)} of {all.Length} caught, {all.Count(one => _known.ContainsKey(one.Id))} seen";
        // Only the tiles that changed, so the list stays where it is.
        if (Entries.Count == all.Length && Entries[0].Number == NumberOf(all[0]) && Entries[^1].Number == NumberOf(all[^1])) Shelf.Renew(Entries, [.. all.Select(TileOf)], 0, one => one.Number);
        else Entries = [.. all.Select(TileOf)];
    }

    private bool IsCaught(Species one) => _known.GetValueOrDefault(one.Id)?.CaughtAt is not null;

    private DexTile TileOf(Species one)
    {
        var (isSeen, isCaught) = (_known.ContainsKey(one.Id), IsCaught(one));
        return new(isCaught ? one.Name : isSeen ? "Seen" : "Unknown", NumberOf(one), isSeen ? Sprite.Of(one.Id, isShiny: false) : null, !isCaught, _known.GetValueOrDefault(one.Id)?.HasShiny == true, new RelayCommand(() => Tell(one, isSeen, isCaught)));
    }

    private static string NumberOf(Species one) => $"No. {one.Id:000}";

    private static void Tell(Species one, bool isSeen, bool isCaught)
    {
        var home = one.Place is null ? "Nobody knows where it lives" : $"Lives in the {one.Place.ToLowerInvariant()}, {one.Region}";
        Says.Short(isCaught ? $"{one.Type1}{(one.Type2 is null ? "" : $" and {one.Type2}")}. {home}" : isSeen ? home : "You did not see this one yet");
    }
}
