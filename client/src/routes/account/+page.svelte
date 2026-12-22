<script lang="ts">
	import { page } from '$app/state';
	import { api, explain } from '#lib/api.ts';

	// The links in the emails. All of it is after the #, so no server writes the token into its log.
	const link = $derived(new URLSearchParams(page.url.hash.slice(1)));
	const id = $derived(link.get('id'));
	const token = $derived(link.get('token'));
	const isReset = $derived(link.get('do') === 'reset');
	const confirming = $derived(id && token && link.get('do') === 'confirm' ? api('/auth/email/confirm', { id, token }) : undefined);

	let password = $state('');
	let busy = $state(false);
	let done = $state(false);
	let trouble = $state('');

	async function reset(event: SubmitEvent) {
		event.preventDefault();
		if (busy) return;
		busy = true;
		trouble = '';
		try {
			await api('/auth/password/reset', { id, token, password });
			done = true;
		} catch (error) {
			trouble = explain(error);
		} finally {
			busy = false;
		}
	}
</script>

<svelte:head><title>Your account</title></svelte:head>

<main>
	<div aria-live="polite">
		{#if confirming}
			{#await confirming}
				<h1>One moment</h1>
				<p class="soft">Asking the game about this link</p>
			{:then}
				<h1>That is you</h1>
				<p class="soft">Your email is confirmed</p>
			{:catch error}
				<h1>That did not work</h1>
				<p class="soft">{explain(error)}. The passport can send you a new one</p>
			{/await}
		{:else if done}
			<h1>All set</h1>
			<p class="soft">Sign in with your new password</p>
		{:else if isReset && id && token}
			<h1>New password</h1>
			<p class="soft">All your devices will be signed out</p>
		{:else}
			<h1>Nothing here</h1>
			<p class="soft">This page needs the whole link from the email</p>
		{/if}
	</div>
	{#if isReset && id && token && !done}
		<form onsubmit={reset}>
			<label>New password<input bind:value={password} type="password" autocomplete="new-password" required minlength="10" maxlength="128" /><small>10 characters or more</small></label>
			<p class="trouble" aria-live="assertive">{trouble}</p>
			<button class="go" disabled={busy}>{busy ? 'One moment' : 'Save it'}</button>
		</form>
	{:else}
		<a class="go" href="/">To the game</a>
	{/if}
</main>

<style>
	main { display: grid; align-content: start; gap: 18px; max-width: 480px; min-height: 100dvh; margin: 0 auto; padding: calc(32px + env(safe-area-inset-top)) 20px calc(28px + env(safe-area-inset-bottom)); background: var(--panel); }
	h1 { font-size: 1.5rem; }
	form { display: grid; gap: 14px; }
	label { display: grid; gap: 4px; }
	small { color: var(--panel-muted); font-size: 1rem; }
	.trouble { color: var(--bad); }
	.trouble:empty { display: none; }
</style>
