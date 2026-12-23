<script lang="ts">
	import type { TrainerLook } from '#lib/api.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { calm, pen } from '#lib/game/pixels.ts';
	import type { Facing } from '#lib/game/tailor.ts';
	import { FACE, lookOf, type Part, randomLook } from '#lib/game/trainer.ts';
	import { drawChoice, drawMirror, MIRROR, ROWS } from '#lib/game/wardrobe.ts';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	const TURNS: Facing[] = ['down', 'left', 'up', 'right'];
	// svelte-ignore state_referenced_locally
	const isFirst = !game.passport!.look;
	// svelte-ignore state_referenced_locally
	let look = $state.raw<TrainerLook>(lookOf(game.passport));
	let turn = $state(0);
	let busy = $state(false);
	let trouble = $state('');

	function mirror(canvas: HTMLCanvasElement) {
		const c = pen(canvas);
		let frame = 0;
		const draw = (now: number) => {
			drawMirror(c, look, TURNS[turn], calm ? undefined : now / 1000);
			frame = requestAnimationFrame(draw);
		};
		frame = requestAnimationFrame(draw);
		return () => cancelAnimationFrame(frame);
	}

	function show(canvas: HTMLCanvasElement, look: TrainerLook, part: Part, at: number) {
		// Later, so the mirror and the button answer first on a slow phone.
		const soon = setTimeout(() => drawChoice(pen(canvas), look, part, at));
		return () => clearTimeout(soon);
	}

	async function save() {
		busy = true;
		trouble = '';
		try {
			await game.wear(look);
			game.closeDialog('look');
		} catch (error) {
			trouble = game.trouble(error);
		} finally {
			busy = false;
		}
	}
</script>

<Sheet labelledby="lookName" onclose={() => game.closeDialog('look')}>
	<div class="wardrobe">
		<div class="mirror">
			<canvas width={MIRROR.w} height={MIRROR.h} aria-hidden="true" {@attach mirror}></canvas>
			<div>
				<h2 id="lookName">{isFirst ? 'This is you' : 'Your look'}</h2>
				<p>{isFirst ? 'Your friends meet you like this. You can change it later in your passport' : 'Your friends see it too'}</p>
				<div class="pair">
					<button class="quiet" onclick={() => (turn = (turn + 1) % 4)}>Turn</button>
					<button class="quiet" onclick={() => (look = randomLook())}>Surprise me</button>
				</div>
			</div>
		</div>
		{#each ROWS as { part, title, names, colors } (part)}
			<fieldset>
				<legend>{title}</legend>
				<div class={[colors ? 'colors' : 'clothes', part]}>
					{#each names as name, i (i)}
						<label title={name}>
							<input type="radio" name={part} value={i} checked={look[part] === i} onchange={() => (look = { ...look, [part]: i })} aria-label={name} />
							{#if colors}<span style:background={colors[i]}></span>
							{:else}<canvas width={FACE} height={FACE} aria-hidden="true" {@attach (canvas) => show(canvas, look, part, i)}></canvas>{/if}
						</label>
					{/each}
				</div>
			</fieldset>
		{/each}
		<div class="sticky act">
			{#if trouble}<p class="trouble" aria-live="assertive">{trouble}</p>{/if}
			<button class="go" disabled={busy} onclick={save}>{busy ? 'One moment' : isFirst ? 'Go outside' : 'Wear it'}</button>
		</div>
	</div>
</Sheet>

<style>
	.mirror { position: sticky; top: -14px; z-index: 2; display: grid; grid-template-columns: 116px minmax(0, 1fr); gap: 18px; align-items: center; margin: -14px -12px 14px; padding: 20px 20px 14px; background: var(--panel); }
	.mirror canvas { width: 116px; height: 144px; background: linear-gradient(#a9d3dc 70%, #7fae6a 70%); clip-path: var(--notch); image-rendering: pixelated; }
	.mirror p { margin: 6px 0 12px; color: var(--panel-muted); font-size: 1rem; line-height: 1.35; }
	.mirror .quiet { padding: 0 8px; }
	fieldset { min-width: 0; margin-bottom: 16px; padding: 0; border: 0; }
	legend { margin-bottom: 6px; font-weight: 600; }
	.clothes { display: grid; grid-template-columns: repeat(auto-fill, minmax(74px, 1fr)); gap: 6px; }
	.colors { display: flex; flex-wrap: wrap; gap: 6px; }
	label { position: relative; display: grid; place-items: center; min-height: 44px; background: var(--panel-2); clip-path: var(--notch); cursor: pointer; }
	label:has(:checked) { background: var(--sun); }
	label:has(:focus-visible) { outline: 3px solid var(--panel-ink); outline-offset: -5px; }
	input { position: absolute; inset: 0; width: 100%; height: 100%; min-height: 0; opacity: 0; cursor: pointer; }
	label canvas { width: 72px; height: 72px; image-rendering: pixelated; pointer-events: none; }
	.colors label { width: 44px; }
	.colors span { width: 28px; height: 28px; pointer-events: none; }
	.trouble { color: var(--bad); }
</style>
