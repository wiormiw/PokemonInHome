<script lang="ts">
	import { api, explain, post } from '#lib/api.ts';

	type Account = { email: string; isConfirmed: boolean };

	let { ongone }: { ongone: () => void } = $props();
	let account = $state<Account>();
	let busy = $state(false);
	let open = $state<'password' | 'delete'>();
	let said = $state('');
	let isBad = $state(false);
	let current = $state('');
	let password = $state('');

	api<Account>('/auth/account').then((one) => (account = one), fail);

	function fail(error: unknown) {
		isBad = true;
		said = explain(error);
	}

	async function ask(question: () => Promise<void>, done: string) {
		if (busy) return;
		busy = true;
		isBad = false;
		said = '';
		try {
			await question();
			said = done;
		} catch (error) {
			fail(error);
		} finally {
			busy = false;
		}
	}

	const send = () => ask(() => post('/auth/email/send'), 'An email is on its way. Its link works for 2 hours');

	function change(event: SubmitEvent) {
		event.preventDefault();
		void ask(async () => {
			await api('/auth/password', { current, password });
			open = undefined;
			current = password = '';
		}, 'Your password is new. All other devices are signed out');
	}

	function remove(event: SubmitEvent) {
		event.preventDefault();
		void ask(async () => {
			await api('/auth/account/delete', { password: current });
			ongone();
		}, '');
	}
	function turn(next: 'password' | 'delete') {
		open = open === next ? undefined : next;
		current = said = '';
	}
</script>

<section>
	<h3>Account</h3>
	{#if account}
		<p>{account.email}<small>{account.isConfirmed ? 'Confirmed' : 'Not confirmed yet. Without that, a forgotten password can be hard to replace'}</small></p>
		<div class="tools">
			{#if !account.isConfirmed}<button class="quiet" type="button" disabled={busy} onclick={send}>Email the link</button>{/if}
			<button class="quiet" type="button" aria-expanded={open === 'password'} onclick={() => turn('password')}>Change password</button>
			<button class="quiet" type="button" aria-expanded={open === 'delete'} onclick={() => turn('delete')}>Delete account</button>
		</div>
	{/if}
	{#if open === 'password'}
		<form onsubmit={change}>
			<label>Password now<input bind:value={current} type="password" autocomplete="current-password" required maxlength="128" /></label>
			<label>New password<input bind:value={password} type="password" autocomplete="new-password" required minlength="10" maxlength="128" /><small>10 characters or more</small></label>
			<button class="quiet" disabled={busy}>{busy ? 'One moment' : 'Save new password'}</button>
		</form>
	{:else if open === 'delete'}
		<form onsubmit={remove}>
			<p>Your email, chats, friends, Pokédex and Pokémon are deleted for ever. Pokémon that you gave away stay with their trainers, without your name</p>
			<label>Your password<input bind:value={current} type="password" autocomplete="current-password" required maxlength="128" /></label>
			<button class="quiet last" disabled={busy}>{busy ? 'One moment' : 'Delete my account for ever'}</button>
		</form>
	{/if}
	<p class={{ said: true, isBad }} aria-live="polite">{said}</p>
</section>

<style>
	section, form { display: grid; gap: 12px; }
	section { padding: 14px 0 18px; border-top: 1px dashed #b39c74; }
	h3 { font: 400 1rem/1.4 var(--display); }
	p { overflow-wrap: anywhere; }
	small { display: block; margin-top: 4px; color: #6f5740; font-size: 1rem; }
	label { display: grid; gap: 4px; }
	.quiet { background: #3b2a1c; color: #f6ecd2; }
	.tools { display: flex; flex-wrap: wrap; gap: 6px; }
	.tools .quiet { flex: 1 1 auto; }
	.last { background: #97301f; }
	.quiet:disabled { opacity: .6; cursor: default; }
	@media (hover: hover) { .quiet:hover { background: #57402c; } .last:hover { background: #7c2417; } }
	input { background: #fffaf0; color: #3b2a1c; }
	.said:empty { display: none; }
	.isBad { color: #97301f; }
</style>
