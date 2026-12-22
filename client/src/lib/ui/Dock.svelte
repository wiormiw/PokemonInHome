<script lang="ts">
	import { COMPASS, drawCompass, drawIcon, type IconName } from '#lib/game/figures.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { pen } from '#lib/game/pixels.ts';

	let { game }: { game: Game } = $props();
	const icon = (name: IconName) => (canvas: HTMLCanvasElement) => drawIcon(pen(canvas), name);
	const what = $derived(game.lights ? 'lights' : 'nearest sound');
</script>

{#snippet item(name: IconName, label: string, key: string, act: () => void, news = '', pressed?: boolean)}
	<button class="tile" onclick={act} aria-keyshortcuts={key} aria-pressed={pressed}>
		<canvas width="14" height="14" aria-hidden="true" {@attach icon(name)}></canvas>{label}
		<kbd aria-hidden="true">{key}</kbd>
		{#if news}<i role="img" aria-label={news}></i>{/if}
	</button>
{/snippet}

<div class="dock">
	<nav aria-label="Menu">
		{@render item('passport', 'Passport', 'P', () => game.openDialog('passport'), game.passport?.canOpenRegion ? 'A stamp is ready' : '')}
		{@render item('box', 'Box', 'B', () => game.openDialog('box'), game.wrapped.length ? 'A gift is here' : '')}
		{@render item('pokedex', 'Pokédex', 'K', () => game.openDialog('pokedex'))}
		{@render item('friends', 'Friends', 'F', () => game.openDialog('friends'), game.isAsked ? 'Somebody asks you something' : game.unread.size ? 'A new message' : '')}
	</nav>
	<div class="lead">
		{#if game.inCave}{@render item('door', 'Way out', 'O', () => game.wayOut())}{/if}
		{@render item('run', 'Run', 'R', () => (game.running = !game.running), '', game.running)}
		<button class="compass" onclick={() => game.follow()} aria-label={game.toward ? `Follow the ${what}, to the ${game.toward}` : 'It is quiet here'} title={`Follow the ${what} (C)`} aria-keyshortcuts="C">
			<canvas width={COMPASS} height={COMPASS} {@attach (canvas) => drawCompass(pen(canvas), game.bearing, game.close)}></canvas>
		</button>
	</div>
</div>

<style>
	.dock { display: flex; align-items: end; justify-content: center; gap: 14px; }
	nav { display: flex; gap: 6px; }
	.lead { display: grid; justify-items: center; gap: 8px; }
	/* The panel around lets a touch through to the map, so each button here has to take its own. */
	button { position: relative; pointer-events: auto; border: 0; color: var(--panel-ink); cursor: pointer; transition: transform 120ms var(--out), background-color 120ms; }
	button:active { transform: translateY(3px); }
	canvas { display: block; image-rendering: pixelated; }
	.tile { display: grid; justify-items: center; gap: 6px; min-width: 68px; padding: 9px 10px 8px; background: var(--panel); clip-path: var(--notch); font: 400 1rem/1 var(--body); }
	.tile canvas { width: 28px; height: 28px; }
	.tile[aria-pressed='true'] { background: var(--sun); color: var(--sun-ink); }
	.tile[aria-pressed='true'] kbd { color: inherit; }
	.compass { padding: 0; background: none; border-radius: 50%; }
	.compass canvas { width: 84px; height: 84px; }
	.compass:focus-visible { outline-offset: 2px; }
	kbd { position: absolute; top: 6px; left: 9px; color: var(--panel-muted); font: 400 1rem/1 var(--body); }
	@media (pointer: coarse) { kbd { display: none; } }
	/* Four tiles and the compass do not fit next to each other on a phone. */
	@media (max-width: 460px) {
		.dock { flex-direction: column-reverse; align-items: stretch; gap: 8px; }
		nav { display: grid; grid-auto-flow: column; grid-auto-columns: 1fr; }
		.tile { min-width: 0; }
		.lead { grid-auto-flow: column; justify-content: end; align-items: end; }
		.lead .tile { min-width: 72px; }
	}
	i { position: absolute; top: 7px; right: 9px; width: 10px; height: 10px; background: var(--sun); }
	@media (hover: hover) { .tile:not([aria-pressed='true']):hover { background: var(--panel-2); } .tile:hover canvas, .compass:hover canvas { translate: 0 -2px; } }
	@media (prefers-reduced-motion: reduce) { button { transition: none; } }
</style>
