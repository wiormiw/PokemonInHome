<script lang="ts">
	import { api, minute, type Overview, type Report, until } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
	import Face from '#lib/Face.svelte';
	import Suspend from '#lib/Suspend.svelte';
	import Wait from '#lib/Wait.svelte';

	const task = new Task();
	let overview = $state.raw<Overview>();
	let reports = $state.raw<Report[]>();
	let open = $state<string>();

	const load = () => task.run(async () => void ([overview, reports] = await Promise.all([api<Overview>('/admin/overview'), api<Report[]>('/admin/reports')])));
	void load();

	const close = async (one: Report) => {
		if (await task.run(() => api(`/admin/reports/${one.messageId}/close`, undefined, 'POST'))) await load();
	};
	async function suspended() {
		open = undefined;
		await load();
	}
	const isOut = (one: Report) => !!one.suspendedUntil && new Date(one.suspendedUntil).getTime() > Date.now();
	const title = $derived(!overview?.openReports ? 'Reports' : overview.openReports === 1 ? '1 message to look at' : `${overview.openReports} messages to look at`);
</script>

<div class="row head">
	<div>
		<h1>{title}</h1>
		{#if overview}<p class="soft">{overview.players} {overview.players === 1 ? 'player' : 'players'}, {overview.newThisWeek} new this week, {overview.online} online now</p>{/if}
	</div>
	<button onclick={load} disabled={task.busy}>Refresh</button>
</div>
<p class="trouble" aria-live="assertive">{task.trouble}</p>
{#if reports?.length}
	<ul>
		{#each reports as one (one.messageId)}
			<li>
				<Face {one} big />
				<div class="said">
					<div class="row"><h2>{one.trainerName}</h2><small>{minute(one.at)}</small></div>
					<!-- As the player saw it in the game. -->
					<blockquote>{one.text ?? 'Showed a Pokémon without words'}{#if one.nickname}<span>With a Pokémon named {one.nickname}</span>{/if}</blockquote>
					<small>Reported by {one.reporters.join(', ')}</small>
				</div>
				<div class={['act', { open: open === one.messageId }]}>
					{#if one.hasLeft}<span class="out">Deleted their account</span>{:else if isOut(one)}<span class="out">Suspended {until(one.suspendedUntil!)}</span>{/if}
					{#if open === one.messageId}
						<Suspend playerId={one.playerId} name={one.trainerName} ondone={suspended} onclose={() => (open = undefined)} />
					{:else}
						<div class="row">
							<button disabled={task.busy} onclick={() => close(one)}>Close report</button>
							{#if !one.hasLeft && !isOut(one) && desk.may('SuspendPlayers')}<button class="stop plain" onclick={() => (open = one.messageId)}>Suspend</button>{/if}
						</div>
					{/if}
				</div>
			</li>
		{/each}
	</ul>
{:else if reports}
	<p class="none">Nothing waits. When a player reports a message in the chat, it comes here</p>
{:else if !task.trouble}<Wait />{/if}

<style>
	ul { display: grid; padding: 0; list-style: none; }
	li { display: grid; grid-template-columns: auto minmax(0, 1fr) auto; gap: 16px 24px; align-items: start; padding: 24px 0; border-top: 1px solid var(--line); overflow-wrap: anywhere; }
	.said, .act { display: grid; gap: 8px; align-content: start; justify-items: start; }
	.act { justify-items: end; }
	.act .row { flex-direction: row-reverse; }
	/* The form gets its own line under the words, so nothing above it moves. */
	.open { grid-column: 2 / -1; justify-items: stretch; }
	blockquote { max-width: 60ch; padding: 12px 16px; background: var(--bar-on); color: var(--bar-ink); clip-path: var(--notch); font: 400 1.125rem/1.5 var(--pixel); white-space: pre-wrap; }
	blockquote span { display: block; color: var(--bar-soft); }
	.none { padding: 24px 0; border-top: 1px solid var(--line); color: var(--soft); }
	@media (max-width: 760px) {
		li { grid-template-columns: auto minmax(0, 1fr); gap: 12px 16px; }
		.act { grid-column: 1 / -1; justify-items: start; }
		.open { justify-items: stretch; }
		.act .row { flex-direction: row; }
	}
</style>
