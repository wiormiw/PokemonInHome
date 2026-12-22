<script lang="ts">
	import { api } from './api.ts';
	import { desk, Task } from './desk.svelte.ts';

	let { playerId, name, ondone, onclose }: { playerId: string; name: string; ondone: () => void; onclose: () => void } = $props();
	const task = new Task();
	// The server refuses more than 7 days from a moderator.
	const spans = $derived([1, 3, 7, ...(desk.me?.role === 'Admin' ? [30, 365, 0] : [])]);
	let days = $state(1);
	let reason = $state('');

	async function submit(event: SubmitEvent) {
		event.preventDefault();
		if (await task.run(() => api(`/admin/players/${playerId}/suspension`, { days: days || null, reason }))) ondone();
	}
</script>

<form onsubmit={submit}>
	<label>How long<select bind:value={days}>{#each spans as span (span)}<option value={span}>{span ? `${span} ${span === 1 ? 'day' : 'days'}` : 'For ever'}</option>{/each}</select></label>
	<label>Reason<input bind:value={reason} required maxlength="200" /><small>{name} reads this at the next sign-in</small></label>
	<p class="trouble" aria-live="assertive">{task.trouble}</p>
	<div class="row"><button class="main" disabled={task.busy}>Suspend {name}</button><button type="button" onclick={onclose}>Cancel</button></div>
</form>

<style>
	form { max-width: 420px; }
</style>
