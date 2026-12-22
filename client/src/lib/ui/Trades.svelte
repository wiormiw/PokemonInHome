<script lang="ts">
	import { onMount, tick, untrack } from 'svelte';
	import { api, type Owned, post, type Trade, type TradePokemon } from '#lib/api.ts';
	import { moreOf, offer } from '#lib/collection.ts';
	import { called, type Game } from '#lib/game/game.svelte.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import Picker from './Picker.svelte';
	import Sheet from './Sheet.svelte';

	type Box = { items: Owned[]; total?: number };
	let { game }: { game: Game } = $props();
	const start = untrack(() => game.deal);
	/** The friend of a new trade: first their Pokémon, then mine, then both together. */
	let who = $state(start.who);
	let get = $state.raw<Owned>();
	let give = $state.raw<Owned>();
	/** The open trade on the screen. */
	let id = $state(start.id);
	let theirs = $state.raw<Box>({ items: [] });
	let mine = $state.raw<Box>({ items: [] });
	let line = $state('');
	let busy = $state(false);
	let head: HTMLHeadingElement;

	const me = $derived(game.passport!.trainerName);
	const { open, closed } = $derived(game.trades ?? { open: [], closed: [] });
	const caught = $derived(new Set(game.pokedex?.entries.filter((one) => one.caughtAt).map((one) => one.speciesId)));
	/** The same trade, but from my side. */
	const sideOf = (one: Trade) => (one.proposer === me ? { other: one.recipient, get: one.requested, give: one.offered, isMine: true } : { other: one.proposer, get: one.offered, give: one.requested, isMine: false });
	const seen = $derived(open.find((one) => one.id === id));
	const deal = $derived(seen ? sideOf(seen) : who && get && give ? { other: who, get, give, isMine: true } : undefined);
	const about = (one: TradePokemon) => `${one.isShiny ? 'Shiny, level' : 'Level'} ${one.level}`;
	const isNew = (one: TradePokemon) => !caught.has(one.speciesId);
	const ending = (one: Trade) => {
		const { other, get, give, isMine } = sideOf(one);
		if (one.state === 'Accepted') return `You got ${called(game, get)} from ${other} for ${called(game, give)}`;
		return one.state === 'Cancelled' ? `The trade with ${other} was called off` : isMine ? `${other} kept ${called(game, get)}` : `You kept ${called(game, give)}`;
	};
	const title = $derived(deal ? (seen && !deal.isMine ? `${deal.other} asks you` : `Trade with ${deal.other}`) : who ? (get ? 'What do you give?' : `The box of ${who}`) : 'Trades');
	const intro = $derived(
		deal
			? seen ? (deal.isMine ? `${deal.other} did not answer yet` : 'Both change their home at once. You cannot undo this') : `When ${deal.other} says yes, both change their home at once`
			: who
				? get ? (mine.total === 0 ? 'Catch a Pokémon first, then you can trade' : `${who} gets it for ${called(game, get)}`) : theirs.total === 0 ? 'Nobody lives there yet' : 'Which one would you like to have?'
				: id && game.trades ? 'That offer is gone' : open.length ? 'These wait for an answer' : 'No offer is open. Choose a friend to start one'
	);

	/** Runs one question to the server, and then reads everything again. After a lost answer that shows what really happened. */
	async function ask(what: () => Promise<unknown>) {
		if (busy) return;
		busy = true;
		line = '';
		try {
			await what();
		} catch (error) {
			line = game.trouble(error);
		} finally {
			busy = false;
		}
	}

	async function turn(change: () => void) {
		change();
		line = '';
		await tick();
		head.focus();
		head.closest('dialog')?.scrollTo(0, 0);
	}
	const back = () => turn(() => (seen ? (id = undefined) : give ? (give = undefined) : get ? (get = undefined) : (who = undefined)));

	const moreTheirs = () => ask(async () => (theirs = await moreOf(theirs.items, { trainer: who })));
	const moreMine = () => ask(async () => (mine = await moreOf(mine.items)));
	onMount(() => {
		game.need('trades');
		if (who) void moreTheirs();
	});
	async function want(one: Owned) {
		await turn(() => (get = one));
		if (mine.total === undefined) void moreMine();
	}

	const send = () =>
		ask(async () => {
			const [friend, theirOne, myOne] = [who!, get!, give!];
			await offer(myOne.id, theirOne.id);
			await turn(() => (who = get = give = undefined));
			line = `${friend} sees your offer now`;
			game.need('trades');
		});
	const answer = (how: 'accept' | 'reject' | 'cancel') => {
		const { other, get } = deal!;
		return ask(async () => {
			try {
				await post(`/trades/${id}/${how}`);
				game.forgetTrade(id!);
				await turn(() => (id = undefined));
				line = how === 'accept' ? `${called(game, get)} lives in your box now` : how === 'reject' ? `${other} hears that you said no` : 'You took it back';
			} finally {
				game.need('trades');
			}
		});
	};
</script>

{#snippet card(one: TradePokemon, label: string, fresh = false)}
	<div class="card">
		<small>{label}</small>
		<img src={sprite(one.speciesId, { shiny: one.isShiny, moving: true })} alt="" />
		<b>{called(game, one)}</b>
		<small>{about(one)}</small>
		{#if fresh}<small class="new">New for your Pokédex</small>{/if}
	</div>
{/snippet}

<Sheet labelledby="tradesName" onclose={() => game.closeDialog('trades')}>
	<h2 id="tradesName" tabindex="-1" bind:this={head}>{title}</h2>
	<p class="soft" aria-live="polite">{line || intro}</p>
	{#if deal}
		<div class="pair both">{@render card(deal.give, 'You give')}{@render card(deal.get, 'You get', isNew(deal.get))}</div>
		<div class="sticky act">
			{#if !seen}<button class="go" disabled={busy} onclick={send}>Ask {deal.other}</button>
			{:else if deal.isMine}<button class="go" disabled={busy} onclick={() => answer('cancel')}>Take it back</button>
			{:else}<button class="go" disabled={busy} onclick={() => answer('accept')}>Trade</button><button class="quiet" disabled={busy} onclick={() => answer('reject')}>No, keep {called(game, deal.give)}</button>{/if}
			<button class="quiet" onclick={back}>{seen ? 'Back to your trades' : 'Give a different one'}</button>
		</div>
	{:else if who}
		{#if get}
			<Picker {game} list={mine.items} total={mine.total} {busy} note={about} onpick={(one) => turn(() => (give = one))} onmore={moreMine} />
		{:else}
			<Picker {game} list={theirs.items} total={theirs.total} {busy} note={(one) => (isNew(one) ? `${about(one)}, new for you` : about(one))} onpick={want} onmore={moreTheirs} />
		{/if}
		<div class="sticky"><button class="quiet" onclick={back}>{get ? 'Choose a different one' : 'Back to your trades'}</button></div>
	{:else}
		<ul>
			{#each open as one (one.id)}
				{const side = $derived(sideOf(one))}
				<li>
					<button class="row" onclick={() => turn(() => (id = one.id))}>
						<span class="faces">{#each [side.give, side.get] as each (each.id)}<img src={sprite(each.speciesId, { shiny: each.isShiny })} alt="" />{/each}</span>
						<span>{called(game, side.give)} for {called(game, side.get)}<small class={{ here: !side.isMine }}>{side.isMine ? `${side.other} did not answer yet` : `${side.other} asks you`}</small></span>
					</button>
				</li>
			{/each}
		</ul>
		{#if closed.length}
			<h3>Before</h3>
			<ul>{#each closed as one (one.id)}<li class="past">{ending(one)}</li>{/each}</ul>
		{/if}
		<div class="sticky"><button class="go" onclick={() => game.openDialog('friends')}>Choose a friend</button></div>
	{/if}
</Sheet>

<style>
	h2:focus { outline: none; }
	h3 { font: 400 1rem/1.4 var(--display); }
	ul { display: grid; gap: 6px; margin: 0 0 18px; padding: 0; list-style: none; }
	small { display: block; color: var(--panel-muted); font-weight: 400; font-size: 1rem; }
	small.here, small.new { color: var(--sun); }
	.row { display: flex; align-items: center; gap: 12px; width: 100%; min-height: 72px; padding: 6px 14px 6px 6px; border: 0; background: var(--panel-2); color: var(--panel-ink); clip-path: var(--notch); line-height: 1.3; text-align: left; overflow-wrap: anywhere; cursor: pointer; }
	.faces { display: flex; flex: none; }
	.faces img { width: 60px; height: 60px; object-fit: contain; image-rendering: pixelated; }
	.past { padding: 8px 0; border-bottom: 1px solid var(--panel-2); color: var(--panel-muted); overflow-wrap: anywhere; }
	.both { grid-auto-columns: minmax(0, 1fr); margin-bottom: 18px; }
	.card { display: grid; justify-items: center; align-content: start; gap: 4px; padding: 12px 8px 14px; background: var(--panel-2); clip-path: var(--notch); text-align: center; overflow-wrap: anywhere; }
	.card img { width: 100%; height: 120px; object-fit: contain; image-rendering: pixelated; }
	.card b { font: 400 1rem/1.4 var(--display); }
</style>
