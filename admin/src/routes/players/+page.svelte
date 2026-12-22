<script lang="ts">
	import { api, day, type Player, until } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
	import Suspend from '#lib/Suspend.svelte';

	const task = new Task();
	let search = $state('');
	let players = $state.raw<Player[]>();
	let open = $state<{ id: string; what: 'suspend' | 'delete' }>();
	let typed = $state('');

	const load = () => task.run(async () => void (players = await api<Player[]>(`/admin/players?search=${encodeURIComponent(search)}`)));
	void load();

	function find(event: SubmitEvent) {
		event.preventDefault();
		open = undefined;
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
	<button class="main" disabled={task.busy}>Search</button>
</form>
<p class="trouble" aria-live="assertive">{task.trouble}</p>
{#if players?.length}
	<ul class="list">
		{#each players as one (one.id)}
			<li>
				<div class="row"><h2>{one.trainerName}</h2>{#if one.isOnline}<small>Online now</small>{/if}{#if one.suspendedUntil}<span class="out">Suspended {until(one.suspendedUntil)}</span>{/if}</div>
				<small class="num">Trainer ID {one.trainerId}, in {one.region}, since {day(one.since)}{#if one.email}<br />{one.email}{/if}{#if one.suspensionReason}<br />Reason: {one.suspensionReason}{/if}</small>
				{#if open?.id === one.id && open.what === 'suspend'}
					<Suspend playerId={one.id} name={one.trainerName} ondone={changed} onclose={() => (open = undefined)} />
				{:else if open?.id === one.id}
					<form class="sure" onsubmit={(event) => remove(event, one)}>
						<p>This deletes the account, chats, friends and Pokémon of {one.trainerName} for ever. Nobody can take it back</p>
						<label>Type {one.trainerName} to be sure<input bind:value={typed} autocomplete="off" required /></label>
						<div class="row"><button class="stop" disabled={task.busy || typed !== one.trainerName}>Delete for ever</button><button type="button" onclick={() => (open = undefined)}>Cancel</button></div>
					</form>
				{:else}
					<div class="row">
						<button class="stop" onclick={() => turn(one.id, 'suspend')}>{one.suspendedUntil ? 'Change suspension' : 'Suspend'}</button>
						{#if one.suspendedUntil}<button disabled={task.busy} onclick={() => comeBack(one)}>End suspension</button>{/if}
						{#if desk.may('DeletePlayers')}<button class="stop" onclick={() => turn(one.id, 'delete')}>Delete account</button>{/if}
					</div>
				{/if}
			</li>
		{/each}
	</ul>
	{#if players.length === 50}<p class="soft">These are the newest 50. Search to find others</p>{/if}
{:else if players}
	<p class="soft">Nobody fits. A name is found by its first letters</p>
{/if}

<style>
	.find { grid-template-columns: minmax(0, 1fr) auto; align-items: end; gap: 8px; }
	.sure { max-width: 420px; }
</style>
