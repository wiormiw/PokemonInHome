using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PokemonInHome.Phone;

/// <summary>A box, page by page, and only the ones that the player looks for. Mine without a trainer.</summary>
public sealed partial class Kins(Model model, string? trainer = null, bool isForBattle = false) : ObservableObject
{
    private const int PageSize = 30;
    private readonly Dictionary<Guid, Kin> _known = [];
    private int _total = int.MaxValue;

    /// <summary>Goes up with each search, so a late answer does not win over a newer one.</summary>
    private int _turn;

    /// <summary>The search of the list on the screen.</summary>
    private string? _shown;

    public ObservableCollection<Kin> All { get; } = [];

    public int Total => _total == int.MaxValue ? 0 : _total;

    [ObservableProperty]
    public partial string Search { get; set; } = "";

    [ObservableProperty]
    public partial string Empty { get; set; } = "";

    /// <summary>After each new first page.</summary>
    public event Action? Changed;

    public async Task ReadAgainAsync()
    {
        var turn = ++_turn;
        var page = await PageAsync(1);
        if (turn != _turn) return;
        if (_shown == Search.Trim())
        {
            var grown = page.TotalCount - _total;
            _total = page.TotalCount;
            Shelf.Renew(All, [.. page.Items.Select(KinOf)], grown, one => one.One.Id);
        }
        else
        {
            All.Clear();
            Add(page);
            _shown = Search.Trim();
        }

        Empty = IsSearching ? "Nobody here has that name" : "Nobody lives here yet";
        Changed?.Invoke();
    }

    public async Task MoreAsync()
    {
        if (All.Count >= _total) return;
        var turn = _turn;
        var page = await PageAsync((All.Count / PageSize) + 1);
        if (turn == _turn) Add(page);
    }

    public bool IsSearching => Search.Trim().Length > 0;

    /// <summary>After a short rest, so a name is one question and not one for each letter.</summary>
    async partial void OnSearchChanged(string value)
    {
        var turn = ++_turn;
        await Task.Delay(300);
        if (turn != _turn) return;
        try
        {
            await ReadAgainAsync();
            model.Trouble = null;
        }
        catch (ApiException error)
        {
            model.Trouble = error.Message;
        }
    }

    private Task<Page<Owned>> PageAsync(int number) => model.Game.Api.GetAsync<Page<Owned>>(
        $"{(trainer is null ? "" : $"/players/{Uri.EscapeDataString(trainer)}")}/pokemon?page={number}&pageSize={PageSize}{(isForBattle ? "&forBattle=true" : "")}{(IsSearching ? $"&search={Uri.EscapeDataString(Search.Trim())}" : "")}");

    private void Add(Page<Owned> page)
    {
        _total = page.TotalCount;
        // A new catch moves the pages, so one can come twice.
        var here = All.Select(one => one.One.Id).ToHashSet();
        foreach (var one in page.Items.Where(one => here.Add(one.Id))) All.Add(KinOf(one));
    }

    /// <summary>The same one after a search, so it is still chosen.</summary>
    private Kin KinOf(Owned one)
    {
        if (!_known.TryGetValue(one.Id, out var kin) || kin.One.Nickname != one.Nickname) _known[one.Id] = kin = new Kin(one, model.Game.NameOf(one.SpeciesId, one.Nickname));
        return kin;
    }
}
