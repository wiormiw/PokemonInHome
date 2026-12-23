<script lang="ts">
	import { replaceState } from '$app/navigation';
	import { page } from '$app/state';
	import { api, day, idOf, type Player, until } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
	import Face from '#lib/Face.svelte';
	import Suspend from '#lib/Suspend.svelte';
	import Wait from '#lib/Wait.svelte';

	const task = new Task();
	let search = $state(page.url.searchParams.get('search') ?? '');
	let players = $state.raw<Player[]>();
	let open = $state<{ id: string; what: 'suspend' | 'delete' }>();
	let typed = $state('');

	const load = () => task.run(async () => void (players = await api<Player[]>(`/admin/players?search=${encodeURIComponent(search)}`)));
	void load();

	function find(event: SubmitEvent) {
		event.preventDefault();
		open = undefined;
		// A colleague can open the same list from a link.
		replaceState(search ? `?search=${encodeURIComponent(search)}` : '/players', {});
		void load();
	}
	function turn(id: string, what: 'suspend' | 'delete') {
		typed = '';
		open = { id, what };
	}
	async function changed() {
		open = undefined;
		await load();
	}
	const comeBack = async (one: Player) => {
		if (await task.run(() => api(`/admin/players/${one.id}/suspension`, undefined, 'DELETE'))) await changed();
	};
	const remove = async (event: SubmitEvent, one: Player) => {
		event.preventDefault();
		if (await task.run(() => api(`/admin/players/${one.id}`, undefined, 'DELETE'))) await changed();
	};
</script>

<h1>Players</h1>
<form class="find" onsubmit={find} role="search">
	<label>{desk.may('DeletePlayers') ? 'Name, trainer ID or email' : 'Name or trainer ID'}<input type="search" bind:value={search} maxlength="254" /></label>
	<button disabled={task.busy}>Search</button>
</form>
<p class="trouble" aria-live="assertive">{task.trouble}</p>
{#if players?.length}
	<table>
		<thead><tr><th scope="col">Trainer</th><th scope="col">Trainer ID</th><th scope="col">Region</th><th scope="col">Joined</th><th scope="col">State</th><th scope="col"><span hidden>Actions</span></th></tr></thead>
		<tbody>
			{#each players as one (one.id)}
				<tr>
					<td><div class="who"><Face {one} /><div><b>{one.trainerName}</b>{#if one.email}<small>{one.email}</small>{/if}</div></div></td>
					<td data-name="Trainer ID">{idOf(one)}</td>
					<td data-name="Region">{one.region}</td>
					<td data-name="Joined">{day(one.since)}</td>
					<td>{#if one.suspendedUntil}<span class="out">Suspended {until(one.suspendedUntil)}</span><small>{one.suspensionReason}</small>{:else if one.isOnline}Online now{:else}<span class="soft">Not online</span>{/if}</td>
					<td>
						<div class="row do">
							{#if one.suspendedUntil}<button class="plain" disabled={task.busy} onclick={() => comeBack(one)}>End suspension</button>{/if}
							<button class="plain" onclick={() => turn(one.id, 'suspend')}>{one.suspendedUntil ? 'Change' : 'Suspend'}</button>
							{#if desk.may('DeletePlayers')}<button class="stop plain" onclick={() => turn(one.id, 'delete')}>Delete</button>{/if}
						</div>
					</td>
				</tr>
				{#if open?.id === one.id}
					<tr class="more"><td colspan="6">
						{#if open.what === 'suspend'}
							<Suspend playerId={one.id} name={one.trainerName} ondone={changed} onclose={() => (open = undefined)} />
						{:else}
							<form class="sure" onsubmit={(event) => remove(event, one)}>
								<p>This deletes the account, chats, friends and Pokémon of {one.trainerName} for ever. Nobody can take it back</p>
								<label>Type {one.trainerName} to be sure<input bind:value={typed} autocomplete="off" required /></label>
								<div class="row"><button class="stop" disabled={task.busy || typed !== one.trainerName}>Delete for ever</button><button type="button" onclick={() => (open = undefined)}>Cancel</button></div>
							</form>
						{/if}
					</td></tr>
				{/if}
			{/each}
		</tbody>
	</table>
	{#if players.length === 50}<p class="soft">These are the newest 50. Search to find others</p>{/if}
{:else if players}
	<p class="soft">Nobody fits. A name is found by its first letters</p>
{:else if !task.trouble}<Wait />{/if}

<style>
	.find { grid-template-columns: minmax(0, 480px) auto; justify-content: start; align-items: end; gap: 8px; }
	.who { display: flex; gap: 12px; align-items: center; min-width: 216px; }
	.sure { max-width: 420px; }
	@media (max-width: 760px) { .find { grid-template-columns: minmax(0, 1fr) auto; } }
</style>
