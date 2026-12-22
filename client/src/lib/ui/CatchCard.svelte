<script lang="ts">
	import { resolve } from '$app/paths';
	import { explain } from '#lib/api.ts';
	import { CARD, drawCard, type Prize } from '#lib/game/card.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { rarityOf, spacedCode } from '#lib/game/kinds.ts';
	import { lookOf } from '#lib/game/trainer.ts';
	import Sheet from './Sheet.svelte';

	let { game, prize }: { game: Game; prize: Prize } = $props();
	let photo: HTMLCanvasElement;
	let trouble = $state('');
	let busy = $state(false);

	const label = $derived(`A card with ${prize.isShiny ? 'a shiny ' : ''}${prize.name}, caught by ${prize.trainerName}.${prize.code ? ` Code ${spacedCode(prize.code)}` : ''}`);
	const draw = () => drawCard(photo, prize, game.scene, game.wild, lookOf(game.passport));
	$effect(() => void draw());

	async function save() {
		busy = true;
		trouble = '';
		try {
			await game.needCode();
			await draw();
		} catch (error) {
			trouble = `${explain(error)}, so there is no code yet. Try it again`;
			return;
		} finally {
			busy = false;
		}
		const blob = await new Promise<Blob | null>((done) => photo.toBlob(done));
		if (!blob) return;
		const file = new File([blob], `${prize.name.toLowerCase()}.png`, { type: 'image/png' });
		// On a phone the share sheet can save it too.
		if (navigator.canShare?.({ files: [file] }) && matchMedia('(pointer: coarse)').matches) return void navigator.share({ files: [file] }).catch(() => {});
		const link = Object.assign(document.createElement('a'), { href: URL.createObjectURL(blob), download: file.name });
		link.click();
		setTimeout(() => URL.revokeObjectURL(link.href), 1000);
	}
</script>

<Sheet labelledby="cardName" onclose={() => game.closeCard()}>
	<div class={['print', { fine: rarityOf(prize) !== 'wild' }]}><canvas bind:this={photo} {...CARD} role="img" aria-label={label}></canvas></div>
	<h2 id="cardName">{prize.isShiny ? 'Shiny ' : ''}{prize.name} is yours</h2>
	<p class="soft" aria-live="polite">{trouble || prize.story}</p>
	<div class="act">
		<button class="go" onclick={() => game.closeCard()}>Keep walking</button>
		<div class="pair">
			<button class="quiet" onclick={save} disabled={busy}>Save picture</button>
			{#if prize.code}<a class="quiet" href={resolve('/card/[[code]]', { code: prize.code })} target="_blank">Check the code</a>{/if}
		</div>
	</div>
</Sheet>

<style>
	.print { position: relative; width: fit-content; margin: 0 auto 18px; overflow: clip; }
	canvas { display: block; max-width: 100%; height: min(54dvh, 600px); aspect-ratio: 4 / 5; }
	.fine::after { content: ''; position: absolute; inset: -20% -60%; background: linear-gradient(105deg, transparent 44%, rgb(255 255 255 / .55) 49%, rgb(255 255 255 / .55) 51%, transparent 56%); transform: translateX(-60%); animation: shine 1100ms 420ms var(--out) both; pointer-events: none; }
	@keyframes shine { to { transform: translateX(60%); } }
	@media (prefers-reduced-motion: reduce) { .fine::after { display: none; } }
</style>
