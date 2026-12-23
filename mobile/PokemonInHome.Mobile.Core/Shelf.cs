using System.Collections.ObjectModel;

namespace PokemonInHome.Mobile;

/// <summary>Brings a list on the screen up to date without emptying it, so only what is new moves.</summary>
public static class Shelf
{
    /// <param name="all">The list on the screen: the first page, and maybe more pages below it.</param>
    /// <param name="page">The first page, as it is now.</param>
    /// <param name="grown">How many more there are on the server than before.</param>
    /// <param name="idOf">What stays the same when one changes.</param>
    public static void Renew<T, TId>(ObservableCollection<T> all, IReadOnlyList<T> page, int grown, Func<T, TId> idOf)
        where TId : notnull
    {
        var changed = 0;
        var ids = page.Select(idOf).ToHashSet();

        // Everything above the lowest one that is still on the page belongs to the page, so it is there or it is gone.
        var at = all.Count - 1;
        while (at >= 0 && !ids.Contains(idOf(all[at]))) at--;
        for (; at >= 0; at--)
        {
            if (ids.Contains(idOf(all[at]))) continue;
            all.RemoveAt(at);
            changed--;
        }

        for (var i = 0; i < page.Count; i++)
        {
            var id = idOf(page[i]);
            var old = i;
            while (old < all.Count && !idOf(all[old]).Equals(id)) old++;
            if (old == all.Count)
            {
                all.Insert(i, page[i]);
                changed++;
                continue;
            }

            if (old != i) all.Move(old, i);
            if (!Equals(all[i], page[i])) all[i] = page[i];
        }

        // The number says that something changed further down. Those pages come again when the player scrolls.
        if (changed == grown) return;
        while (all.Count > page.Count) all.RemoveAt(all.Count - 1);
    }
}
