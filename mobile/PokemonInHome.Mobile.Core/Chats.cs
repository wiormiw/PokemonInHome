namespace PokemonInHome.Mobile;

public static class Chats
{
    public const int PageSize = 30;

    /// <summary>The first page over the ones that are here already. When it does not reach them, some are missing between, so it starts again.</summary>
    public static IReadOnlyList<Message> Newest(IReadOnlyList<Message> here, IReadOnlyList<Message> page)
    {
        var known = page.Select(one => one.Id).ToHashSet();
        return page.Count < PageSize || !here.Any(one => known.Contains(one.Id)) ? page : [.. page, .. here.Where(one => !known.Contains(one.Id))];
    }

    /// <summary>After a lost answer it looks if the message is there, so nobody says the same thing two times.</summary>
    public static async Task SayAsync(ApiClient api, string path, string me, MessageRequest say, IReadOnlyList<Message> here)
    {
        try
        {
            await api.PostAsync(path, say).ConfigureAwait(false);
        }
        catch (ApiException lost) when (lost.Status == 0)
        {
            var known = here.Select(one => one.Id).ToHashSet();
            var page = await api.GetAsync<Page<Message>>($"{path}?page=1&pageSize={PageSize}").ConfigureAwait(false);
            if (!page.Items.Any(one => one.From == me && one.Text == say.Text && one.Pokemon?.Id == say.PokemonId && !known.Contains(one.Id))) throw;
        }
    }
}
