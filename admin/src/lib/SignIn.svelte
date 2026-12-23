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
	<div class="desk">
		<div><h1>Pokémon in Home</h1><p class="soft">For the staff. Players sign in to the game</p></div>
		<form onsubmit={signIn}>
			<label>Email<input type="email" bind:value={email} autocomplete="username" required /></label>
			<label>Password<input type="password" bind:value={password} autocomplete="current-password" required maxlength="128" /></label>
			<p class="trouble" aria-live="assertive">{desk.line}</p>
			<button class="main" disabled={busy}>{busy ? 'One moment' : 'Sign in'}</button>
		</form>
	</div>
	<!-- The town where every player starts, from the game. -->
	<picture><source srcset="/town-night.png" media="(prefers-color-scheme: dark)" /><img src="/town-day.png" alt="" width="1080" height="1200" /></picture>
</main>

<style>
	main { display: grid; grid-template-columns: minmax(0, 5fr) minmax(0, 7fr); min-height: 100vh; min-height: 100dvh; }
	.desk { display: grid; gap: 24px; align-content: center; width: min(360px, 100% - 48px); margin: 0 auto; padding: 48px 0; }
	picture { position: relative; }
	img { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; object-position: 50% 60%; image-rendering: pixelated; }
	@media (max-width: 760px) {
		main { grid-template-columns: minmax(0, 1fr); grid-template-rows: 30vh 1fr; }
		picture { grid-row: 1; }
		.desk { align-content: start; padding: 32px 0; }
	}
</style>
