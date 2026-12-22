<script lang="ts">
	import type { Owned } from '#lib/api.ts';
	import { called, type Game } from '#lib/game/game.svelte.ts';
	import { sprite } from '#lib/game/sprites.ts';

	/** `team` has the chosen ones in their order. Without it, one tap is the choice. */
	let { game, list, total, busy, team, note, onpick, onmore }: { game: Game; list: Owned[]; total?: number; busy: boolean; team?: string[]; note?: (one: Owned) => string; onpick: (one: Owned) => void; onmore: () => void } = $props();
</script>

<ul>
	{#each list as one (one.id)}
		{const at = $derived(team?.indexOf(one.id) ?? -1)}
		<li>
			<button aria-pressed={team && at >= 0} onclick={() => onpick(one)}>
				<img src={sprite(one.speciesId, { shiny: one.isShiny })} alt="" loading="lazy" />{called(game, one)}
				{#if note}<small>{note(one)}</small>{/if}
				{#if at >= 0}<b>{at + 1}</b>{/if}
			</button>
		</li>
	{/each}
</ul>
{#if total === undefined ? !busy : list.length < total}<div class="act more"><button class="quiet" disabled={busy} onclick={onmore}>{total === undefined ? 'Try again' : 'Show more'}</button></div>{/if}

<style>
	ul { display: grid; grid-template-columns: repeat(auto-fill, minmax(96px, 1fr)); gap: 6px; margin: 0 0 18px; padding: 0; list-style: none; }
	li { display: grid; }
	li button { position: relative; display: grid; justify-items: center; align-content: end; gap: 4px; width: 100%; min-height: 116px; padding: 8px 6px 10px; border: 0; background: var(--panel-2); color: var(--panel-ink); clip-path: var(--notch); font-weight: 400; font-size: .9375rem; line-height: 1.15; overflow-wrap: anywhere; cursor: pointer; }
	li button[aria-pressed='true'] { background: var(--panel-ink); color: var(--panel); }
	img { width: 80px; height: 80px; object-fit: contain; image-rendering: pixelated; }
	small { color: var(--panel-muted); font-size: .875rem; }
	b { position: absolute; top: 8px; left: 8px; display: grid; place-items: center; width: 26px; height: 26px; background: var(--sun); color: var(--sun-ink); font: 400 1.25rem/1 var(--display); }
	.more { margin-bottom: 14px; }
</style>
