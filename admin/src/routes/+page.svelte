<script lang="ts">
	import { api, minute, type Overview, type Report, until } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
	import Suspend from '#lib/Suspend.svelte';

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
</script>

{#if overview}
	<dl class="num">
		<div><dt>Players</dt><dd>{overview.players}</dd></div>
		<div><dt>New this week</dt><dd>{overview.newThisWeek}</dd></div>
		<div><dt>Online now</dt><dd>{overview.online}</dd></div>
		<div><dt>Open reports</dt><dd>{overview.openReports}</dd></div>
	</dl>
{/if}
<div class="row head"><h1>Reports</h1><button onclick={load} disabled={task.busy}>Look again</button></div>
<p class="trouble" aria-live="assertive">{task.trouble}</p>
{#if reports?.length}
	<ul class="list">
		{#each reports as one (one.messageId)}
			<li>
				<div class="row"><h2>{one.trainerName}</h2><small>{minute(one.at)}</small>{#if one.hasLeft}<span class="out">Deleted their account</span>{:else if isOut(one)}<span class="out">Suspended {until(one.suspendedUntil!)}</span>{/if}</div>
				<blockquote>{one.text ?? 'Showed a Pokémon without words'}{#if one.nickname}<small>With a Pokémon named {one.nickname}</small>{/if}</blockquote>
				<small>Reported by {one.reporters.join(', ')}</small>
				{#if open === one.messageId}
					<Suspend playerId={one.playerId} name={one.trainerName} ondone={suspended} onclose={() => (open = undefined)} />
				{:else}
					<div class="row">
						<button class="main" disabled={task.busy} onclick={() => close(one)}>Close report</button>
						{#if !one.hasLeft && desk.may('SuspendPlayers')}<button class="stop" onclick={() => (open = one.messageId)}>Suspend {one.trainerName}</button>{/if}
					</div>
				{/if}
			</li>
		{/each}
	</ul>
{:else if reports}
	<p class="soft">No open reports. Players report a message from the chat</p>
{/if}

<style>
	dl { display: grid; grid-template-columns: repeat(auto-fit, minmax(140px, 1fr)); gap: 16px; padding-bottom: 24px; border-bottom: 1px solid var(--line); }
	dt { color: var(--soft); font-size: .875rem; }
	dd { margin: 0; font-size: 2rem; font-weight: 600; line-height: 1.25; }
	.head { justify-content: space-between; }
	blockquote { padding: 12px 16px; border-radius: 8px; background: var(--ground); white-space: pre-wrap; }
	blockquote small { display: block; }
</style>
