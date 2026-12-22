<script lang="ts">
	import { goto } from '$app/navigation';
	import { resolve } from '$app/paths';
	import { page } from '$app/state';
	import { api, ApiError, type Card, explain } from '#lib/api.ts';
	import { type Print, printOf } from '#lib/game/card.ts';
	import { finishOf, longDate, spacedCode, spacedId } from '#lib/game/kinds.ts';
	import HoloCard from '#lib/ui/HoloCard.svelte';

	const NOW = { WithTrainer: 'Still with', WithSomebodyElse: 'With another trainer', Free: 'Back in the wild' };
	const code = $derived((page.params.code ?? '').toUpperCase().replace(/[^0-9A-Z]/g, ''));
	let typed = $state('');
	let tries = $state(0);
	let isBusy = $state(false);
	/** The last answer. It stays on the screen until the next one is here, so nothing jumps. */
	let found = $state.raw<{ card: Card; print: Print }>();
	let trouble = $state.raw<unknown>();

	$effect(() => {
		void tries;
		if (!code) return;
		let isLate = false;
		isBusy = true;
		api<Card>(`/cards/${code}`)
			.then((card) => {
				if (isLate) return;
				found = { card, print: printOf(card) };
				trouble = undefined;
				typed = '';
			}, (error: unknown) => {
				if (isLate) return;
				found = undefined;
				trouble = error;
			})
			.finally(() => {
				if (!isLate) isBusy = false;
			});
		return () => (isLate = true);
	});

	function check(event: SubmitEvent) {
		event.preventDefault();
		const next = typed.toUpperCase().replace(/[^0-9A-Z]/g, '');
		if (!next) return;
		if (next === code) tries++;
		else void goto(resolve('/card/[[code]]', { code: next }), { reset: false });
	}
</script>

<svelte:head><title>Is this card real?</title></svelte:head>

<main>
	<div class={{ busy: isBusy }} aria-live="polite" aria-busy={isBusy}>
		{#if !code}
			<h1>Is it real?</h1>
			<p class="soft">Each card has a code. Type it here, and the game says what it knows</p>
		{:else if found}
			{const { card, print } = $derived(found)}
			<h1>This one is real</h1>
			<p class="soft">If the picture shows something else, do not believe the picture</p>
			<HoloCard {print} label={`${finishOf(card).name} card with ${card.isShiny ? 'a shiny ' : ''}${card.speciesName}, level ${card.level}`} />
			<dl>
				<dt>Print</dt><dd>{finishOf(card).name}</dd>
				<dt>Caught by</dt><dd>{card.caughtBy}, {spacedId(card.trainerId)}</dd>
				<dt>Caught on</dt><dd>{longDate(card.caughtAt)}</dd>
				<dt>Now</dt><dd>{NOW[card.state]}{card.state === 'WithTrainer' ? ` ${card.caughtBy}` : ''}</dd>
				<dt>Code</dt><dd>{spacedCode(card.code)}</dd>
			</dl>
		{:else if trouble instanceof ApiError && trouble.status === 404}
			<h1>Not from this game</h1>
			<p class="soft">There is no card with this code. Somebody made this picture, or the code has a typing mistake</p>
		{:else if trouble}
			<h1>No answer</h1>
			<p class="soft">{explain(trouble)}, so nobody knows yet. Check it again</p>
		{:else}
			<h1>One moment</h1>
			<p class="soft">Asking the game about this code</p>
		{/if}
	</div>
	<form onsubmit={check}>
		<label>Code on the picture<input bind:value={typed} maxlength="12" autocomplete="off" autocapitalize="characters" spellcheck="false" placeholder={code ? spacedCode(code) : ''} required /></label>
		<button class="quiet" disabled={isBusy}>{isBusy ? 'Checking' : 'Check'}</button>
	</form>
	<a class="go" href="/">To the game</a>
</main>

<style>
	main { --card: 62dvh; display: grid; align-content: start; gap: 18px; max-width: 480px; min-height: 100dvh; margin: 0 auto; padding: calc(32px + env(safe-area-inset-top)) 20px calc(28px + env(safe-area-inset-bottom)); background: var(--panel); }
	h1 { font-size: 1.5rem; }
	.busy { opacity: .7; }
	dl { display: grid; grid-template-columns: auto 1fr; gap: 5px 16px; }
	dt { color: var(--panel-muted); }
	dd { margin: 0; font-weight: 600; font-variant-numeric: tabular-nums; overflow-wrap: anywhere; }
	form { display: grid; grid-template-columns: minmax(0, 1fr) auto; gap: 8px; align-items: end; }
	label { display: grid; gap: 4px; font-size: 1rem; }
	form .quiet { min-width: 116px; }
</style>
