<script lang="ts">
	import { resolve } from '$app/paths';
	import { explain } from '#lib/api.ts';
	import { drawCard, type Prize, savePicture } from '#lib/game/card.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { finishOf, spacedCode } from '#lib/game/kinds.ts';
	import HoloCard from './HoloCard.svelte';
	import Sheet from './Sheet.svelte';

	/** `back` is the button for who comes from the box. */
	let { game, prize, back, onclose }: { game: Game; prize: Prize; back?: string; onclose: () => void } = $props();
	let photo = $state<HTMLCanvasElement>();
	let trouble = $state('');
	let busy = $state(false);

	const label = $derived(`${finishOf(prize).name} card with ${prize.isShiny ? 'a shiny ' : ''}${prize.name}, caught by ${prize.trainerName}.${prize.code ? ` Code ${spacedCode(prize.code)}` : ''}`);

	async function save() {
		busy = true;
		trouble = '';
		try {
			if (!prize.code) await drawCard(photo!, await game.needCode());
		} catch (error) {
			trouble = `${explain(error)}, so there is no code yet. Try it again`;
			return;
		} finally {
			busy = false;
		}
		await savePicture(photo!, prize.name);
	}
</script>

<Sheet labelledby="cardName" {onclose}>
	<HoloCard print={prize} {label} bind:canvas={photo} />
	<h2 id="cardName">{prize.isShiny ? 'Shiny ' : ''}{prize.name}{back ? '' : ' is yours'}</h2>
	<p class="soft" aria-live="polite">{trouble || prize.story}</p>
	<div class="act">
		<button class="go" onclick={onclose}>{back ?? 'Keep walking'}</button>
		<div class="pair">
			<button class="quiet" onclick={save} disabled={busy}>Save picture</button>
			{#if prize.code}<a class="quiet" href={resolve('/card/[[code]]', { code: prize.code })} target="_blank">Check the code</a>{/if}
		</div>
	</div>
</Sheet>
