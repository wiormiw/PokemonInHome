<script lang="ts">
	import type { Region } from '#lib/game/land.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { timeNow } from '#lib/game/light.ts';
	import { pen } from '#lib/game/pixels.ts';
	import { lookOf } from '#lib/game/trainer.ts';
	import { type Craft, TRIP, Voyage } from '#lib/game/voyage.ts';

	let { game, to, by, done }: { game: Game; to: Region; by: Craft; done: () => void } = $props();
	const [WIPE, cell] = [380, innerWidth < 700 ? 3 : 4];
	const [W, H] = [Math.ceil(innerWidth / cell), Math.ceil(innerHeight / cell)];

	function sail(canvas: HTMLCanvasElement) {
		const trip = new Voyage(pen(canvas), W, H, by, lookOf(game.passport), timeNow());
		let [start, last] = [0, 0];
		let next = requestAnimationFrame(function frame(now) {
			next = requestAnimationFrame(frame);
			start ||= last = now;
			trip.draw((now - start) / 1000, Math.min(0.1, (now - last) / 1000));
			last = now;
			if (now - start > TRIP * 1000) done();
		});
		return () => cancelAnimationFrame(next);
	}

	/** It opens from the middle, and closes to the middle just before the end. */
	function curtain(button: HTMLButtonElement) {
		button.focus();
		const [shut, open] = ['circle(0 at 50% 50%)', 'circle(75% at 50% 50%)'];
		button.animate({ clipPath: [shut, open] }, { duration: WIPE, easing: 'ease-out' });
		button.animate({ clipPath: [open, shut] }, { duration: WIPE, delay: TRIP * 1000 - WIPE, easing: 'ease-in', fill: 'forwards' });
	}
</script>

<button class="trip" onclick={done} {@attach curtain}>
	<canvas width={W} height={H} aria-hidden="true" {@attach sail}></canvas>
	<span class="says"><b>To {to}</b>Press to skip</span>
</button>

<style>
	.trip { position: fixed; inset: 0; z-index: 3; width: 100%; padding: 0; border: 0; background: #0b0a12; cursor: pointer; }
	canvas { display: block; width: 100%; height: 100%; image-rendering: pixelated; }
	span { position: absolute; left: 50%; bottom: calc(40px + env(safe-area-inset-bottom)); translate: -50% 0; padding: 4px 16px 6px; background: #f7faf2; color: var(--panel); font: 400 1rem/1.35 var(--body); white-space: nowrap; }
	b { display: block; font: 400 1rem/1.6 var(--display); }
</style>
