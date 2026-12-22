<script lang="ts">
	import { fade } from 'svelte/transition';
	import { calm } from '#lib/game/pixels.ts';
	import type { Scene } from '#lib/game/scene.ts';
	import { loadSprite } from '#lib/game/sprites.ts';
	import { invite, type Visitor } from '#lib/game/visitors.ts';

	/** `floor` is the height of the menu, in pixels of the screen. They stand on top of it when it reaches that high. */
	let { scene, floor }: { scene: () => Scene; floor: number } = $props();
	const guests = invite();

	function live(guest: Visitor, i: number) {
		return (image: HTMLImageElement) => {
			let [wide, next, last, spark] = [0, 0, performance.now(), 0];
			let gone = false;
			void loadSprite(image, guest.id, false).then((width) => (wide = width));
			const draw = (now: number) => {
				if (gone) return;
				next = requestAnimationFrame(draw);
				const at = scene();
				if (!wide || !at) return;
				const dt = Math.min(0.1, (now - last) / 1000);
				last = now;
				if (!calm) guest.step(dt, at.W);
				const y = (guest.flies ? at.H * 0.5 : Math.min(at.feet + 4 + i * 7, at.H - (floor + 30) / at.cell + i * 3)) - guest.up;
				const press = guest.stretch * 0.05;
				image.style.width = `${wide * at.cell * 0.8}px`;
				image.style.transform = `translate(${guest.x * at.W * at.cell}px, ${y * at.cell}px) translate(-50%, -100%) scale(${-guest.way * (1 - press)}, ${1 + press})`;
				image.style.visibility = 'visible';
				if (guest.flies && !calm && (spark += dt) > 0.22) {
					spark = 0;
					at.burst(1, { x: guest.x * at.W - guest.way * 10, y: y - 12, color: guest.id === 251 ? '#b8f28a' : '#ffe9a8' });
				}
			};
			next = requestAnimationFrame(draw);
			return () => {
				gone = true;
				cancelAnimationFrame(next);
			};
		};
	}

	function touch(event: PointerEvent, guest: Visitor) {
		event.stopPropagation();
		guest.jump();
		const at = scene();
		at.burst(10, { x: guest.x * at.W, y: guest.flies ? at.H * 0.46 : at.feet - 12, color: '#ffd23f' });
	}
</script>

<!-- Only for the eyes: a touch makes them jump, and nothing depends on it. -->
{#each guests as guest, i (guest.id)}
	<img alt="" role="presentation" draggable="false" onpointerdown={(event) => touch(event, guest)} out:fade={{ duration: calm ? 0 : 200 }} {@attach live(guest, i)} />
{/each}

<style>
	img { position: absolute; left: 0; top: 0; transform-origin: 50% 100%; image-rendering: pixelated; visibility: hidden; cursor: pointer; }
</style>
