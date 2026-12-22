<script lang="ts">
	import { onMount, untrack } from 'svelte';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { REGIONS } from '#lib/game/land.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	let shelf = $state<string>(untrack(() => game.passport!.region));
	let trouble = $state('');

	const entries = $derived(new Map(game.pokedex?.entries.map((one) => [one.speciesId, one])));
	const list = $derived([...game.species.values()].filter((one) => shelf === 'World' || one.region === shelf).map((one) => ({ ...one, entry: entries.get(one.id) })));
	const seen = $derived(list.filter((one) => one.entry).length);
	const caught = $derived(list.filter((one) => one.entry?.caughtAt).length);

	onMount(() => void game.refresh().catch((error) => (trouble = game.trouble(error))));
</script>

<Sheet labelledby="dexName" onclose={() => game.closeDialog('pokedex')}>
	<h2 id="dexName">Pokédex</h2>
	<p class="soft" aria-live="polite">{trouble ? `${trouble}. This is what you had before` : `${caught} caught and ${seen} seen, out of ${list.length}`}</p>
	<div class="pair tabs">
		{#each [...REGIONS, 'World'] as name (name)}<button class="quiet" aria-pressed={name === shelf} onclick={() => (shelf = name)}>{name}</button>{/each}
	</div>
	<ul>
		{#each list as { id, name, entry } (id)}
			<li class={{ seen: entry && !entry.caughtAt }}>
				{#if entry}
					<img src={sprite(id, { shiny: entry.hasShiny })} alt={entry.hasShiny ? `${name}, shiny` : entry.caughtAt ? name : `${name}, seen but not caught`} title={name} loading="lazy" />
					{#if entry.hasShiny}<svg viewBox="0 0 9 9" aria-hidden="true"><path d="M4 0h1v3h1v1h3v1H6v1H5v3H4V6H3V5H0V4h3V3h1z" /></svg>{/if}
				{:else}{id}{/if}
			</li>
		{/each}
	</ul>
	<div class="sticky"><button class="go" onclick={() => game.closeDialog('pokedex')}>Back to the map</button></div>
</Sheet>

<style>
	.tabs { margin-bottom: 14px; }
	.tabs .quiet { padding: 0 4px; font-size: 1rem; }
	ul { display: grid; grid-template-columns: repeat(auto-fill, minmax(76px, 1fr)); gap: 4px; padding: 0; margin-bottom: 18px; list-style: none; }
	li { position: relative; display: grid; place-items: center; aspect-ratio: 1; overflow: clip; background: var(--panel-2); color: var(--panel-muted); font-size: .875rem; font-variant-numeric: tabular-nums; }
	img { position: absolute; left: 50%; top: 50%; width: 128px; height: 128px; translate: -50% -50%; image-rendering: pixelated; }
	.seen img { filter: brightness(0) opacity(.55); }
	svg { position: absolute; right: 5px; top: 5px; width: 18px; fill: #fff1a8; }
</style>
