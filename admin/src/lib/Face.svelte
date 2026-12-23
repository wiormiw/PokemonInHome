<script lang="ts">
	// The drawing of the game, so staff and players see the same person.
	import { drawFace, FACE, lookOf } from '../../../client/src/lib/game/trainer.ts';
	import type { Trainer } from './api.ts';

	let { one, big = false }: { one: Trainer; big?: boolean } = $props();
</script>

<span class={{ big }} aria-hidden="true"><canvas width={FACE} height={FACE} {@attach (canvas) => drawFace(canvas.getContext('2d')!, lookOf(one))}></canvas></span>

<style>
	/* The photo of the passport. Its pixels and the 3px of the frame are the grid of the game, not the 4px of the page. */
	span { display: grid; flex: none; padding: 3px; background: var(--frame); clip-path: var(--notch); }
	canvas { width: 36px; height: 36px; background: var(--photo); clip-path: var(--notch); image-rendering: pixelated; }
	.big canvas { width: 72px; height: 72px; }
</style>
