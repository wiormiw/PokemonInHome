<script lang="ts">
	import { onMount } from 'svelte';
	import { api, type BattleRecord, type Friend, type Owned, type TrainerRecord } from '#lib/api.ts';
	import { drawTrainerCard, savePicture, TRAINER_CARD } from '#lib/game/card.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { lastTeam, statsOf } from '#lib/record.ts';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	let photo: HTMLCanvasElement;
	let label = $state('');
	let trouble = $state('');
	let busy = $state(false);

	/** All of it is asked for now, so a picture never shows old numbers. */
	async function draw() {
		busy = true;
		trouble = '';
		try {
			const [record, battles, friends, box] = await Promise.all([
				api<TrainerRecord>('/passport/record'), api<BattleRecord>('/battles'), api<Friend[]>('/friends'), api<{ items: Owned[] }>('/pokemon?pageSize=3'), game.refresh()
			]);
			const pass = game.passport!;
			const team = lastTeam(battles, pass.trainerName);
			const stats = statsOf(record, battles, game.pokedex!.entries.filter((one) => one.caughtAt).length, game.species.size, friends.filter((one) => one.state === 'Friend').length);
			// Before the first battle, the newest ones stand there.
			await drawTrainerCard(photo, pass, record.since, stats, team.length ? team : box.items.map((one) => ({ ...one, hasFainted: false })));
			label = `The trainer card of ${pass.trainerName}. ${stats.map(({ name, value }) => `${name}: ${value}`).join('. ')}`;
		} catch (error) {
			trouble = game.trouble(error);
		} finally {
			busy = false;
		}
	}
	onMount(() => void draw());
</script>

<Sheet labelledby="trainerName" onclose={() => game.closeDialog('trainer')}>
	<h2 id="trainerName">Trainer card</h2>
	<p class="soft" aria-live="polite">{trouble || (label ? 'Everything you did until now' : 'Counting')}</p>
	<canvas bind:this={photo} {...TRAINER_CARD} role="img" aria-label={label} class={{ empty: !label }}></canvas>
	<div class="act">
		{#if label}<button class="go" onclick={() => savePicture(photo, `trainer-${game.passport!.trainerName}`)}>Save picture</button>
		{:else}<button class="go" disabled={busy} onclick={draw}>{trouble ? 'Try again' : 'One moment'}</button>{/if}
		{#if game.mode === 'start'}<button class="quiet" onclick={() => game.closeDialog('trainer')}>{game.way}</button>
		{:else}<button class="quiet" onclick={() => game.openDialog('passport')}>Back to the passport</button>{/if}
	</div>
</Sheet>

<style>
	canvas { display: block; max-width: 100%; max-height: 48dvh; margin: 0 auto 18px; }
	/* It keeps its place, so nothing jumps when the numbers come. */
	.empty { opacity: 0; }
</style>
