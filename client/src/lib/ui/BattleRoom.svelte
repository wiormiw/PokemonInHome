<script lang="ts">
	import { onMount, untrack } from 'svelte';
	import { api, ApiError, type Attack, type Battle, type BattleAction, type BattleSide, explain, type Fighter, post, type TurnEvent } from '#lib/api.ts';
	import { activeOf, apply, attackOf, hasNewTurn, movesOf, sidesOf } from '#lib/battles.ts';
	import { lookOf } from '#lib/game/trainer.ts';
	import type { Game } from '#lib/game/game.svelte.ts';
	import { calm, move, sleep } from '#lib/game/pixels.ts';
	import { Room, spotsOf } from '#lib/game/room.ts';
	import { loadSprite } from '#lib/game/sprites.ts';

	/** The time for one turn, the same as BattleRules.TurnTime on the server. */
	const TURN = 60;
	const POLL = 5000;
	type Side = 'mine' | 'its';

	let { game, id }: { game: Game; id: string } = $props();
	const me = untrack(() => game.passport!.trainerName);
	let shown = $state.raw<Battle>();
	let head = $state('The battle room');
	let line = $state('The lamps are coming on');
	let phase = $state<'wait' | 'choose' | 'over' | 'lost'>('wait');
	let sure = $state(false);
	/** The server chooses for me until I take over. */
	let auto = $state(false);
	let left = $state(TURN);
	let behind: HTMLCanvasElement, before: HTMLCanvasElement, title: HTMLHeadingElement;
	let mineImage: HTMLImageElement, itsImage: HTMLImageElement;
	let room: Room;
	let height = $state(innerHeight);
	const spots = $derived(spotsOf(height));
	let gone = false;
	let busy = false;
	let again = false;
	/** What the words are about, so the same answer twice does not write over newer words. */
	let told = $state('');
	const drawn: Record<Side, number> = { mine: 0, its: 0 };

	const sides = $derived(shown && sidesOf(shown, me));
	const other = $derived(sides?.its.trainer ?? '');
	const nameOf = (speciesId: number) => game.species.get(speciesId)?.name ?? 'Pokémon';
	const called = (side: BattleSide) => nameOf(activeOf(side).speciesId);
	const image = (side: Side) => (side === 'mine' ? mineImage : itsImage);

	function say(first: string, second = '') {
		head = first;
		line = second;
	}

	onMount(() => {
		// The other one is a friend, so their hat is known before the first answer.
		const summary = game.battles.find((one) => one.id === id);
		const name = summary && (summary.challenger === me ? summary.opponent : summary.challenger);
		room = new Room(behind, before, [lookOf(game.passport), lookOf(game.friends.find((one) => one.trainerName === name))]);
		room.resize(innerWidth, innerHeight);
		title.focus();
		let last = performance.now();
		let next = requestAnimationFrame(function frame(now) {
			next = requestAnimationFrame(frame);
			if (now - last < 30) return;
			room.step(Math.min(0.1, (now - last) / 1000));
			last = now;
		});
		// A message can get lost with the connection, so also ask from time to time.
		const poll = setInterval(() => phase !== 'over' && void update(), POLL);
		// shortcut: it trusts the clock of the device, and one that is wrong shows a wrong fuse. Send the seconds from the server if somebody complains
		const fuse = setInterval(() => shown && (left = Math.max(0, Math.min(TURN, (Date.parse(shown.deadline) - Date.now()) / 1000))), 250);
		return () => {
			gone = true;
			cancelAnimationFrame(next);
			clearInterval(poll);
			clearInterval(fuse);
		};
	});

	$effect(() => {
		void game.battleNews;
		untrack(() => void update());
	});

	// A short wait, so there is time to read and to take over.
	$effect(() => {
		if (!auto || phase !== 'choose') return;
		const soon = setTimeout(() => void choose('Auto'), 700);
		return () => clearTimeout(soon);
	});

	/** One answer after the other, so a turn never plays into another one. */
	async function update() {
		if (busy) {
			again = true;
			return;
		}
		busy = true;
		try {
			do {
				again = false;
				await show(await api<Battle>(`/battles/${id}`));
			} while (again && !gone);
		} catch (error) {
			if (gone) return;
			const words = game.trouble(error);
			// Later the next question works, and then the battle goes on.
			if (!shown) {
				phase = 'lost';
				say('Nobody answers', `${words}. The battle waits a minute`);
			}
		} finally {
			busy = false;
		}
	}

	async function show(next: Battle) {
		if (gone) return;
		if (!shown) {
			shown = next;
			say(`You and ${other}`, 'Everybody fights at level 50');
			await Promise.all([send('mine'), send('its'), sleep(calm ? 200 : 1400)]);
		} else if (hasNewTurn(shown, next)) {
			phase = 'wait';
			sure = false;
			for (const event of next.lastTurn) if (!gone) await play(event);
		}
		if (gone) return;
		const ended = told !== '' && next.state === 'Finished' && !hasNewTurn(shown, next) && activeOf(sidesOf(next, me).mine).hp > 0 && activeOf(sidesOf(next, me).its).hp > 0;
		shown = next;
		const { mine, its } = sidesOf(next, me);
		await Promise.all([drawn.mine !== mine.activeSlot && send('mine'), drawn.its !== its.activeSlot && send('its')]);

		const about = `${next.state} ${next.turn} ${mine.ready} ${its.ready}`;
		if (about === told) return;
		told = about;
		if (next.state === 'Finished') {
			phase = 'over';
			const won = next.winner === me;
			game.sound(won ? 'won' : 'lost');
			if (won) room.burst(0, 60, '#ffd23f');
			if (!next.winner) say('Nobody won', 'You were both too good, or both too slow');
			else if (won) say('You won', ended ? `${its.trainer} left, or was too slow` : 'What a fight');
			else say(`${its.trainer} won`, ended ? 'You left, or the time was over' : 'It was close enough to try again');
		} else if (mine.ready) {
			phase = 'wait';
			say('Waiting', `${its.trainer} has not chosen yet`);
		} else {
			phase = 'choose';
			say(`What will ${called(mine)} do?`, its.ready ? `${its.trainer} chose already` : `${its.trainer} is choosing too`);
		}
	}

	/** The Pokémon that fights now comes in. */
	async function send(side: Side) {
		const from = sidesOf(shown!, me)[side];
		const one = activeOf(from);
		const picture = image(side);
		drawn[side] = one.slot;
		picture.style.visibility = 'hidden';
		const wide = await loadSprite(picture, one.speciesId, one.isShiny, side === 'mine');
		if (gone) return;
		for (const old of picture.getAnimations()) old.cancel();
		picture.alt = nameOf(one.speciesId);
		picture.style.width = `${wide * room.cell * (side === 'mine' ? 0.95 : 0.8)}px`;
		picture.style.visibility = 'visible';
		game.sound('free');
		await move(picture, [{ transform: 'scale(0)', filter: 'brightness(6)' }, { transform: 'scale(1.08)', filter: 'brightness(1)', offset: 0.7 }, { transform: 'none', filter: 'none' }], 340);
	}

	async function play(event: TurnEvent) {
		const mine = event.byChallenger === (shown!.challenger.trainer === me);
		const side: Side = mine ? 'mine' : 'its';
		const both = sidesOf(shown!, me);
		if (event.kind === 'Switch') {
			shown = apply(shown!, event);
			say(`${called(sidesOf(shown, me)[side])} comes in`);
			await send(side);
			return sleep(calm ? 400 : 500);
		}
		const name = called(both[side]);
		if (event.kind === 'Faint') {
			say(`${name} is out`);
			game.sound('faint');
			await move(image(side), [{ transform: 'none', opacity: 1 }, { transform: 'translateY(30%) scale(.8)', opacity: 0 }], 420, 'ease-in');
			return sleep(calm ? 400 : 500);
		}
		if (event.kind === 'Heal') {
			shown = apply(shown!, event);
			game.sound('heal');
			say(`${name} rests`, `${event.healed} HP are back`);
			room.burst(mine ? 0 : 1, 18, '#a8e08f');
			return sleep(calm ? 700 : 900);
		}
		if (event.kind === 'Slowed') {
			shown = apply(shown!, event);
			game.sound('slow');
			say(`${name} is slow now`, 'Until it goes out');
			return sleep(calm ? 700 : 800);
		}
		const way = mine ? 1 : -1;
		say(`${name} attacks`, `${event.type}, with all it has`);
		await move(image(side), [{ transform: 'none' }, { transform: `translate(${-8 * way}px, 4px)`, offset: 0.3 }, { transform: `translate(${34 * way}px, ${-14 * way}px)`, offset: 0.6 }, { transform: 'none' }], 420, 'ease-in-out');
		const target: Side = mine ? 'its' : 'mine';
		const power = event.effectiveness ?? 1;
		game.sound(event.missed || !power ? 'miss' : power > 1 ? 'hard' : 'hit');
		if (event.missed) say('It missed', `${called(both[target])} was faster`);
		else if (!power) say('Nothing happens', `${event.type} does nothing to ${called(both[target])}`);
		else {
			shown = apply(shown!, event);
			navigator.vibrate?.(20);
			room.burst(mine ? 1 : 0, power > 1 ? 26 : 12, '#fff3c0');
			if (power !== 1) line = power > 1 ? 'That one really hurts' : 'It does not feel much of that';
			await move(image(target), [0, 9, -8, 5, 0].map((d, i) => ({ transform: `translateX(${d}px)`, filter: i % 2 ? 'brightness(3)' : 'none' })), 340);
		}
		await sleep(calm ? 700 : 800);
	}

	async function choose(action: BattleAction) {
		if (phase !== 'choose') return;
		phase = 'wait';
		say('Waiting', `${other} has not chosen yet`);
		title.focus();
		try {
			await api(`/battles/${id}/actions`, { turn: shown!.turn, action });
		} catch (error) {
			// A refusal means that the battle went on without this answer. The next look says where it is.
			if (!(error instanceof ApiError) || error.status === 401) return void game.trouble(error);
			if (error.status !== 409) {
				phase = 'choose';
				auto = false;
				return say(explain(error), 'Choose again');
			}
			told = '';
		}
		void update();
	}

	async function giveUp() {
		try {
			await post(`/battles/${id}/forfeit`);
			sure = false;
		} catch (error) {
			// 409: it is over already.
			if (!(error instanceof ApiError && error.status === 409)) line = game.trouble(error);
		}
		void update();
	}

	const label = (action: BattleAction, { speciesId, healsLeft }: Fighter) => {
		const [name, hint] = attackOf(action as Attack, game.species.get(speciesId)!);
		return [name, action === 'Heal' ? `Heals half, ${healsLeft} left` : hint];
	};
</script>

<svelte:window bind:innerHeight={height} onresize={() => room?.resize(innerWidth, innerHeight)} />

{#snippet health(side: BattleSide, where: Side)}
	{const one = $derived(activeOf(side))}
	<div class={['hp', where, one.hp / one.maxHp < 0.3 && 'low']} style:--left={one.hp / one.maxHp}>
		<b>{nameOf(one.speciesId)}</b>{one.hp} of {one.maxHp} HP{one.isSlowed ? ', slow' : ''}<i></i>
		<span role="img" aria-label={`${side.team.filter((each) => each.hp > 0).length} of ${side.team.length} can fight`}>{#each side.team as each (each.slot)}<u class={{ out: !each.hp }}></u>{/each}</span>
	</div>
{/snippet}

<section class="room" aria-label="Battle room" style:--mine={`${spots[0][1] * 100}%`} style:--its={`${spots[1][1] * 100}%`}>
	<canvas bind:this={behind} aria-hidden="true"></canvas>
	<img class="its" bind:this={itsImage} alt="" />
	<img class="mine" bind:this={mineImage} alt="" />
	<canvas bind:this={before} aria-hidden="true"></canvas>
	{#if sides?.its.team.length}{@render health(sides.its, 'its')}{@render health(sides.mine, 'mine')}{/if}

	<div class="ui">
		<div class="talk window" aria-live="polite"><h1 tabindex="-1" bind:this={title}>{head}</h1><p>{line}</p></div>
		<div class="act">
			{#if phase === 'over'}
				<button class="go" onclick={() => game.endFight(`${other} waves and goes home too`)}>Back to the map</button>
			{:else if phase === 'lost'}
				<button class="go" onclick={() => update()}>Try again</button>
			{:else if sides && told}
				<div class={['fuse', left < 15 && 'short']} style:--left={left / TURN} role="timer" aria-label={`${Math.ceil(left)} seconds`}><i></i><small>{Math.ceil(left)}</small></div>
				{#if sure}
					<p class="ask">If you leave now, {other} wins</p>
					<div class="pair"><button class="quiet" onclick={giveUp}>Leave</button><button class="quiet" onclick={() => (sure = false)}>Stay</button></div>
				{:else}
					{#if phase === 'choose' && !auto}
						{const moves = $derived(movesOf(sides.mine))}
						<div class="pair">
							{#each moves.filter((one) => !one.slot) as one (one.action)}
								{const [name, hint] = $derived(label(one.action, activeOf(sides.mine)))}
								<button class="go" onclick={() => choose(one.action)}>{name}<small>{hint}</small></button>
							{/each}
						</div>
						{#if moves.some((one) => one.slot)}
							<div class="pair">
								{#each moves.filter((one) => one.slot) as one (one.action)}
									<button class="quiet" onclick={() => choose(one.action)}>Send {nameOf(sides.mine.team.find((each) => each.slot === one.slot)!.speciesId)}</button>
								{/each}
							</div>
						{/if}
					{/if}
					<div class="also">
						<button class="leave" aria-pressed={auto} onclick={() => (auto = !auto)}>{auto ? 'Let me choose' : 'Auto'}</button>
						<button class="leave" onclick={() => (sure = true)}>Give up</button>
					</div>
				{/if}
			{/if}
		</div>
	</div>
</section>

<style>
	.room { position: fixed; inset: 0; z-index: 2; overflow: clip; background: #3a241b; color: #fff6e4; animation: open 440ms var(--out); }
	@keyframes open { from { clip-path: circle(0 at 50% 50%); } to { clip-path: circle(100% at 50% 50%); } }
	canvas { position: absolute; inset: 0; width: 100%; height: 100%; image-rendering: pixelated; }
	img { position: absolute; translate: -50% -100%; transform-origin: 50% 100%; image-rendering: pixelated; visibility: hidden; }
	img.mine { left: calc(20% + 30px); top: calc(var(--mine) + 8px); }
	img.its { left: calc(80% - 24px); top: calc(var(--its) + 8px); }
	/* The biggest ones would stand behind the name of the other one. */
	@media (width < 700px) { img { max-width: 44vw; } }
	.hp { position: absolute; width: min(44%, 220px); padding: 9px 14px 11px; background: var(--panel); color: var(--panel-ink); clip-path: var(--notch); font-size: 1rem; font-variant-numeric: tabular-nums; }
	.hp.its { right: calc(50% + 6px); top: max(112px + env(safe-area-inset-top), var(--its) - 176px); }
	.hp.mine { left: calc(50% + 6px); top: calc(var(--mine) - 86px); }
	.hp b { display: block; font: 400 1rem/1.4 var(--display); }
	.hp i { display: block; height: 8px; margin-top: 7px; background: var(--panel-2); }
	.hp i::before, .fuse i::before { content: ''; display: block; height: 100%; background: #7fce6a; transform: scaleX(var(--left)); transform-origin: 0 50%; transition: transform 420ms var(--out); }
	.hp.low i::before { background: #e8674f; }
	.hp span { position: absolute; top: 14px; right: 14px; display: flex; gap: 3px; }
	.hp u { width: 8px; height: 8px; background: var(--sun); }
	.hp u.out { background: var(--panel-2); }
	.ui { position: absolute; inset: 0; display: grid; grid-template-rows: 1fr auto; justify-items: center; padding: calc(16px + env(safe-area-inset-top)) 20px calc(18px + env(safe-area-inset-bottom)); pointer-events: none; }
	.ui > * { width: 100%; max-width: 440px; }
	.ui button { pointer-events: auto; }
	h1 { font-size: 1rem; }
	h1:focus { outline: none; }
	.talk { place-self: start center; padding: 4px 6px 6px; background: var(--panel); color: var(--panel-ink); }
	.talk p { min-height: 1.45em; margin-top: 4px; }
	.go { align-content: center; padding: 4px; line-height: 1.15; overflow-wrap: anywhere; }
	.go small { font: 400 1rem/1.2 var(--body); }
	.quiet { padding: 6px 8px; }
	.fuse { display: grid; grid-template-columns: 1fr 2ch; gap: 10px; align-items: center; padding: 8px 14px; background: var(--panel); color: var(--panel-ink); clip-path: var(--notch); font-variant-numeric: tabular-nums; }
	.fuse i { height: 6px; background: var(--panel-2); }
	.fuse i::before { background: var(--sun); transition-duration: 250ms; transition-timing-function: linear; }
	.fuse.short i::before { background: #e8674f; }
	.fuse small { text-align: right; font-size: 1rem; }
	.ask { padding: 10px 14px; background: var(--panel); clip-path: var(--notch); text-align: center; }
	.also { display: flex; justify-content: center; gap: 6px; }
	.leave { min-height: 44px; padding: 0 18px; border: 0; background: var(--panel); color: var(--panel-ink); clip-path: var(--notch); font-weight: 400; cursor: pointer; }
	.leave[aria-pressed='true'] { background: var(--panel-ink); color: var(--panel); }
	@media (min-width: 700px) {
		.hp.its { right: calc(20% + 170px); top: calc(var(--its) - 60px); }
		.hp.mine { left: calc(20% + 190px); top: calc(var(--mine) - 90px); }
	}
	@media (prefers-reduced-motion: reduce) { .room { animation: none; } .hp i::before, .fuse i::before { transition: none; } }
</style>
