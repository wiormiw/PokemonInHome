<script lang="ts">
	import { CARD, CORNERS, drawCard, type Print } from '#lib/game/card.ts';
	import { finishOf } from '#lib/game/kinds.ts';
	import { calm } from '#lib/game/pixels.ts';

	let { print, label, canvas = $bindable() }: { print: Print; label: string; canvas?: HTMLCanvasElement } = $props();
	const finish = $derived(finishOf(print));
	let isReady = $state(false);
	let at = $state<{ x: number; y: number }>();

	$effect(() => void drawCard(canvas!, print).then(() => (isReady = true)));

	function tilt(event: PointerEvent & { currentTarget: HTMLElement }) {
		if (calm) return;
		const box = event.currentTarget.getBoundingClientRect();
		at = { x: Math.max(0, Math.min(1, (event.clientX - box.left) / box.width)), y: Math.max(0, Math.min(1, (event.clientY - box.top) / box.height)) };
	}
	const rest = () => (at = undefined);
</script>

<!-- The card turns under the pointer, and the foil moves with it. The box around it stands still, so it never runs away. -->
<div class="stand" role="presentation" onpointermove={tilt} onpointerleave={rest} onpointercancel={rest}>
	<div class={['card', finish.foil, { ready: isReady, held: at }]} style:--x={at?.x ?? 0.5} style:--y={at?.y ?? 0.5} style:clip-path={CORNERS}>
		<canvas bind:this={canvas} {...CARD} role="img" aria-label={label}></canvas>
		{#if finish.foil !== 'none'}<i class="foil"></i>{/if}
		<i class="glare"></i>
	</div>
</div>

<style>
	.stand { width: fit-content; max-width: 100%; margin: 0 auto 18px; perspective: 900px; touch-action: pan-y; }
	.card { position: relative; opacity: 0; transform: rotateY(calc((var(--x) - .5) * 24deg)) rotateX(calc((.5 - var(--y)) * 18deg)); transition: transform 420ms var(--out), opacity 200ms; }
	.ready { opacity: 1; }
	.held { transition-duration: 80ms, 200ms; }
	canvas { display: block; max-width: 100%; height: min(var(--card, 50dvh), 640px); aspect-ratio: 5 / 7; object-fit: contain; }
	i { position: absolute; inset: 0; pointer-events: none; }
	/* The light band stands still in the room, so it seems to run over the card when the card turns. */
	.foil { --band: rgb(255 255 255 / .9); mix-blend-mode: overlay; opacity: .5; background: repeating-linear-gradient(115deg, transparent 0 8%, var(--band) 12%, transparent 16% 24%); background-size: 260% 260%; background-position: calc(var(--x) * 100%) calc(var(--y) * 100%); transition: background-position 420ms var(--out); }
	.held .foil { transition-duration: 80ms; }
	.glitter .foil { opacity: .25; }
	.gold .foil { --band: #ffe58a; opacity: .65; }
	.rainbow .foil { opacity: .6; mix-blend-mode: color-dodge; background-image: repeating-linear-gradient(115deg, #40202c 0%, #40361c 5%, #1f4026 10%, #1c3a44 15%, #2c2548 20%, #40202c 25%); }
	.glare { background: radial-gradient(circle at calc(var(--x) * 100%) calc(var(--y) * 100%), rgb(255 255 255 / .32), transparent 45%); opacity: 0; transition: opacity 200ms; }
	.held .glare { opacity: 1; }
	/* One time the light runs over it, so everybody sees what it can do. */
	.ready .foil { animation: sweep 1500ms 250ms var(--out) backwards; }
	@keyframes sweep { from { background-position: 0% 0%; } }
	@media (prefers-reduced-motion: reduce) { .card, .foil, .glare { transition: none; } .ready .foil { animation: none; } }
</style>
