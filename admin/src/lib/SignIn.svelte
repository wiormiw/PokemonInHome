<script lang="ts">
	import { api } from './api.ts';
	import { desk } from './desk.svelte.ts';

	let email = $state('');
	let password = $state('');
	let busy = $state(false);

	async function signIn(event: SubmitEvent) {
		event.preventDefault();
		busy = true;
		try {
			await api('/auth/login', { email, password });
			await desk.open();
		} catch (error) {
			desk.line = (error as Error).message;
		} finally {
			busy = false;
		}
	}
</script>

<main>
	<div><h1>Pokémon in Home</h1><p class="soft">For the staff. Players sign in to the game</p></div>
	<form onsubmit={signIn}>
		<label>Email<input type="email" bind:value={email} autocomplete="username" required /></label>
		<label>Password<input type="password" bind:value={password} autocomplete="current-password" required maxlength="128" /></label>
		<p class="trouble" aria-live="assertive">{desk.line}</p>
		<button class="main" disabled={busy}>{busy ? 'One moment' : 'Sign in'}</button>
	</form>
</main>

<style>
	main { display: grid; gap: 24px; width: min(360px, 100% - 32px); margin: 15vh auto 0; }
	h1 { font: 400 1.5rem/1.25 var(--pixel); }
</style>
