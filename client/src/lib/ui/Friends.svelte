<script lang="ts">
	import { onMount, tick } from 'svelte';
	import { api, type BattleSummary, type Friend, type Owned, post } from '#lib/api.ts';
	import { moreOf } from '#lib/collection.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { pen } from '#lib/game/pixels.ts';
	import { drawFace, FACE, lookOf } from '#lib/game/trainer.ts';
	import Picker from './Picker.svelte';
	import Sheet from './Sheet.svelte';

	/** The same as BattleRules.MaxTeam on the server. */
	const TEAM = 3;
	let { game }: { game: Game } = $props();
	let line = $state('');
	let who = $state('');
	let busy = $state(false);
	/** The one to fight, and their challenge when they asked first. */
	let rival = $state.raw<{ name: string; battle?: string }>();
	let box = $state.raw<Owned[]>([]);
	let total = $state<number>();
	let team = $state.raw<string[]>([]);
	let head: HTMLHeadingElement;

	const mine = $derived(game.battles.find((one) => one.state === 'Pending' && one.challenger === game.passport!.trainerName));
	const about = (one: Friend) => (one.state === 'AskedYou' ? 'Wants to know you' : one.state === 'Asked' ? 'Did not answer yet' : one.isOnline ? 'Online now' : 'Not online');
	const sorted = $derived([...game.friends].sort((a, b) => Number(b.state === 'AskedYou') - Number(a.state === 'AskedYou') || Number(b.isOnline) - Number(a.isOnline)));
	const intro = $derived(
		rival
			? total === 0 ? 'Catch a Pokémon first, then you can fight' : `Choose up to ${TEAM}. The first one starts, and everybody fights at level 50`
			: game.friends.length ? 'Trade with your friends, and fight with the ones who are online' : 'You know nobody yet. Ask somebody with their name, or the number in their passport'
	);

	/** Runs one question to the server, and then reads the friends again. After a lost answer that shows what really happened. */
	async function ask(what: () => Promise<unknown>, done = '') {
		if (busy) return;
		busy = true;
		line = '';
		try {
			await what();
			line = done;
		} catch (error) {
			line = game.trouble(error);
		} finally {
			busy = false;
			game.reread();
		}
	}

	onMount(() => game.reread());

	const invite = (event: SubmitEvent) => {
		event.preventDefault();
		const name = who.trim();
		if (!name) return;
		return ask(async () => {
			await api('/friends', { trainerName: name });
			who = '';
		}, `${name} got your question`);
	};
	const accept = (one: Friend) => ask(() => api('/friends', { trainerName: one.trainerName }), `You and ${one.trainerName} are friends now`);
	const refuse = (one: Friend) => ask(() => api(`/friends/${encodeURIComponent(one.trainerName)}`, undefined, 'DELETE'));
	const decline = (one: BattleSummary) => ask(() => post(`/battles/${one.id}/decline`));

	async function turnTo(next?: typeof rival) {
		rival = next;
		line = '';
		await tick();
		head.focus();
	}
	const more = () => ask(async () => void ({ items: box, total } = await moreOf(box, { forBattle: true })));
	async function pickTeam(name: string, battle?: string) {
		await turnTo({ name, battle });
		if (total === undefined) {
			await more();
			const last = game.record?.lastTeam ?? [];
			// The server puts the last team first, so all of it is on this page.
			team = last.length ? last : box.slice(0, TEAM).map((one) => one.id);
		}
	}
	const toggle = (id: string) => (team = team.includes(id) ? team.filter((one) => one !== id) : team.length < TEAM ? [...team, id] : team);
	const fight = () => {
		const { name, battle } = rival!;
		return ask(async () => {
			await (battle ? api(`/battles/${battle}/accept`, { pokemonIds: team }) : api('/battles', { opponent: name, pokemonIds: team }));
			await turnTo();
		}, battle ? 'The battle room is getting ready' : `${name} has 5 minutes to say yes. You can walk around until then`);
	};
</script>

{#snippet face(friend: Friend)}<canvas width={FACE} height={FACE} aria-hidden="true" {@attach (canvas) => drawFace(pen(canvas), lookOf(friend))}></canvas>{/snippet}

<Sheet labelledby="friendsName" onclose={() => game.closeDialog('friends')}>
	<h2 id="friendsName" tabindex="-1" bind:this={head}>{rival ? `Fight with ${rival.name}` : 'Friends'}</h2>
	<p class="soft" aria-live="polite">{line || intro}</p>
	{#if rival}
		<Picker {game} list={box} {total} {busy} {team} onpick={(one) => toggle(one.id)} onmore={more} />
		<div class="sticky act">
			<button class="go" disabled={busy || !team.length} onclick={fight}>{rival.battle ? 'Fight' : `Ask ${rival.name}`}</button>
			<button class="quiet" onclick={() => turnTo()}>Back to your friends</button>
		</div>
	{:else}
		<ul class="people">
			{#each game.calls as one (one.id)}
				<li class="call">
					<div>{one.challenger}<small>Wants to fight with you</small></div>
					<div class="pair"><button class="quiet yes" disabled={busy} onclick={() => pickTeam(one.challenger, one.id)}>Fight</button><button class="quiet" disabled={busy} onclick={() => decline(one)}>No</button></div>
				</li>
			{/each}
			{#each game.offers as one (one.id)}
				<li class="call">
					<div>{one.proposer}<small>Wants to trade with you</small></div>
					<button class="quiet yes" onclick={() => game.openDialog('trades', { id: one.id })}>Look</button>
				</li>
			{/each}
			{#if mine}
				<li class="call">
					<div>{mine.opponent}<small>Did not answer your challenge yet</small></div>
					<button class="quiet" disabled={busy} onclick={() => decline(mine)}>Take it back</button>
				</li>
			{/if}
			{#each sorted as one (one.trainerName)}
				<li>
					{@render face(one)}
					<div>{one.trainerName}<small class={{ here: one.isOnline }}>{about(one)}</small></div>
					{#if one.state === 'AskedYou'}
						<div class="pair"><button class="quiet yes" disabled={busy} onclick={() => accept(one)}>Say yes</button><button class="quiet" disabled={busy} onclick={() => refuse(one)}>No</button></div>
					{:else if one.state === 'Friend'}
						<div class="pair">
							<button class="quiet" onclick={() => game.openDialog('trades', { who: one.trainerName })}>Trade</button>
							{#if one.isOnline && !mine}<button class="quiet" disabled={busy} onclick={() => pickTeam(one.trainerName)}>Battle</button>{/if}
						</div>
					{/if}
				</li>
			{/each}
		</ul>
		{#if game.trades && game.trades.open.length + game.trades.closed.length}<div class="act more"><button class="quiet" onclick={() => game.openDialog('trades')}>Your trades{game.trades.open.length ? `, ${game.trades.open.length} open` : ''}</button></div>{/if}
		{#if game.record?.finished.length}<div class="act more"><button class="quiet" onclick={() => game.openDialog('battles')}>Battle log, {game.record.won} won and {game.record.lost} lost</button></div>{/if}
		<form onsubmit={invite}>
			<label>Name or trainer ID<input bind:value={who} maxlength="20" autocomplete="off" autocapitalize="none" /></label>
			<button class="quiet" disabled={busy}>Ask</button>
		</form>
		<div class="sticky"><button class="go" onclick={() => game.closeDialog('friends')}>Back to the map</button></div>
	{/if}
</Sheet>

<style>
	h2:focus { outline: none; }
	ul { margin: 0 0 18px; padding: 0; list-style: none; }
	.people li { display: flex; align-items: center; gap: 12px; min-height: 60px; padding: 8px 0; border-bottom: 1px solid var(--panel-2); }
	.people li > div:not(.pair) { flex: 1; min-width: 0; overflow-wrap: anywhere; font-weight: 600; }
	.people canvas { width: 40px; image-rendering: pixelated; }
	small { display: block; color: var(--panel-muted); font-weight: 400; font-size: .9375rem; }
	small.here { color: #a9e28f; }
	.quiet { padding: 0 14px; }
	.quiet.yes { background: var(--panel-ink); color: var(--panel); }
	.quiet:disabled { opacity: .6; cursor: default; }
	form { display: grid; grid-template-columns: minmax(0, 1fr) auto; gap: 8px; align-items: end; margin-bottom: 18px; }
	label { display: grid; gap: 4px; font-size: .9375rem; }
	.more { margin-bottom: 14px; }
</style>
