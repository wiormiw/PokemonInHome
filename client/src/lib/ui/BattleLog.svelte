<script lang="ts">
	import type { FinishedBattle } from '#lib/api.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { longDate } from '#lib/game/kinds.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	const me = $derived(game.passport!.trainerName);
	const { won, lost, drawn, finished } = $derived(game.record ?? { won: 0, lost: 0, drawn: 0, finished: [] });
	const all = $derived(won + lost + drawn);
	const nameOf = (id: number) => game.species.get(id)?.name ?? 'Pokémon';
	const other = (one: FinishedBattle) => (one.challenger === me ? one.opponent : one.challenger);
	const result = (one: FinishedBattle) => (!one.winner ? `A draw with ${other(one)}` : one.winner === me ? `You won against ${other(one)}` : `${other(one)} won`);
	const teams = (one: FinishedBattle) => {
		const both = [{ who: 'You', team: one.challengerTeam }, { who: one.opponent, team: one.opponentTeam }];
		return one.challenger === me ? both : [{ who: 'You', team: one.opponentTeam }, { who: one.challenger, team: one.challengerTeam }];
	};
</script>

<Sheet labelledby="logName" onclose={() => game.closeDialog('battles')}>
	<h2 id="logName">Battle log</h2>
	{#if all}
		<p class="rate"><b>{Math.round((won / all) * 100)}%</b> won</p>
		<p class="soft">{won} won, {lost} lost{drawn ? `, ${drawn} without a winner` : ''}{all > finished.length ? `. These are the last ${finished.length}` : ''}</p>
	{:else}
		<p class="soft">No battle yet. Ask a friend who is online</p>
	{/if}
	<ul>
		{#each finished as one (one.id)}
			<li>
				<h3 class={{ won: one.winner === me }}>{result(one)}</h3>
				<small>{longDate(one.createdAt)}</small>
				<div class="pair">
					{#each teams(one) as { who, team } (who)}
						<div class="team">
							<small>{who}</small>
							<div>{#each team as each, i (i)}<img class={{ out: each.hasFainted }} src={sprite(each.speciesId, { shiny: each.isShiny })} alt={`${nameOf(each.speciesId)}${each.hasFainted ? ', out' : ''}`} title={nameOf(each.speciesId)} loading="lazy" />{/each}</div>
						</div>
					{/each}
				</div>
			</li>
		{/each}
	</ul>
	<div class="sticky"><button class="go" onclick={() => game.openDialog('friends')}>Back to your friends</button></div>
</Sheet>

<style>
	.rate { margin-top: 10px; font-size: 1.25rem; }
	.rate b { font: 400 3.5rem/.9 var(--display); color: var(--sun); }
	ul { margin: 0 0 18px; padding: 0; list-style: none; }
	li { padding: 14px 0; border-top: 1px solid var(--panel-2); }
	h3 { font: 400 1.5rem/1.1 var(--display); overflow-wrap: anywhere; }
	h3.won { color: var(--sun); }
	small { color: var(--panel-muted); font-size: .9375rem; overflow-wrap: anywhere; }
	.pair { margin-top: 10px; }
	.team { min-width: 0; padding: 8px 10px; background: var(--panel-2); clip-path: var(--notch); }
	.team > div { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); }
	img { width: 100%; max-width: 64px; aspect-ratio: 1; object-fit: contain; image-rendering: pixelated; }
	img.out { filter: grayscale(1); opacity: .4; }
</style>
