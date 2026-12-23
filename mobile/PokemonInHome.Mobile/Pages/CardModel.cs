using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

/// <summary>The trading card of one Pokémon, or my trainer card.</summary>
public sealed partial class CardModel(Game game) : Model(game), IQueryAttributable
{
    private Guid? _pokemon;
    private byte[]? _picture;

    [ObservableProperty]
    public partial string Title { get; set; } = "Trainer card";

    [ObservableProperty]
    public partial string Line { get; set; } = "";

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasPrint))]
    public partial ImageSource? Print { get; set; }

    public bool HasPrint => Print is not null;

    public override bool Wants(string news) => false;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("pokemon", out var pokemon)) return;
        _pokemon = (Guid)pokemon;
        Title = "Trading card";
    }

    public override async Task LoadAsync()
    {
        if (HasPrint) return;
        Line = "The card is being printed";
        try
        {
            _picture = _pokemon is { } id ? await PokemonAsync(id) : await TrainerAsync();
        }
        finally
        {
            Line = _picture is null ? "The printer is stuck. Go back and try again" : "";
        }
        if (_picture is not { } picture) return;
        Print = ImageSource.FromStream(() => new MemoryStream(picture));
        Game.Engine.Sound("sparkle");
    }

    private async Task<byte[]?> PokemonAsync(Guid id)
    {
        var code = await Game.Api.PostAsync<CardCode>($"/pokemon/{id}/card");
        return await Game.Engine.CardAsync(await TextAsync($"/cards/{code.Code}"));
    }

    /// <summary>All of it is asked for now, so a picture never shows old numbers.</summary>
    private async Task<byte[]?> TrainerAsync()
    {
        (string Name, string Path)[] parts = [("passport", "/passport"), ("record", "/passport/record"), ("battles", "/battles"), ("pokedex", "/pokedex"), ("friends", "/friends"), ("newest", "/pokemon?pageSize=3")];
        var answers = await Task.WhenAll(parts.Select(one => TextAsync(one.Path)));
        return await Game.Engine.TrainerCardAsync($"{{{string.Join(',', parts.Select((one, i) => $"\"{one.Name}\":{answers[i]}"))},\"kinds\":{Game.Species.Count}}}");
    }

    private async Task<string> TextAsync(string path) => (await Game.Api.GetAsync<JsonElement>(path)).GetRawText();

    [RelayCommand]
    private Task SaveAsync() => KeepAsync(Album.SaveAsync);

    [RelayCommand]
    private Task ShareAsync() => KeepAsync(Album.ShareAsync);

    private async Task KeepAsync(Func<byte[], string, Task> how)
    {
        try
        {
            await how(_picture!, _pokemon is null ? $"trainer-{Game.Me.TrainerName}" : $"card-{_pokemon:N}"[..13]);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or Java.Lang.Exception)
        {
            Trouble = "The phone could not keep the picture. Is there room for it?";
        }
    }
}
