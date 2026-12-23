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
	import Popup from '#lib/ui/Popup.svelte';
	import Pokedex from '#lib/ui/Pokedex.svelte';
	import Start from '#lib/ui/Start.svelte';
	import Visitors from '#lib/ui/Visitors.svelte';
	import SignIn from '#lib/ui/SignIn.svelte';
	import TrainerCard from '#lib/ui/TrainerCard.svelte';
	import Trades from '#lib/ui/Trades.svelte';
	import Voyage from '#lib/ui/Voyage.svelte';
	import Wardrobe from '#lib/ui/Wardrobe.svelte';
	import ball7 from '#lib/ui/frames/ball.svg';
	import note from '#lib/ui/frames/note.svg';

	const KEYS: Record<string, Way> = { ArrowUp: 'up', KeyW: 'up', ArrowDown: 'down', KeyS: 'down', ArrowLeft: 'left', KeyA: 'left', ArrowRight: 'right', KeyD: 'right' };
	const SCREENS = { p: 'passport', b: 'box', k: 'pokedex', f: 'friends', l: 'battles', t: 'trades', n: 'news' } as const;
	const FRAME = 30;
	const game = new Game();
	/** How high the start menu is. */
	let menu = $state(0);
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
		return () => {
			cancelAnimationFrame(next);
			game.quiet();
		};
	});

	function key(event: KeyboardEvent, down: boolean) {
		if (event.key === 'Shift') game.hurry(down);
		if (event.ctrlKey || event.metaKey || event.altKey) return;
		if (down && !event.repeat && !(event.target instanceof HTMLInputElement)) shortcut(event.key.toLowerCase());
		if (down && !event.repeat && event.key === 'Escape' && !game.dialog && !game.fight) {
			if (game.mode === 'walk') void game.pause();
			else if (game.mode === 'start' && game.passport) game.press();
		}
		const way = KEYS[event.code];
		if (!way) return;
		game.key(way, down);
		if (down && game.mode === 'walk' && !game.dialog) event.preventDefault();
	}

	/** Every button makes a sound, also the ones that somebody adds later. */
	const buttonOf = (event: Event) => (event.target as Element).closest?.<HTMLElement>('button:not(:disabled, .ball), a, summary, select');
	function pressed(event: MouseEvent) {
		game.wake();
		if (buttonOf(event)) game.sound('press');
	}

	let last: Element | null | undefined;
	function over(event: PointerEvent) {
		const on = event.pointerType === 'mouse' ? buttonOf(event) : undefined;
		if (on && on !== last) game.sound('hover');
		last = on;
	}

	let hadDialog = false;
	$effect(() => {
		const has = !!game.dialog;
		if (has !== hadDialog) game.sound(has ? 'open' : 'close');
		hadDialog = has;
	});

	/** The key of a screen also closes it. */
	function shortcut(letter: string) {
		if (letter in SCREENS) {
			const screen = SCREENS[letter as keyof typeof SCREENS];
			if (game.dialog === screen) game.closeDialog(screen);
			else game.openDialog(screen);
		} else if (letter === 'm') game.tune();
		else if (game.dialog) return;
		else if (letter === 'c') game.follow();
		else if (letter === 'o') game.wayOut();
		else if (letter === 'r') game.running = !game.running;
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
<svelte:window onkeydown={(event) => key(event, true)} onkeyup={(event) => key(event, false)} onblur={() => game.stopWalking()} onclickcapture={pressed} onpointerover={over} onresize={() => game.resize()} onpagehide={() => game.save()} />
<svelte:document onvisibilitychange={() => document.hidden && game.save()} />

<main style:--ink={game.ink} inert={!!game.fight}>
	<!-- Everything here also works with the buttons and the keyboard. -->
	<div class="world" bind:this={world} role="presentation" onpointerdown={(event) => game.pointer(event)} onpointermove={(event) => game.pointer(event)} onpointerup={(event) => game.pointer(event)} onpointercancel={(event) => game.pointer(event)}>
		<canvas class="layer" bind:this={back} aria-hidden="true"></canvas>
		{#if game.mode === 'start'}<Visitors scene={() => game.scene} floor={menu} />{/if}
		<img class="wild" bind:this={wild} alt="" crossorigin="anonymous" />
		<canvas class="layer" bind:this={front} aria-hidden="true"></canvas>
		<canvas class="layer" bind:this={map} aria-hidden="true"></canvas>
		<button class="ball" bind:this={ball} hidden aria-label="Throw the ball" onclick={() => game.toss()} onpointerdown={grab} onpointermove={grab} onpointerup={grab} onpointercancel={grab}>
			<canvas bind:this={ballInk} width={BALL} height={BALL}></canvas>
		</button>
	</div>

	<div class="bubble" bind:this={bubble} hidden={!game.onMap} aria-live="polite">
		{#if game.onMap && (game.mode === 'walk' ? game.line : game.head)}
			<p class="says" transition:fade={{ duration: calm ? 0 : 160 }}>{#if game.mode !== 'walk'}<b>{game.head}</b>{/if}{game.line}</p>
		{/if}
	</div>
	<div class="ui" style:visibility={game.voyage && 'hidden'}>
		{#if game.mode === 'start'}
			<Start {game} bind:tall={menu} />
		{:else if game.onMap}
			{#if game.mode === 'walk'}<button class="sign menu" onclick={() => game.pause()} title="Pause (Esc)" aria-keyshortcuts="Escape"><i aria-hidden="true"></i>Menu</button>{/if}
			<button class={['sign music', { off: !game.hasMusic }]} onclick={() => game.tune()} aria-pressed={game.hasMusic} aria-label="Music" title="Music (M)" aria-keyshortcuts="M"><img src={note} alt="" width="24" height="24" /></button>
			{#key game.place.name}<h1 class="sign">{game.place.name}<small aria-label={`${game.place.count.replace('/', ' of ')} caught`}><img src={ball7} alt="" width="21" height="21" />{game.place.count}</small></h1>{/key}
		{:else}
			<div class="talk" aria-live="polite" in:fade={{ duration: calm ? 0 : 240 }}><h1>{game.head}</h1>{#if game.inBox && game.mode !== 'lost'}<p class="have"><img src={ball7} alt="" width="21" height="21" />{game.inBox} in your box</p>{/if}<p>{game.line}</p></div>
		{/if}
		{#if game.mode !== 'start'}<div class="act">
			{#if game.go}<button class="go" in:fade={{ duration: calm ? 0 : 160 }} onclick={() => game.press()}>{game.go}</button>{/if}
			{#if game.second}<button class="quiet" onclick={() => game.pressSecond()}>{game.second}</button>{/if}
			{#if game.mode === 'walk'}<Dock {game} />{/if}
		</div>{/if}
	</div>
</main>

{#if game.voyage}<Voyage {game} {...game.voyage} />{/if}
{#if game.fight}<BattleRoom {game} id={game.fight} />{/if}

{#if game.dialog === 'sign'}
	<SignIn newcomer={game.newcomer} ondone={(isNew) => game.signedIn(isNew)} onclose={() => game.dialog === 'sign' && (game.dialog = null)} />
{:else if game.dialog === 'card' && game.prize}
	<CatchCard {game} prize={game.prize} onclose={() => game.closeCard()} />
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
<Popup {game} />

<style>
	/* What one sees while the picture closes. */
	main { min-height: 100dvh; background: #0b0a12; }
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
	.talk .have { display: flex; align-items: center; gap: 8px; min-height: 0; }
	.talk .have + p { margin-top: 0; }
	.have img { image-rendering: pixelated; }
	.sign { position: relative; display: flex; align-items: center; gap: 12px; place-self: start; width: fit-content; min-height: 48px; padding: 0 8px; font: 400 1rem/1.5 var(--display); text-shadow: 0 2px #4a2c1a; transform-origin: 50% -40px; }
	.sign::before { content: ''; position: absolute; inset: calc(-28px - env(safe-area-inset-top)) 4px 100%; margin-bottom: 9px; background: linear-gradient(90deg, #c9a56b 0 3px, #7c5a34 3px 6px, #0000 6px calc(100% - 6px), #c9a56b calc(100% - 6px) calc(100% - 3px), #7c5a34 calc(100% - 3px)); }
	.sign small { display: flex; align-items: center; gap: 6px; font: 600 1rem var(--body); font-variant-numeric: tabular-nums; }
	.sign img { image-rendering: pixelated; }
	.menu { position: absolute; right: 20px; top: calc(16px + env(safe-area-inset-top)); cursor: pointer; }
	/* Under the other sign, on its own ropes. */
	.music { position: absolute; right: 20px; top: calc(80px + env(safe-area-inset-top)); cursor: pointer; }
	.music::before { inset: -28px 4px 100%; }
	.music.off::after { content: ''; position: absolute; inset: 9px 4px; background: linear-gradient(to top right, #0000 45%, #ff8a70 45% 55%, #0000 55%); }
	.music.off img { opacity: .55; }
	/* Two bars: the game waits. */
	.menu i { width: 12px; height: 15px; border-inline: 4px solid; }
	@media (hover: hover) { .menu:hover { color: var(--sun); } }
	@media (prefers-reduced-motion: no-preference) {
		h1.sign { animation: swing 1.1s cubic-bezier(.3, .6, .4, 1); }
		@keyframes swing { 0% { transform: translateY(-80px) rotate(0); } 30% { transform: rotate(2.4deg); } 55% { transform: rotate(-1.5deg); } 78% { transform: rotate(.7deg); } }
	}
	.bubble { position: fixed; left: 0; top: 0; z-index: 1; width: max-content; max-width: min(260px, 100vw - 20px); pointer-events: none; }
	.bubble p { position: relative; margin-bottom: 14px; padding: 4px 10px 6px; background: #f7faf2; color: var(--panel); font-size: 1rem; line-height: 1.35; text-align: center; text-wrap: balance; }
	/* The tail covers the frame below it, so the bubble is open there. */
	.bubble p::before, .bubble p::after { content: ''; position: absolute; left: calc(50% + var(--tail, 0px)); translate: -50% 0; }
	.bubble p::before { top: calc(100% + 2px); width: 20px; height: 18px; background: var(--panel); clip-path: polygon(0 0, 100% 0, 100% 6px, 90% 6px, 90% 10px, 80% 10px, 80% 14px, 60% 14px, 60% 100%, 40% 100%, 40% 14px, 20% 14px, 20% 10px, 10% 10px, 10% 6px, 0 6px); }
	.bubble p::after { top: 100%; width: 16px; height: 18px; background: #f7faf2; clip-path: polygon(0 0, 100% 0, 100% 8px, 87.5% 8px, 87.5% 12px, 75% 12px, 75% 14px, 62.5% 14px, 62.5% 100%, 37.5% 100%, 37.5% 14px, 25% 14px, 25% 12px, 12.5% 12px, 12.5% 8px, 0 8px); }
	.bubble b { display: block; font: 400 1rem/1.4 var(--display); }
	@media (max-height: 620px) { .talk { padding-top: 10px; } .talk h1 { font-size: 1.5rem; } }
</style>
