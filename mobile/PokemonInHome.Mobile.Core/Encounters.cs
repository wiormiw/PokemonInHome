namespace PokemonInHome.Mobile;

/// <summary>Meeting and catching, also when an answer gets lost. The same rules as client/src/lib/encounters.ts.</summary>
public sealed class Encounters(ApiClient api)
{
    /// <summary>How long a wild one stays, the same as EncounterRules.Lifetime on the server.</summary>
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    public TimeSpan Pause { get; init; } = TimeSpan.FromMilliseconds(800);

    /// <summary>The one that stands in front of the player now, for example after a restart.</summary>
    public async Task<Encounter?> ActiveAsync()
    {
        try
        {
            return await api.GetAsync<Encounter>("/encounters/active").ConfigureAwait(false);
        }
        catch (ApiException error) when (error.Code == "encounter.none_active")
        {
            return null;
        }
    }

    public Task<Encounter> LookAsync(string place) => StartAsync(() => api.PostAsync<Encounter>("/encounters", new EncounterRequest(place)));

    /// <summary>Without an answer there is none: the sky is only an extra.</summary>
    public async Task<bool> IsLegendNearAsync()
    {
        try
        {
            return (await api.GetAsync<LegendNear>("/encounters/legend").ConfigureAwait(false)).IsNear;
        }
        catch (ApiException)
        {
            return false;
        }
    }

    /// <param name="known">The last one that the player met, so that one is not taken for the legend.</param>
    public async Task<Encounter> MeetLegendAsync(Guid? known)
    {
        try
        {
            return await StartAsync(() => api.PostAsync<Encounter>("/encounters/legend")).ConfigureAwait(false);
        }
        catch (ApiException error) when (error.Status is 0 or >= 500 || error.Code == "encounter.no_legend")
        {
            // A legend comes once. When only its answer got lost, it stands there already.
            if (await ActiveAsync().ConfigureAwait(false) is { } there && there.Id != known) return there;
            throw;
        }
    }

    private async Task<Encounter> StartAsync(Func<Task<Encounter>> ask)
    {
        for (var tries = 0; ; tries++)
        {
            try
            {
                return await ask().ConfigureAwait(false);
            }
            catch (ApiException error) when (tries < 5 && error.Code == "encounter.too_soon")
            {
                await Task.Delay(Pause).ConfigureAwait(false);
            }
        }
    }

    public async Task<ThrowResult> ThrowAsync(Encounter at)
    {
        try
        {
            return await api.PostAsync<ThrowResult>($"/encounters/{at.Id}/throws").ConfigureAwait(false);
        }
        catch (ApiException error) when (error.Code is "encounter.expired" or "encounter.not_found")
        {
            return new ThrowResult("Gone", null);
        }
        catch (ApiException error) when (error.Status is 0 or >= 500 || error.Code == "encounter.not_active")
        {
            // The throw can have counted, also when no answer came. So ask, and never throw a second time.
            return await SettleAsync(at).ConfigureAwait(false);
        }
    }

    private async Task<ThrowResult> SettleAsync(Encounter at)
    {
        if ((await ActiveAsync().ConfigureAwait(false))?.Id == at.Id) return new ThrowResult("Lost", null);
        var box = await api.GetAsync<Page<Owned>>("/pokemon?pageSize=5").ConfigureAwait(false);
        var began = at.ExpiresAt - Lifetime;
        var mine = box.Items.FirstOrDefault(one => one.SpeciesId == at.SpeciesId && one.Level == at.Level && one.CaughtAt >= began);
        return mine is null ? new ThrowResult("Fled", null) : new ThrowResult("Caught", mine.Id);
    }
}
