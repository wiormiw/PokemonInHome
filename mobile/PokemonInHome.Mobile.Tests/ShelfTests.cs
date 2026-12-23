using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace PokemonInHome.Mobile.Tests;

/// <summary>Each letter is one Pokémon. The page is what the server says is on top now.</summary>
public sealed class ShelfTests
{
    [Theory]
    [InlineData("", "ABC", 3, "ABC", 3)]
    [InlineData("ABC", "ABC", 0, "ABC", 0)] // A meeting without a catch: nothing moves.
    [InlineData("ABC", "NAB", 1, "NABC", 1)] // One new on top, and the others stay.
    [InlineData("ABCDEF", "NAB", 1, "NABCDEF", 1)] // The pages below stay too.
    [InlineData("ABCDEF", "ACD", -1, "ACDEF", 1)] // B is gone.
    [InlineData("ABC", "AB", -1, "AB", 1)] // The last one is gone.
    [InlineData("ABCDEF", "ABC", -1, "ABC", 3)] // One of the pages below is gone, and nobody knows which one.
    [InlineData("ABCDEF", "NAB", 0, "NAB", 5)] // A trade: one came, and one of the pages below went.
    [InlineData("ABC", "XYZ", 3, "XYZABC", 3)]
    [InlineData("ABC", "", -3, "", 3)]
    [InlineData("ABC", "CAB", 0, "CAB", 1)]
    public void The_list_only_changes_where_it_is_different(string before, string page, int grown, string after, int changes)
    {
        var all = new ObservableCollection<string>(before.Select(one => one.ToString()));
        var seen = 0;
        all.CollectionChanged += (_, change) =>
        {
            change.Action.ShouldNotBe(NotifyCollectionChangedAction.Reset);
            seen++;
        };

        Shelf.Renew(all, [.. page.Select(one => one.ToString())], grown, one => one);

        string.Concat(all).ShouldBe(after);
        seen.ShouldBe(changes);
    }

    [Fact]
    public void One_with_a_new_nickname_is_replaced_in_its_place()
    {
        var all = new ObservableCollection<(int Id, string Name)> { (1, "Pidgey"), (2, "Rattata") };

        Shelf.Renew(all, new (int Id, string Name)[] { (1, "Pidgey"), (2, "Ratty") }, 0, one => one.Id);

        all.ShouldBe([(1, "Pidgey"), (2, "Ratty")]);
    }
}
