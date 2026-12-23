<script lang="ts">
	import { tick } from 'svelte';
	import type { Game } from '#lib/game/game.svelte.ts';

	let { game }: { game: Game } = $props();
	/** Somebody reads it with the mouse or the keyboard on it, so it stays. */
	let held = $state(false);
	const news = $derived((game.mode === 'walk' || game.mode === 'start') && !game.voyage ? game.popups.find((one) => !one.isOld?.()) : undefined);

	const drop = () => {
		held = false;
		game.popups = game.popups.filter((one) => one !== news);
	};

	$effect(() => {
		if (!news || held) return;
		const timer = setTimeout(drop, 5000 + news.words.length * 50);
		return () => clearTimeout(timer);
	});

	/** Nothing outside of an open page can be pressed or read aloud, so it moves into the page. Svelte does not find it there, so it leaves by itself. */
	function place(box: HTMLElement) {
		void game.dialog;
		let isHere = true;
		void tick().then(() => {
			if (!isHere) return;
			held = false;
			([...document.querySelectorAll('dialog[open]')].at(-1) ?? document.body).append(box);
			box.showPopover();
		});
		return () => {
			isHere = false;
			box.remove();
		};
	}

	async function press() {
		const { to, deal } = news!;
		drop();
		if (!to) return;
		// A page of the same kind shows the old one until it opens again.
		game.dialog = null;
		await tick();
		game.openDialog(to, deal);
	}
</script>

{#if news}
	{#key news}
		<div class="popup" popover="manual" role="alert" {@attach place} onpointerenter={() => (held = true)} onpointerleave={() => (held = false)} onfocusin={() => (held = true)} onfocusout={() => (held = false)}>
			<button class="go" onclick={press}>{news.words}<small>{news.to ? 'Look' : 'OK'}</small></button>
		</div>
	{/key}
{/if}

<style>
	.popup { position: fixed; inset: calc(12px + env(safe-area-inset-top)) 0 auto; width: min(480px, 100vw - 24px); margin: 0 auto; padding: 0; border: 0; background: none; overflow: visible; }
	button { grid-template-columns: minmax(0, 1fr) auto; gap: 16px; width: 100%; padding: 6px 10px 8px; font: 400 1.5rem/1.2 var(--body); text-align: left; overflow-wrap: anywhere; }
	small { font-size: 1rem; text-decoration: underline; text-underline-offset: 4px; }
	@media (prefers-reduced-motion: no-preference) {
		.popup { animation: drop 260ms var(--out); }
		@keyframes drop { from { transform: translateY(-120%); } }
	}
</style>
