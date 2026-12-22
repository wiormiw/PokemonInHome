<script lang="ts">
	import { goto } from '$app/navigation';
	import { resolve } from '$app/paths';
	import { page } from '$app/state';
	import { api, ApiError, type Card, explain } from '#lib/api.ts';
	import { longDate, rarityName, spacedCode, spacedId } from '#lib/game/kinds.ts';
	import { sprite } from '#lib/game/sprites.ts';

	const NOW = { WithTrainer: 'Still with', WithSomebodyElse: 'With another trainer', Free: 'Back in the wild' };
	const code = $derived((page.params.code ?? '').toUpperCase().replace(/[^0-9A-Z]/g, ''));
	let typed = $state('');
	let tries = $state(0);
	const answer = $derived.by(() => {
		void tries;
		return code ? api<Card>(`/cards/${code}`) : undefined;
	});

	function check(event: SubmitEvent) {
		event.preventDefault();
		const next = typed.toUpperCase().replace(/[^0-9A-Z]/g, '');
		if (!next) return;
		if (next === code) tries++;
		else void goto(resolve('/card/[[code]]', { code: next }));
	}
</script>

<svelte:head><title>Is this card real?</title></svelte:head>

<main>
	<div aria-live="polite">
		{#if !answer}
			<h1>Is it real?</h1>
			<p class="soft">Each card has a code. Type it here, and the game says what it knows</p>
		{:else}
			{#await answer}
				<h1>One moment</h1>
				<p class="soft">Asking the game about this code</p>
			{:then card}
				<h1>This one is real</h1>
				<p class="soft">If the picture shows something else, do not believe the picture</p>
				<div class="portrait"><img src={sprite(card.speciesId, { shiny: card.isShiny, moving: true })} alt="" /></div>
				<dl>
					<dt>Pokémon</dt><dd>{card.speciesName}</dd>
					{#if rarityName(card)}<dt>Kind</dt><dd>{rarityName(card)}</dd>{/if}
					<dt>Level</dt><dd>{card.level}</dd>
					<dt>Caught by</dt><dd>{card.caughtBy}, {spacedId(card.trainerId)}</dd>
					<dt>Caught on</dt><dd>{longDate(card.caughtAt)}</dd>
					<dt>Now</dt><dd>{NOW[card.state]}{card.state === 'WithTrainer' ? ` ${card.caughtBy}` : ''}</dd>
					<dt>Code</dt><dd>{spacedCode(card.code)}</dd>
				</dl>
			{:catch error}
				{#if error instanceof ApiError && error.status === 404}
					<h1>Not from this game</h1>
					<p class="soft">There is no card with this code. Somebody made this picture, or the code has a typing mistake</p>
				{:else}
					<h1>No answer</h1>
					<p class="soft">{explain(error)}, so nobody knows yet. Check it again</p>
				{/if}
			{/await}
		{/if}
	</div>
	<form onsubmit={check}>
		<label>Code on the picture<input bind:value={typed} maxlength="12" autocomplete="off" autocapitalize="characters" spellcheck="false" placeholder={code ? spacedCode(code) : ''} required /></label>
		<button class="quiet">Check</button>
	</form>
	<a class="go" href="/">To the game</a>
</main>

<style>
	main { display: grid; align-content: start; gap: 18px; max-width: 480px; min-height: 100dvh; margin: 0 auto; padding: calc(32px + env(safe-area-inset-top)) 20px calc(28px + env(safe-area-inset-bottom)); background: var(--panel); }
	h1 { font-size: 3rem; }
	.portrait { display: grid; place-items: end center; height: 188px; margin: 0 -20px 18px; padding-bottom: 28px; background: #74b653; }
	.portrait img { height: 124px; image-rendering: pixelated; }
	dl { display: grid; grid-template-columns: auto 1fr; gap: 5px 16px; }
	dt { color: var(--panel-muted); }
	dd { margin: 0; font-weight: 600; font-variant-numeric: tabular-nums; overflow-wrap: anywhere; }
	form { display: grid; grid-template-columns: minmax(0, 1fr) auto; gap: 8px; align-items: end; }
	label { display: grid; gap: 4px; font-size: .9375rem; }
	form .quiet { background: var(--panel-2); }
</style>
