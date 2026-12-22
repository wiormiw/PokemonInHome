<script lang="ts">
	import { onMount } from 'svelte';
	import { closedBy } from '#lib/collection.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { spacedId } from '#lib/game/kinds.ts';
	import { REGIONS, type Region } from '#lib/game/land.ts';
	import { calm, pen, sleep } from '#lib/game/pixels.ts';
	import { drawFace, FACE, lookOf } from '#lib/game/trainer.ts';
	import Account from './Account.svelte';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	let busy = $state(false);
	let trouble = $state('');
	let fresh = $state<Region>();

	const pass = $derived(game.passport!);
	const species = $derived([...game.species.values()]);
	const caught = $derived(new Set(game.pokedex?.entries.filter((one) => one.caughtAt).map((one) => one.speciesId)));
	const short = $derived(closedBy(pass.openRegions, species, caught));
	const rows = $derived(
		REGIONS.map((region) => {
			const local = species.filter((one) => one.region === region);
			const open = pass.openRegions.includes(region);
			const count = `${local.filter((one) => caught.has(one.id)).length} of ${local.length} caught`;
			const here = region === pass.region;
			const text = here ? `You are here. ${count}` : open ? count : pass.canOpenRegion ? 'Your stamp is ready' : `Closed. Catch more than half of ${short ?? 'your regions'} first`;
			return { region, open, here, text, go: !here && (open || pass.canOpenRegion) };
		})
	);

	onMount(() => {
		game.refresh().catch((error) => (trouble = game.trouble(error)));
	});

	async function travel(region: Region) {
		busy = true;
		trouble = '';
		const isNew = !pass.openRegions.includes(region);
		try {
			await game.travel(region);
			if (isNew) {
				fresh = region;
				await sleep(calm ? 200 : 1100);
			}
			await game.arrive(region, isNew);
		} catch (error) {
			trouble = game.trouble(error);
		} finally {
			busy = false;
		}
	}

	async function signOut() {
		busy = true;
		trouble = await game.signOut();
		busy = false;
	}
</script>

<Sheet labelledby="passName" onclose={() => game.closeDialog('passport')}>
	<div class="passport">
		<h2 id="passName">Passport</h2>
		<div class="page">
			<button class="photo" aria-label="Change how you look" onclick={() => game.openDialog('look')}><canvas width={FACE} height={FACE} {@attach (canvas) => drawFace(pen(canvas), lookOf(pass))}></canvas><span>Change</span></button>
			<dl>
				<dt>Name</dt><dd>{pass.trainerName}</dd>
				<dt>Trainer ID</dt><dd>{spacedId(pass.trainerId)}</dd>
				<dt>Hometown</dt><dd>{pass.hometown}</dd>
			</dl>
		</div>
		<button class="quiet record" onclick={() => game.openDialog('trainer')}>Trainer card</button>
		<p class="trouble" aria-live="polite">{trouble}</p>
		{#each rows as { region, open, here, text, go } (region)}
			<div class="visa">
				<div><h3>{region}</h3><small>{text}</small></div>
				<div class="entry">
					{#if open}<div class={['stamp', region, { fresh: fresh === region }]}>{region}<small>{region === pass.hometown ? 'home' : 'entry'}</small></div>{/if}
					{#if go && !here}<button class="quiet" disabled={busy} onclick={() => travel(region)}>{open ? 'Go to' : 'Open'} {region}</button>{/if}
				</div>
			</div>
		{/each}
		<Account ongone={() => game.goodbye()} />
		<div class="strip" aria-hidden="true">P&lt;{pass.hometown.toUpperCase()}&lt;&lt;{pass.trainerName.toUpperCase()}&lt;&lt;&lt;&lt;{pass.trainerId}{'<'.repeat(20)}</div>
		<div class="pair">
			<button class="quiet" disabled={busy} onclick={signOut}>Sign out</button>
			<button class="quiet" onclick={() => game.closeDialog('passport')}>Back to the map</button>
		</div>
	</div>
</Sheet>

<style>
	:global(dialog:has(.passport)) { background: #ecdfc0; color: #3b2a1c; }
	.quiet { background: #3b2a1c; color: #f6ecd2; }
	.quiet:disabled { opacity: .6; cursor: default; }
	@media (hover: hover) { .quiet:hover { background: #57402c; } }
	.page { display: grid; grid-template-columns: 100px 1fr; gap: 18px; align-items: center; margin: 14px 0 20px; }
	.photo { padding: 0; border: 0; background: #3b2a1c; color: #f6ecd2; font-size: 1rem; cursor: pointer; }
	.photo span { display: block; padding: 7px 0 8px; }
	canvas { display: block; width: 100px; height: 100px; image-rendering: pixelated; background: #cdd9cf; }
	dl { display: grid; grid-template-columns: auto 1fr; gap: 5px 16px; }
	dt, .visa small { color: #6f5740; }
	dd { margin: 0; font-weight: 600; font-variant-numeric: tabular-nums; overflow-wrap: anywhere; }
	.record { width: 100%; margin-bottom: 18px; }
	.trouble { margin-bottom: 14px; color: #97301f; font-weight: 600; }
	.trouble:empty { display: none; }
	.visa { display: grid; grid-template-columns: 1fr auto; gap: 4px 14px; align-items: center; min-height: 92px; padding: 14px 0; border-top: 1px dashed #b39c74; }
	h3 { font: 400 1rem/1.4 var(--display); }
	.visa small { display: block; margin-top: 4px; font-size: 1rem; }
	.entry { display: grid; gap: 12px; justify-items: end; }
	.stamp { display: grid; place-content: center; width: 104px; height: 64px; border: 3px solid currentColor; color: #a33b2c; font: 400 1rem/1.4 var(--display); text-align: center; rotate: -7deg; }
	.stamp.Johto { color: #8f5414; rotate: 5deg; }
	.stamp.Hoenn { color: #1a6b60; rotate: -3deg; }
	.stamp small { margin-top: 2px; color: inherit; font: 400 1rem var(--body); }
	.stamp.fresh { animation: press 360ms var(--out); }
	@keyframes press { from { transform: scale(2); opacity: 0; } }
	.strip { padding: 10px 0 14px; border-top: 1px dashed #b39c74; overflow: hidden; white-space: nowrap; color: #6f5740; font: 400 .875rem/1.5 ui-monospace, monospace; letter-spacing: .06em; }
	@media (prefers-reduced-motion: reduce) { .stamp.fresh { animation: none; } }
</style>
