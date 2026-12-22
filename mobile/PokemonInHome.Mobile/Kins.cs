using System.Collections.ObjectModel;

namespace PokemonInHome.Phone;

/// <summary>A box, page by page. Mine without a trainer.</summary>
public sealed class Kins(Game game, string? trainer = null)
{
    private const int PageSize = 30;
    private int _total = int.MaxValue;

    public ObservableCollection<Kin> All { get; } = [];

    public int Total => _total == int.MaxValue ? 0 : _total;

    public async Task ReadAgainAsync()
    {
        var page = await PageAsync(1);
        All.Clear();
        Add(page);
    }

    public async Task MoreAsync()
    {
        if (All.Count < _total) Add(await PageAsync((All.Count / PageSize) + 1));
    }

    private Task<Page<Owned>> PageAsync(int number) =>
        game.Api.GetAsync<Page<Owned>>($"{(trainer is null ? "" : $"/players/{Uri.EscapeDataString(trainer)}")}/pokemon?page={number}&pageSize={PageSize}");

    private void Add(Page<Owned> page)
    {
        _total = page.TotalCount;
        // A new catch moves the pages, so one can come twice.
        var here = All.Select(one => one.One.Id).ToHashSet();
        foreach (var one in page.Items.Where(one => here.Add(one.Id))) All.Add(new Kin(one, game.NameOf(one.SpeciesId, one.Nickname)));
    }
}
