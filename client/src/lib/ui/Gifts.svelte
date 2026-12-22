<script lang="ts">
	import { tick } from 'svelte';
	import type { Gift } from '#lib/api.ts';
	import { drawGift, GIFT } from '#lib/game/figures.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { pen } from '#lib/game/pixels.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	/** The gift that is open. */
	let shown = $state.raw<Gift>();
	let head: HTMLHeadingElement;

	const next = $derived(game.wrapped[0]);
	const picture = (one: Gift) => sprite(one.speciesId, { shiny: one.isShiny, moving: true });
	const name = $derived(shown && `${shown.isShiny ? 'Shiny ' : ''}${game.species.get(shown.speciesId)?.name ?? 'Pokémon'}`);
	const wait = $derived(game.wrapped.length > 1 ? `${game.wrapped.length} gifts wait for you` : 'Something moves in there');

	// The picture is here before the box opens.
	$effect(() => {
		if (next) new Image().src = picture(next);
	});

	async function show(one?: Gift) {
		if (one) game.unwrap(one.id);
		shown = one;
		await tick();
		head.focus();
	}
</script>

<Sheet labelledby="giftName" onclose={() => game.closeDialog('gifts')}>
	<h2 id="giftName" tabindex="-1" bind:this={head}>{name ?? (next ? `From ${next.from}` : 'No gifts now')}</h2>
	<p class="soft" aria-live="polite">{shown ? `${shown.from} gave it to you. It lives in your box now` : next ? wait : 'All of them are open'}</p>
	{#if shown}
		<div class="table"><img src={picture(shown)} alt="" /></div>
	{:else if next}
		<button class="table" onclick={() => show(next)} aria-label={`Open the gift from ${next.from}`}>
			<canvas width={GIFT} height={GIFT} {@attach (canvas) => drawGift(pen(canvas))}></canvas>
		</button>
	{/if}
	<div class="sticky act">
		{#if shown && next}<button class="go" onclick={() => show()}>Next gift</button>
		{:else if next}<button class="go" onclick={() => show(next)}>Open it</button>{/if}
		<button class={next ? 'quiet' : 'go'} onclick={() => game.openDialog('box')}>{shown || !next ? 'To your box' : 'Later, just the box'}</button>
	</div>
</Sheet>

<style>
	h2:focus { outline: none; }
	.table { display: grid; place-items: center; width: 100%; height: 220px; margin-bottom: 18px; border: 0; background: var(--panel-2); clip-path: var(--notch); }
	button.table { cursor: pointer; }
	canvas { width: 130px; image-rendering: pixelated; transform-origin: 50% 100%; animation: wiggle 2.4s infinite; }
	img { height: 150px; image-rendering: pixelated; animation: pop 420ms var(--out); }
	@keyframes wiggle { 0%, 70%, 100% { transform: none; } 76%, 88% { transform: rotate(-5deg); } 82%, 94% { transform: rotate(5deg); } }
	@keyframes pop { from { transform: scale(.2); filter: brightness(4); } }
	@media (prefers-reduced-motion: reduce) { canvas, img { animation: none; } }
</style>
