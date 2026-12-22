<script lang="ts">
	import { drawFace, FACE, lookOf } from '#lib/game/trainer.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { pen } from '#lib/game/pixels.ts';

	let { game, tall = $bindable(0) }: { game: Game; tall?: number } = $props();
	const caught = $derived(game.pokedex?.entries.filter((one) => one.caughtAt).length ?? 0);
	let menu = $state<HTMLElement>();

	/** Up and down go through the menu, the same as on the old consoles. */
	function key(event: KeyboardEvent) {
		if (game.dialog || !menu || (event.key !== 'ArrowUp' && event.key !== 'ArrowDown')) return;
		event.preventDefault();
		const all = [...menu.querySelectorAll<HTMLElement>('button, input')];
		const at = all.indexOf(document.activeElement as HTMLElement);
		all[at < 0 ? 0 : (at + (event.key === 'ArrowDown' ? 1 : all.length - 1)) % all.length].focus();
	}

	let trouble = $state('');
	const leave = async () => (trouble = await game.signOut());
</script>

<svelte:window onkeydown={key} />

<div class="logo">
	<h1><span>Pokémon</span> in Home</h1>
	{#if !game.go}<p role="status">{game.head}. {game.line}</p>{/if}
</div>

{#if game.go}
	<nav class="window" aria-label="Start" bind:this={menu} bind:offsetHeight={tall}>
		<p role="status">{trouble || game.head}</p>
		{#if game.passport}
			<button class="main" onclick={() => game.press()}>
				<canvas width={FACE} height={FACE} aria-hidden="true" {@attach (canvas) => drawFace(pen(canvas), lookOf(game.passport))}></canvas>
				<span><b>Go on</b>{game.line}<small>{caught} of {game.species.size} caught</small></span>
			</button>
			<button onclick={() => game.openDialog('box')}>Box</button>
			<button onclick={() => game.openDialog('pokedex')}>Pokédex</button>
			<button onclick={() => game.openDialog('trainer')}>Trainer card</button>
			<button onclick={leave}>Sign out</button>
		{:else}
			<button class="main" onclick={() => game.enter(true)}><span><b>New game</b>{game.line}</span></button>
			<button onclick={() => game.enter(false)}>I have an account</button>
		{/if}
		<div class="levels">
			<label>Music<input type="range" max="100" step="10" value={game.volume.isMuted ? 0 : game.volume.music} oninput={(event) => game.setVolume({ music: +event.currentTarget.value, isMuted: false })} /></label>
			<label>Sounds<input type="range" max="100" step="10" value={game.volume.effects} oninput={(event) => { game.setVolume({ effects: +event.currentTarget.value }); game.sound('press'); }} /></label>
		</div>
	</nav>
{/if}

<style>
	.logo { align-self: start; padding-top: clamp(12px, 9vh, 88px); text-align: center; }
	/* An edge around the letters, and a second one below, so they look cut out of wood. */
	h1 { --e: #10261f; font-size: 1.5rem; line-height: 1.5; color: #f7faf2; text-shadow: 3px 0 var(--e), -3px 0 var(--e), 0 3px var(--e), 0 -3px var(--e), 3px 3px var(--e), -3px 3px var(--e), 3px -3px var(--e), -3px -3px var(--e), 0 6px var(--e); }
	h1 span { display: block; color: var(--sun); font-size: 2.5rem; line-height: 1.25; text-shadow: 3px 0 var(--e), -3px 0 var(--e), 0 3px var(--e), 0 -3px var(--e), 3px 3px var(--e), -3px 3px var(--e), 3px -3px var(--e), -3px -3px var(--e), 0 6px #c98a12, 3px 6px #c98a12, -3px 6px #c98a12, 0 9px var(--e), 3px 9px var(--e), -3px 9px var(--e), 6px 6px var(--e), -6px 6px var(--e); }
	p { margin: 0; text-align: center; }
	.logo p { margin-top: 20px; color: #f7faf2; text-shadow: 2px 0 var(--sky), -2px 0 var(--sky), 0 2px var(--sky), 0 -2px var(--sky); }
	nav p { color: var(--panel-ink); grid-column: 1 / -1; padding: 2px 12px 10px; border-bottom: 3px solid var(--panel-2); }
	nav { display: grid; grid-template-columns: 1fr 1fr; background: var(--panel); pointer-events: auto; }
	button { position: relative; min-height: 48px; padding: 6px 12px 6px 30px; border: 0; background: none; color: var(--panel-ink); font: 400 1rem/1.3 var(--body); text-align: left; cursor: pointer; }
	.main { display: flex; grid-column: 1 / -1; align-items: center; gap: 14px; padding-block: 12px; border-bottom: 3px solid var(--panel-2); }
	.main:last-of-type { border: 0; }
	/* Nobody is beside it, so it takes the whole row. */
	button:nth-last-child(2):nth-child(odd) { grid-column: 1 / -1; }
	.levels { display: grid; grid-column: 1 / -1; grid-template-columns: 1fr 1fr; gap: 24px; padding: 10px 30px 12px; border-top: 3px solid var(--panel-2); }
	label { display: grid; color: var(--panel-ink); font-size: 1rem; }
	input { appearance: none; min-height: 0; padding: 0; border: 0; width: 100%; height: 32px; margin: 0; background: linear-gradient(var(--panel-muted) 0 0) center / 100% 6px no-repeat; cursor: pointer; }
	input::-webkit-slider-thumb { appearance: none; width: 15px; height: 24px; border: 0; background: var(--sun); box-shadow: 0 0 0 3px var(--panel); }
	input::-moz-range-thumb { width: 15px; height: 24px; border: 0; border-radius: 0; background: var(--sun); box-shadow: 0 0 0 3px var(--panel); }
	canvas { flex: none; width: 72px; height: 72px; background: #a9d3dc; image-rendering: pixelated; }
	b { display: block; margin-bottom: 4px; color: var(--sun); font: 400 1rem/1.4 var(--display); }
	small { display: block; color: var(--panel-muted); font-size: 1rem; }
	/* The hand of the old menus. */
	button::before { content: ''; position: absolute; left: 9px; top: 50%; width: 9px; height: 15px; translate: 0 -50%; background: var(--sun); clip-path: polygon(0 0, 33% 0, 33% 20%, 66% 20%, 66% 40%, 100% 40%, 100% 60%, 66% 60%, 66% 80%, 33% 80%, 33% 100%, 0 100%); opacity: 0; }
	input:focus-visible { outline: 3px solid var(--sun); outline-offset: 2px; }
	button:focus-visible { outline: none; background: var(--panel-2); }
	button:focus-visible::before, nav:not(:focus-within) .main::before { opacity: 1; }
	@media (hover: hover) { button:hover { background: var(--panel-2); } button:hover::before { opacity: 1; } }
	@media (max-height: 620px) { .logo { padding-top: 0; } p { margin-top: 12px; } }
	@media (min-width: 700px) { h1 { font-size: 2rem; } h1 span { font-size: 4rem; } }
</style>
