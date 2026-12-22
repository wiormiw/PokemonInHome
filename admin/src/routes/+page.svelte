<script lang="ts">
	import { api, minute, type Overview, type Report, until } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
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

<div class="row head"><h1>{title}</h1><button onclick={load} disabled={task.busy}>Refresh</button></div>
<p class="trouble" aria-live="assertive">{task.trouble}</p>
{#if reports?.length}
	<ul>
		{#each reports as one (one.messageId)}
			<li>
				<div class="said">
					<div class="row"><h2>{one.trainerName}</h2><small>{minute(one.at)}</small></div>
					<!-- As the player saw it in the game. -->
					<blockquote>{one.text ?? 'Showed a Pokémon without words'}{#if one.nickname}<span>With a Pokémon named {one.nickname}</span>{/if}</blockquote>
					<small>Reported by {one.reporters.join(', ')}</small>
				</div>
				<div class="act">
					{#if one.hasLeft}<span class="out">Deleted their account</span>{:else if isOut(one)}<span class="out">Suspended {until(one.suspendedUntil!)}</span>{/if}
					{#if open === one.messageId}
						<Suspend playerId={one.playerId} name={one.trainerName} ondone={suspended} onclose={() => (open = undefined)} />
					{:else}
						<div class="row">
							<button class="main" disabled={task.busy} onclick={() => close(one)}>Close report</button>
							{#if !one.hasLeft && !isOut(one) && desk.may('SuspendPlayers')}<button class="stop" onclick={() => (open = one.messageId)}>Suspend</button>{/if}
						</div>
					{/if}
				</div>
			</li>
		{/each}
	</ul>
{:else if reports}
	<p class="soft">Nothing waits. When a player reports a message in the chat, it comes here</p>
{:else if !task.trouble}<Wait />{/if}
{#if overview}
	<dl>
		<div><dt>Players</dt><dd>{overview.players}</dd></div>
		<div><dt>New this week</dt><dd>{overview.newThisWeek}</dd></div>
		<div><dt>Online now</dt><dd>{overview.online}</dd></div>
	</dl>
{/if}

<style>
	ul { display: grid; padding: 0; list-style: none; }
	li { display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 360px); gap: 16px 48px; padding: 24px 0; border-top: 1px solid var(--line); overflow-wrap: anywhere; }
	.said, .act { display: grid; gap: 12px; align-content: start; justify-items: start; }
	blockquote {
		max-width: 60ch; padding: 12px 16px; background: var(--bar-on); color: var(--bar-ink); font: 400 1rem/1.5 var(--pixel); white-space: pre-wrap;
		clip-path: polygon(0 6px, 3px 6px, 3px 3px, 6px 3px, 6px 0, calc(100% - 6px) 0, calc(100% - 6px) 3px, calc(100% - 3px) 3px, calc(100% - 3px) 6px, 100% 6px, 100% calc(100% - 6px), calc(100% - 3px) calc(100% - 6px), calc(100% - 3px) calc(100% - 3px), calc(100% - 6px) calc(100% - 3px), calc(100% - 6px) 100%, 6px 100%, 6px calc(100% - 3px), 3px calc(100% - 3px), 3px calc(100% - 6px), 0 calc(100% - 6px));
	}
	blockquote span { display: block; color: var(--bar-soft); }
	dl { display: flex; flex-wrap: wrap; gap: 8px 32px; padding-top: 16px; border-top: 1px solid var(--line); font-size: .875rem; font-variant-numeric: tabular-nums; }
	dl div { display: flex; gap: 8px; }
	dt { color: var(--soft); }
	dd { margin: 0; font-weight: 600; }
	@media (max-width: 760px) { li { grid-template-columns: minmax(0, 1fr); } }
</style>
