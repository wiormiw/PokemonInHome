<script lang="ts">
	import { onMount } from 'svelte';
	import { fade } from 'svelte/transition';
	import { BALL, drawBall } from '#lib/game/figures.ts';
	import { Game } from '#lib/game/game.svelte.ts';
	import { calm, pen } from '#lib/game/pixels.ts';
	import type { Way } from '#lib/game/walk.ts';
	import BattleLog from '#lib/ui/BattleLog.svelte';
	import BattleRoom from '#lib/ui/BattleRoom.svelte';
	import Box from '#lib/ui/Box.svelte';
	import Chat from '#lib/ui/Chat.svelte';
	import CatchCard from '#lib/ui/CatchCard.svelte';
	import Dock from '#lib/ui/Dock.svelte';
	import Friends from '#lib/ui/Friends.svelte';
	import Gifts from '#lib/ui/Gifts.svelte';
	import News from '#lib/ui/News.svelte';
	import Passport from '#lib/ui/Passport.svelte';
	import Pokedex from '#lib/ui/Pokedex.svelte';
	import SignIn from '#lib/ui/SignIn.svelte';
	import TrainerCard from '#lib/ui/TrainerCard.svelte';
	import Trades from '#lib/ui/Trades.svelte';
	import Wardrobe from '#lib/ui/Wardrobe.svelte';

	const KEYS: Record<string, Way> = { ArrowUp: 'up', KeyW: 'up', ArrowDown: 'down', KeyS: 'down', ArrowLeft: 'left', KeyA: 'left', ArrowRight: 'right', KeyD: 'right' };
	const SCREENS = { p: 'passport', b: 'box', k: 'pokedex', f: 'friends', l: 'battles', t: 'trades', n: 'news' } as const;
	const FRAME = 30;
	const game = new Game();
	let world: HTMLElement, back: HTMLCanvasElement, front: HTMLCanvasElement, map: HTMLCanvasElement, wild: HTMLImageElement, ball: HTMLButtonElement, ballInk: HTMLCanvasElement, bubble: HTMLElement;
	let grabbed: number | undefined;

	onMount(() => {
		drawBall(pen(ballInk));
		game.mount({ world, back, front, map, wild, ball, bubble });
		let last = performance.now();
		// The browser stops this by itself when nobody looks.
		let next = requestAnimationFrame(function frame(now) {
			next = requestAnimationFrame(frame);
			if (now - last < FRAME) return;
			game.step(Math.min(0.1, (now - last) / 1000));
			last = now;
		});
		return () => cancelAnimationFrame(next);
	});

	function key(event: KeyboardEvent, down: boolean) {
		if (event.ctrlKey || event.metaKey || event.altKey) return;
		if (down && !event.repeat && !(event.target instanceof HTMLInputElement)) shortcut(event.key.toLowerCase());
		const way = KEYS[event.code];
		if (!way) return;
		game.key(way, down);
		if (down && game.mode === 'walk' && !game.dialog) event.preventDefault();
	}

	/** The key of a screen also closes it. */
	function shortcut(letter: string) {
		if (letter in SCREENS) {
			const screen = SCREENS[letter as keyof typeof SCREENS];
			if (game.dialog === screen) game.closeDialog(screen);
			else game.openDialog(screen);
		} else if (game.dialog) return;
		else if (letter === 'c') game.follow();
		else if (letter === 'o') game.wayOut();
	}

	/** The ball follows the finger a little before it flies. */
	function grab(event: PointerEvent) {
		event.stopPropagation();
		if (event.type === 'pointerdown') {
			grabbed = event.clientY;
			ball.setPointerCapture(event.pointerId);
		} else if (event.type === 'pointermove') {
			if (grabbed !== undefined) ball.style.transform = `translateY(${Math.max(-60, Math.min(30, event.clientY - grabbed))}px)`;
		} else {
			grabbed = undefined;
			ball.style.transform = '';
		}
	}
</script>

<svelte:head><title>Pokémon in Home</title></svelte:head>
<svelte:window onkeydown={(event) => key(event, true)} onkeyup={(event) => key(event, false)} onblur={() => game.stopWalking()} onresize={() => game.resize()} onpagehide={() => game.save()} />
<svelte:document onvisibilitychange={() => document.hidden && game.save()} />

<main style:--ink={game.ink} inert={!!game.fight}>
	<!-- Everything here also works with the buttons and the keyboard. -->
	<div class="world" bind:this={world} role="presentation" onpointerdown={(event) => game.pointer(event)} onpointermove={(event) => game.pointer(event)} onpointerup={(event) => game.pointer(event)} onpointercancel={(event) => game.pointer(event)}>
		<canvas class="layer" bind:this={back} aria-hidden="true"></canvas>
		<img class="wild" bind:this={wild} alt="" crossorigin="anonymous" />
		<canvas class="layer" bind:this={front} aria-hidden="true"></canvas>
		<canvas class="layer" bind:this={map} aria-hidden="true"></canvas>
		<button class="ball" bind:this={ball} hidden aria-label="Throw the ball" onclick={() => game.toss()} onpointerdown={grab} onpointermove={grab} onpointerup={grab} onpointercancel={grab}>
			<canvas bind:this={ballInk} width={BALL} height={BALL}></canvas>
		</button>
	</div>

	<div class="bubble" bind:this={bubble} hidden={!game.onMap} aria-live="polite">
		{#if game.onMap && (game.mode !== 'walk' || game.line)}
			<p transition:fade={{ duration: calm ? 0 : 160 }}>{#if game.mode !== 'walk'}<b>{game.head}</b>{/if}{game.line}</p>
		{/if}
	</div>
	<div class="ui">
		{#if game.onMap}
			<h1 class="sign" in:fade={{ duration: calm ? 0 : 240 }}>{game.place.name}<small aria-label={`${game.place.count.replace('/', ' of ')} caught`}>{game.place.count}</small></h1>
		{:else}
			<div class="talk" aria-live="polite" in:fade={{ duration: calm ? 0 : 240 }}><h1>{game.head}</h1><p>{game.line}</p></div>
		{/if}
		<div class="act">
			{#if game.go}<button class="go" in:fade={{ duration: calm ? 0 : 160 }} onclick={() => game.press()}>{game.go}</button>{/if}
			{#if game.second}<button class="quiet" onclick={() => game.pressSecond()}>{game.second}</button>{/if}
			{#if game.mode === 'walk'}<Dock {game} />{/if}
		</div>
	</div>
</main>

{#if game.fight}<BattleRoom {game} id={game.fight} />{/if}

{#if game.dialog === 'sign'}
	<SignIn ondone={(isNew) => game.signedIn(isNew)} onclose={() => game.dialog === 'sign' && (game.dialog = null)} />
{:else if game.dialog === 'card' && game.prize}
	<CatchCard {game} prize={game.prize} />
{:else if game.dialog === 'passport' && game.passport}
	<Passport {game} />
{:else if game.dialog === 'box' && game.passport}
	<Box {game} />
{:else if game.dialog === 'gifts' && game.passport}
	<Gifts {game} />
{:else if game.dialog === 'pokedex' && game.passport}
	<Pokedex {game} />
{:else if game.dialog === 'friends' && game.passport}
	<Friends {game} />
{:else if game.dialog === 'battles' && game.passport}
	<BattleLog {game} />
{:else if game.dialog === 'trades' && game.passport}
	<Trades {game} />
{:else if game.dialog === 'chat' && game.passport}
	<Chat {game} />
{:else if game.dialog === 'trainer' && game.passport}
	<TrainerCard {game} />
{:else if game.dialog === 'news' && game.passport}
	<News {game} />
{:else if game.dialog === 'look' && game.passport}
	<Wardrobe {game} />
{/if}

<style>
	.world { position: fixed; inset: 0; overflow: clip; touch-action: none; user-select: none; }
	.layer { position: absolute; inset: 0; width: 100%; height: 100%; image-rendering: pixelated; }
	.wild { position: absolute; left: 50%; translate: -50% -100%; transform-origin: 50% 100%; image-rendering: pixelated; visibility: hidden; pointer-events: none; }
	.ball { position: absolute; left: 50%; bottom: calc(132px + env(safe-area-inset-bottom)); translate: -50% 0; padding: 14px; border: 0; background: none; cursor: grab; touch-action: none; }
	.ball canvas { display: block; width: 56px; image-rendering: pixelated; }
	.ui { position: fixed; inset: 0; display: grid; grid-template-rows: 1fr auto; justify-items: center; padding: calc(16px + env(safe-area-inset-top)) 20px calc(28px + env(safe-area-inset-bottom)); color: var(--ink); pointer-events: none; }
	.ui > * { width: 100%; max-width: 440px; }
	.ui button { pointer-events: auto; }
	/* An edge of one pixel, so thin letters stay readable in front of trees. */
	.talk { text-shadow: 1px 0 var(--sky), -1px 0 var(--sky), 0 1px var(--sky), 0 -1px var(--sky), 2px 2px var(--sky); align-self: start; padding-top: clamp(20px, 12vh, 108px); }
	.talk p { max-width: 32ch; min-height: 3em; margin-top: 10px; }
	.sign { display: flex; align-items: baseline; gap: 10px; place-self: start; width: fit-content; padding: 8px 16px 9px; background: var(--panel); color: var(--panel-ink); clip-path: var(--notch); font-size: 1rem; }
	.sign small { color: var(--panel-muted); font: 400 1rem var(--body); font-variant-numeric: tabular-nums; }
	.bubble { position: fixed; left: 0; top: 0; z-index: 1; width: max-content; max-width: min(260px, 100vw - 20px); pointer-events: none; }
	.bubble p { position: relative; margin-bottom: 10px; padding: 9px 14px 10px; background: var(--panel-ink); color: var(--panel); font-size: 1rem; line-height: 1.35; text-align: center; text-wrap: balance; }
	.bubble p::before { content: ''; position: absolute; inset: 3px -3px; z-index: -1; background: inherit; }
	.bubble p::after { content: ''; position: absolute; left: calc(50% + var(--tail, 0px)); top: 100%; width: 12px; height: 9px; translate: -50% 0; background: inherit; clip-path: polygon(0 0, 100% 0, 100% 3px, 75% 3px, 75% 6px, 58% 6px, 58% 100%, 42% 100%, 42% 6px, 25% 6px, 25% 3px, 0 3px); }
	.bubble b { display: block; font: 400 1rem/1.4 var(--display); }
	@media (max-height: 620px) { .talk { padding-top: 10px; } .talk h1 { font-size: 1.5rem; } }
</style>
