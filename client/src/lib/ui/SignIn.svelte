<script lang="ts">
	import { untrack } from 'svelte';
	import { api, ApiError, explain } from '#lib/api.ts';
	import { REGION_WORDS, type Region } from '#lib/game/land.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import Sheet from './Sheet.svelte';

	let { ondone, onclose, newcomer }: { ondone: (isNew: boolean) => void; onclose: () => void; newcomer: boolean } = $props();

	const HOMES: { region: Region; first: number }[] = [{ region: 'Kanto', first: 1 }, { region: 'Johto', first: 152 }, { region: 'Hoenn', first: 252 }];
	const FIELDS: Record<string, string> = { email: 'Email', password: 'Password', trainerName: 'Trainer name' };

	let isNew = $state(untrack(() => newcomer));
	let busy = $state(false);
	let trouble = $state('');
	let email = $state('');
	let password = $state('');
	let trainerName = $state('');
	let hometown = $state<Region>('Kanto');
	let isLost = $state(false);
	let isSent = $state(false);

	function turnTo(next: boolean) {
		isNew = next;
		isLost = isSent = false;
		trouble = '';
	}

	async function submit(event: SubmitEvent) {
		event.preventDefault();
		if (busy) return;
		busy = true;
		trouble = '';
		try {
			if (isLost) {
				await api('/auth/password/forgot', { email });
				isSent = true;
				return;
			}
			if (isNew) await api('/auth/register', { email, password, trainerName, hometown });
			await api('/auth/login', { email, password });
			ondone(isNew);
		} catch (error) {
			trouble = words(error);
			// The account can be there from a try whose answer was lost.
			if (error instanceof ApiError && error.code === 'account.email_taken') isNew = false;
		} finally {
			busy = false;
		}
	}

	function words(error: unknown) {
		if (!(error instanceof ApiError)) throw error;
		if (error.status === 401) return 'The email and the password do not fit together';
		if (error.code === 'account.email_taken') return 'This email has an account already. Sign in with its password';
		const [field] = Object.entries(error.fields);
		return field ? `${FIELDS[field[0][0].toLowerCase() + field[0].slice(1)] ?? field[0]}: ${field[1][0]}` : explain(error);
	}
</script>

<Sheet stays labelledby="signName" {onclose}>
	<h2 id="signName">{isNew ? 'Who are you?' : isLost ? 'Lost your key?' : 'Welcome back'}</h2>
	<p class="soft">{isNew ? 'Your Pokémon need to know where you live' : isLost ? 'We send you a link to choose a new password' : 'Your Pokémon are waiting'}</p>
	<div class="pair tabs">
		<button class="quiet" type="button" aria-pressed={isNew} onclick={() => turnTo(true)}>I am new here</button>
		<button class="quiet" type="button" aria-pressed={!isNew} onclick={() => turnTo(false)}>I have an account</button>
	</div>
	<form onsubmit={submit}>
		{#if isNew}
			<label>Trainer name<input bind:value={trainerName} name="trainerName" autocomplete="username" required minlength="3" maxlength="20" pattern="[A-Za-z0-9_]+" title="Letters, digits and _" /><small>3 to 20 letters, digits or _. Everybody can see it</small></label>
		{/if}
		<label>Email<input bind:value={email} name="email" type="email" autocomplete="email" required maxlength="254" /></label>
		{#if !isLost}<label>Password<input bind:value={password} name="password" type="password" autocomplete={isNew ? 'new-password' : 'current-password'} required minlength={isNew ? 10 : undefined} maxlength="128" />{#if isNew}<small>10 characters or more</small>{/if}</label>{/if}
		{#if isNew}
			<fieldset>
				<legend>Where is home?</legend>
				{#each HOMES as { region, first } (region)}
					<label class="home">
						<input type="radio" name="hometown" value={region} bind:group={hometown} />
						<span><b>{region}</b>{REGION_WORDS[region]}</span>
						<span class="starters">{#each [0, 3, 6] as i (i)}<img src={sprite(first + i)} alt="" width="54" height="54" />{/each}</span>
					</label>
				{/each}
			</fieldset>
		{/if}
		{#if isSent}<p aria-live="polite">If this address has an account, an email is on its way. Its link works for 2 hours. Look in the spam folder too</p>{/if}
		<p class="trouble" aria-live="assertive">{trouble}</p>
		<button class="go" disabled={busy}>{busy ? 'One moment' : isLost ? 'Send the link' : isNew ? 'Go outside' : 'Sign in'}</button>
		{#if !isNew && !isLost}<button class="quiet" type="button" onclick={() => { isLost = true; trouble = ''; }}>I forgot my password</button>{/if}
	</form>
</Sheet>

<style>
	.tabs { margin-bottom: 18px; }
	form, fieldset { display: grid; gap: 14px; }
	fieldset { gap: 6px; padding: 0; border: 0; }
	legend { margin-bottom: 6px; }
	label { display: grid; gap: 4px; font-size: 1rem; }
	small { color: var(--panel-muted); font-size: 1rem; }
	.home { position: relative; grid-template-columns: 1fr auto; align-items: center; min-height: 84px; padding: 8px 12px 8px 18px; background: var(--panel-2); clip-path: var(--notch); cursor: pointer; font-size: 1rem; line-height: 1.35; }
	.home input { position: absolute; inset: 0; min-height: 0; height: 100%; opacity: 0; cursor: pointer; }
	.home:has(:checked) { background: var(--panel-ink); color: var(--panel); }
	.home:has(:focus-visible) { outline: 3px solid var(--sun); outline-offset: -7px; }
	.home:has(:checked):has(:focus-visible) { outline-color: #b3541e; }
	.home b { display: block; margin-bottom: 4px; font: 400 1rem/1.4 var(--display); }
	.starters { display: flex; }
	.starters img { object-fit: none; margin-left: -8px; image-rendering: pixelated; }
	.trouble { color: var(--bad); }
	.trouble:empty { display: none; }
</style>
