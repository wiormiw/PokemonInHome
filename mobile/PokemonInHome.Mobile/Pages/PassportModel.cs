using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class PassportModel(Game game) : Model(game)
{
    private string? _fresh;

    [ObservableProperty]
    public partial ImageSource? Face { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Number { get; set; } = "";

    [ObservableProperty]
    public partial string Hometown { get; set; } = "";

    [ObservableProperty]
    public partial string Strip { get; set; } = "";

    [ObservableProperty]
    public partial IReadOnlyList<Visa> Visas { get; set; } = [];

    public override async Task LoadAsync()
    {
        await Game.ReadMeAsync();
        var me = Game.Me;
        var caught = (await Game.Api.GetAsync<Pokedex>("/pokedex")).Entries.Where(one => one.CaughtAt is not null).Select(one => one.SpeciesId).ToHashSet();
        Face = Game.Engine.Face(me.TrainerId, me.Look);
        Name = me.TrainerName;
        Number = $"Trainer ID {me.TrainerId / 10_000:0000} {me.TrainerId % 10_000:0000}";
        Hometown = $"From {me.Hometown}";
        Strip = $"P<{me.Hometown.ToUpperInvariant()}<<{me.TrainerName.ToUpperInvariant()}<<<<{me.TrainerId}{new string('<', 40)}";
        var counts = SignInModel.Regions.ToDictionary(region => region, region => (Caught: Game.Species.Count(one => one.Region == region && caught.Contains(one.Id)), All: Game.Species.Count(one => one.Region == region)));
        var missing = me.OpenRegions.FirstOrDefault(region => counts[region].Caught * 2 <= counts[region].All);
        Visas = [.. SignInModel.Regions.Select(VisaOf)];

        Visa VisaOf(string region)
        {
            var (isOpen, isHere) = (me.OpenRegions.Contains(region), region == me.Region);
            var count = $"{counts[region].Caught} of {counts[region].All} caught";
            var text = isHere ? $"You are here. {count}" : isOpen ? count : me.CanOpenRegion ? "Your stamp is ready" : $"Closed. Catch more than half of {missing ?? "your regions"} first";
            var go = isHere || !(isOpen || me.CanOpenRegion) ? null : isOpen ? $"Go to {region}" : $"Open {region}";
            return new(region, text, isOpen, region == me.Hometown ? "home" : "entry", go, new AsyncRelayCommand(() => TravelAsync(region, isNew: !isOpen)), region == _fresh);
        }
    }

    [RelayCommand]
    private static Task CardAsync() => Shell.Current.GoToAsync("card");

    [RelayCommand]
    private static Task LookAsync() => Shell.Current.GoToAsync("look");

    private Task TravelAsync(string region, bool isNew) => RunAsync(async () =>
    {
        await Game.Api.PostAsync("/passport/travel", new TravelRequest(region));
        var words = region switch { "Kanto" => "Green hills, and the sea in the east", "Johto" => "Old forests and red leaves", _ => "Warm islands and a lot of water" };
        Game.Arrival = ($"Welcome to {region}", isNew ? $"{words}. Nobody here knows you yet" : $"{words}. Good to be back");
        if (isNew)
        {
            _fresh = region;
            await LoadAsync();
            await Task.Delay(1100);
        }

        SemanticScreenReader.Announce($"You travel to {region}");
        await Game.Engine.TripAsync(region, Game.Me.TrainerId, Game.Me.Look, async () =>
        {
            if (Shell.Current.CurrentPage is PassportPage) await Shell.Current.GoToAsync("..", false);
            await Shell.Current.GoToAsync("//game/catch", false);
        });
    });
}
