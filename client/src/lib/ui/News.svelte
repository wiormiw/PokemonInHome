<script lang="ts">
	import { untrack } from 'svelte';
	import { api, type FeedPost } from '#lib/api.ts';
	import { ago, PAGE, tell } from '#lib/chats.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { pen } from '#lib/game/pixels.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import { drawFace, FACE, lookOf } from '#lib/game/trainer.ts';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	const me = untrack(() => game.passport!.trainerName);
	let posts = $state.raw<FeedPost[]>([]);
	/** The server does not count them, so a short page is the last one. */
	let isAll = $state(false);
	let busy = $state(false);
	let line = $state('');
	let read = $state(false);

	const nameOf = (id: number) => game.species.get(id)?.name ?? 'Pokémon';
	const look = (name: string) => lookOf(name === me ? game.passport : game.friends.find((one) => one.trainerName === name));
	/** The news does not say what is in a gift before I open it. */
	const isSecret = (one: FeedPost) => one.kind === 'Gift' && one.otherTrainer === me && game.isWrapped(one.id);
	const pictures = (one: FeedPost) => isSecret(one) ? [] : [{ id: one.speciesId, shiny: one.isShiny }, { id: one.otherSpeciesId, shiny: one.isOtherShiny }].filter((each) => each.id);

	async function load(page: number) {
		busy = true;
		line = '';
		try {
			const { items } = await api<{ items: FeedPost[] }>(`/feed?page=${page}&pageSize=${PAGE}`);
			const known = new Set(posts.map((one) => one.id));
			posts = page === 1 ? items : [...posts, ...items.filter((one) => !known.has(one.id))];
			isAll = items.length < PAGE;
			read = true;
		} catch (error) {
			line = game.trouble(error);
		} finally {
			busy = false;
		}
	}
	// Something new starts at the top again, but not for somebody who reads further down.
	$effect(() => {
		void game.feedNews;
		untrack(() => posts.length <= PAGE && void load(1));
	});
</script>

<Sheet labelledby="newsName" onclose={() => game.closeDialog('news')}>
	<h2 id="newsName">News</h2>
	<p class="soft" aria-live="polite">{line || (!read ? 'Asking around' : posts.length ? 'What you and your friends did in the last 30 days' : 'Nothing yet. Trades, gifts, battles, legends and shiny ones show up here')}</p>
	<ul>
		{#each posts as one (one.id)}
			<li>
				<canvas width={FACE} height={FACE} aria-hidden="true" {@attach (canvas) => drawFace(pen(canvas), look(one.trainer))}></canvas>
				<div>{isSecret(one) ? `${one.trainer} gave you something. It is still wrapped, in your box` : tell(one, me, nameOf)}<small>{ago(one.at)}</small></div>
				<span>{#each pictures(one) as each, i (i)}<img src={sprite(each.id!, { shiny: each.shiny })} alt="" loading="lazy" />{/each}</span>
			</li>
		{/each}
	</ul>
	{#if read ? !isAll : !busy}<div class="act more"><button class="quiet" disabled={busy} onclick={() => load(Math.floor(posts.length / PAGE) + 1)}>{read ? 'Show older news' : 'Try again'}</button></div>{/if}
	<div class="sticky"><button class="go" onclick={() => game.openDialog('friends')}>Back to your friends</button></div>
</Sheet>

<style>
	ul { margin: 0 0 18px; padding: 0; list-style: none; }
	li { display: flex; align-items: center; gap: 12px; min-height: 64px; padding: 8px 0; border-bottom: 1px solid var(--panel-2); }
	canvas { width: 40px; image-rendering: pixelated; }
	div:not(.act, .sticky) { flex: 1; min-width: 0; overflow-wrap: anywhere; line-height: 1.3; }
	small { display: block; margin-top: 2px; color: var(--panel-muted); font-size: .9375rem; }
	span { display: flex; }
	img { width: 48px; height: 48px; object-fit: contain; image-rendering: pixelated; }
	img + img { margin-left: -10px; }
	.more { margin-bottom: 14px; }
</style>
