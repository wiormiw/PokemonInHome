<script lang="ts">
	import { api } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';

	const task = new Task();
	let current = $state('');
	let password = $state('');
	let said = $state('');

	async function change(event: SubmitEvent) {
		event.preventDefault();
		said = '';
		if (!(await task.run(() => api('/auth/password', { current, password })))) return;
		current = password = '';
		said = 'Your password is new. All other devices are signed out';
	}
</script>

<div><h1>You</h1><p class="soft">{desk.me?.email}, {desk.me?.role.toLowerCase()}</p></div>
<form onsubmit={change}>
	<h2>Change your password</h2>
	<label>Password now<input type="password" bind:value={current} autocomplete="current-password" required maxlength="128" /></label>
	<label>New password<input type="password" bind:value={password} autocomplete="new-password" required minlength="10" maxlength="128" /><small>10 characters or more</small></label>
	<p class="trouble" aria-live="assertive">{task.trouble}</p>
	<p class="said" aria-live="polite">{said}</p>
	<div><button class="main" disabled={task.busy}>Save new password</button></div>
</form>

<style>
	form { max-width: 420px; }
</style>
