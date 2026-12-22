<script lang="ts">
	import { onMount } from 'svelte';
	import { BALL, drawBall } from '#lib/game/figures.ts';
	import { Game } from '#lib/game/game.svelte.ts';
	import { spacedId } from '#lib/game/kinds.ts';
	import { pen } from '#lib/game/pixels.ts';
	import type { Way } from '#lib/game/walk.ts';
	import CatchCard from '#lib/ui/CatchCard.svelte';
	import SignIn from '#lib/ui/SignIn.svelte';

	const KEYS: Record<string, Way> = { ArrowUp: 'up', KeyW: 'up', ArrowDown: 'down', KeyS: 'down', ArrowLeft: 'left', KeyA: 'left', ArrowRight: 'right', KeyD: 'right' };
	const FRAME = 30;
	const game = new Game();
	let world: HTMLElement, back: HTMLCanvasElement, front: HTMLCanvasElement, map: HTMLCanvasElement, wild: HTMLImageElement, ball: HTMLButtonElement, ballInk: HTMLCanvasElement;
	let grabbed: number | undefined;

	onMount(() => {
		drawBall(pen(ballInk));
		game.mount({ world, back, front, map, wild, ball });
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
		const way = KEYS[event.code];
		if (!way || event.ctrlKey || event.metaKey || event.altKey) return;
		game.key(way, down);
		if (down && game.mode === 'walk' && !game.dialog) event.preventDefault();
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

<main style:--ink={game.ink} class={{ 'on-map': game.onMap }}>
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

	<div class="ui">
		<header>
			{#if game.passport && game.mode === 'walk'}
				<details>
					<summary>{game.passport.trainerName}</summary>
					<div><p>Trainer {spacedId(game.passport.trainerId)}</p><button class="quiet" onclick={() => game.signOut()}>Sign out</button></div>
				</details>
			{/if}
		</header>
		<div class="talk" aria-live="polite"><h1>{game.head}</h1><p>{game.line}</p></div>
		<div class="act">
			{#if game.go}<button class="go" onclick={() => game.press()}>{game.go}</button>{/if}
			{#if game.second}
				<div class="pair">
					<button class="quiet" onclick={() => game.pressSecond()}>{game.second}</button>
					{#if game.mode === 'walk' && game.inCave}<button class="quiet" onclick={() => game.wayOut()}>Way out</button>{/if}
				</div>
			{/if}
		</div>
	</div>
</main>

{#if game.dialog === 'sign'}
	<SignIn ondone={(isNew) => game.signedIn(isNew)} onclose={() => game.dialog === 'sign' && (game.dialog = null)} />
{:else if game.dialog === 'card' && game.prize}
	<CatchCard {game} prize={game.prize} />
{/if}

<style>
	.world { position: fixed; inset: 0; overflow: clip; touch-action: none; user-select: none; }
	.layer { position: absolute; inset: 0; width: 100%; height: 100%; image-rendering: pixelated; }
	.wild { position: absolute; left: 50%; translate: -50% -100%; transform-origin: 50% 100%; image-rendering: pixelated; visibility: hidden; pointer-events: none; }
	.ball { position: absolute; left: 50%; bottom: calc(132px + env(safe-area-inset-bottom)); translate: -50% 0; padding: 14px; border: 0; background: none; cursor: grab; touch-action: none; }
	.ball canvas { display: block; width: 56px; image-rendering: pixelated; }
	.ui { position: fixed; inset: 0; display: grid; grid-template-rows: auto 1fr auto; justify-items: center; padding: calc(16px + env(safe-area-inset-top)) 20px calc(28px + env(safe-area-inset-bottom)); color: var(--ink); pointer-events: none; }
	.ui > * { width: 100%; max-width: 440px; }
	.ui button, details { pointer-events: auto; }
	header { min-height: 44px; }
	details { position: relative; z-index: 2; width: fit-content; }
	summary { display: flex; align-items: center; min-height: 44px; padding: 0 14px; list-style: none; cursor: pointer; background: var(--panel); color: var(--panel-ink); clip-path: var(--notch); font-weight: 600; }
	summary::-webkit-details-marker { display: none; }
	details > div { position: absolute; top: 50px; display: grid; gap: 12px; width: 232px; padding: 14px; background: var(--panel); color: var(--panel-ink); font-variant-numeric: tabular-nums; }
	details .quiet { background: var(--panel-2); }
	.talk { align-self: start; padding-top: clamp(20px, 6vh, 64px); }
	.talk p { max-width: 32ch; min-height: 3em; margin-top: 10px; }
	.on-map .talk { justify-self: start; width: fit-content; margin: 12px 0 0 max(0px, (100% - 440px) / 2); padding: 12px 18px 14px; background: var(--panel); color: var(--panel-ink); clip-path: var(--notch); }
	.on-map h1 { font-size: 2rem; }
	.on-map .talk p { min-height: 0; margin-top: 4px; color: var(--panel-muted); }
	@media (max-height: 620px) { .talk { padding-top: 10px; } h1 { font-size: 2.5rem; } }
</style>
