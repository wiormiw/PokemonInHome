<script lang="ts">
	import { onMount, tick } from 'svelte';
	import { resolve } from '$app/paths';
	import { api, type Attack, type Owned, post } from '#lib/api.ts';
	import { attackOf, KNOWN, poolOf } from '#lib/battles.ts';
	import { give, moreOf, release } from '#lib/collection.ts';
	import { called as calledBy, type Game } from '#lib/game/game.svelte.ts';
	import { lawn } from '#lib/game/ground.ts';
	import { longDate, spacedCode } from '#lib/game/kinds.ts';
	import { timeNow } from '#lib/game/light.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import { pen } from '#lib/game/pixels.ts';
	import { drawFace, FACE, lookOf } from '#lib/game/trainer.ts';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	const grass = $derived(`url(${lawn(game.passport!.region, timeNow())})`);
	let list = $state.raw<Owned[]>([]);
	let total = $state<number>();
	let one = $state.raw<Owned>();
	let line = $state('');
	let nickname = $state('');
	let code = $state('');
	let asking = $state(false);
	/** Choosing a friend for a gift, and then their name. */
	let giving = $state(false);
	let friend = $state('');
	/** The attacks that I am choosing, or nothing when I am not. */
	let picked = $state.raw<Attack[]>();
	let busy = $state(false);
	let head: HTMLHeadingElement;

	const kind = (of: Owned) => game.species.get(of.speciesId)?.name ?? 'Pokémon';
	const called = (of: Owned) => calledBy(game, of);
	const level = (of: Owned) => `${of.isShiny ? 'Shiny, level' : 'Level'} ${of.level}`;
	const friends = $derived(game.friends.filter((one) => one.state === 'Friend'));
	const gift = $derived(friend ? `It goes to ${friend} for ever, and you get nothing back` : friends.length ? 'Who gets it?' : 'You need a friend first. Ask somebody with their name');
	const typesOf = (of: Owned) => game.species.get(of.speciesId)!;
	const attacks = (of: Owned) => of.moves ?? poolOf(typesOf(of)).slice(0, KNOWN);
	const stat = (name: string) => name.replace(/(?<=.)[A-Z]/g, ' $&').toLowerCase();
	const nature = ({ nature: { name, more, less } }: Owned) => (more ? `${name}: more ${stat(more)}, less ${stat(less!)}` : `${name}: balanced`);
	const count = $derived(total === undefined ? 'Calling everybody' : total ? `${total} Pokémon live here. There is always room for one more` : 'Nobody lives here yet. Go and catch the first one');
	const about = (of: Owned) =>
		`${of.nickname ? `${kind(of)}. ` : ''}${level(of)}. ${of.originalTrainer === game.passport!.trainerName ? 'You caught it' : `${of.originalTrainer} caught it`} on ${longDate(of.caughtAt)}. ${nature(of)}`;

	/** Runs one question to the server. The words say what went wrong, and nothing on the screen gets lost. */
	async function ask(what: () => Promise<void>) {
		if (busy) return;
		busy = true;
		line = '';
		try {
			await what();
		} catch (error) {
			line = game.trouble(error);
		} finally {
			busy = false;
		}
	}

	const more = () =>
		ask(async () => {
			const next = list.length;
			({ items: list, total } = await moreOf(list));
			await tick();
			// The button moved away from under the finger, so go on at the first new one.
			if (next) document.querySelectorAll<HTMLElement>('.yard button')[next]?.focus();
		});
	onMount(more);

	async function show(next?: Owned) {
		const from = one;
		one = next;
		line = code = '';
		asking = giving = false;
		picked = undefined;
		friend = '';
		nickname = next?.nickname ?? '';
		await tick();
		const button = next ? undefined : document.querySelector<HTMLElement>(`[data-id="${from?.id}"]`);
		(button ?? head).focus();
	}

	const rename = (event: SubmitEvent) => {
		event.preventDefault();
		const before = one!;
		return ask(async () => {
			const name = nickname.trim();
			await api(`/pokemon/${before.id}/nickname`, { nickname: name }, 'PUT');
			const after = { ...before, nickname: name || undefined };
			list = list.map((other) => (other.id === before.id ? after : other));
			one = after;
			line = name ? `It listens to ${name} now` : `It is only ${kind(after)} again`;
		});
	};

	async function pick(next?: Attack[]) {
		[picked, line] = [next, ''];
		await tick();
		head.focus();
	}
	const learn = () => {
		const before = one!;
		const moves = picked!;
		return ask(async () => {
			await api(`/pokemon/${before.id}/moves`, { moves }, 'PUT');
			one = { ...before, moves };
			list = list.map((other) => (other.id === before.id ? one! : other));
			await pick();
			line = `${called(before)} is ready for the next battle`;
		});
	};

	/** The words of `go` say how it left. */
	const leave = (go: (gone: Owned) => Promise<string>) => {
		const gone = one!;
		return ask(async () => {
			const words = await go(gone);
			list = list.filter((other) => other.id !== gone.id);
			total!--;
			await show();
			line = words;
		});
	};
	const letGo = () =>
		leave(async (gone) => {
			await release(gone.id);
			return `${called(gone)} looked back once, and then it was gone`;
		});
	const giveAway = () => {
		const name = friend;
		return leave(async (gone) => ((await give(gone.id, name)) ? `${called(gone)} lives with ${name} now` : `${called(gone)} left your box already`));
	};
	/** One step of a gift. The question moves, so the focus goes with it. */
	async function step(on: boolean, name = '') {
		[giving, friend, line] = [on, name, ''];
		await tick();
		head.focus();
	}
</script>

<Sheet labelledby="boxName" onclose={() => game.closeDialog('box')}>
	<h2 id="boxName" tabindex="-1" bind:this={head}>{one ? called(one) : 'Your box'}</h2>
	<p class="soft" aria-live="polite">{line || (one ? (asking ? `${called(one)} goes back to the wild, for ever. You cannot undo this` : giving ? gift : picked ? `Choose ${KNOWN} attacks for its battles. ${picked.length} of ${KNOWN}` : about(one)) : count)}</p>
	{#if one}
		<div class="portrait" style:background-image={grass}><img src={sprite(one.speciesId, { shiny: one.isShiny, moving: true })} alt={`${one.isShiny ? 'Shiny ' : ''}${kind(one)}`} /></div>
		{#if asking}
			<div class="act">
				<button class="quiet" disabled={busy} onclick={letGo}>Let {called(one)} go</button>
				<button class="go" disabled={busy} onclick={() => (asking = false)}>Keep it</button>
			</div>
		{:else if picked}
			<div class="act attacks">
				{#each poolOf(typesOf(one)) as attack (attack)}
					{const [name, hint] = $derived(attackOf(attack, typesOf(one)))}
					{const on = $derived(picked.includes(attack))}
					<button class="quiet" aria-pressed={on} disabled={!on && picked.length === KNOWN} onclick={() => (picked = on ? picked!.filter((other) => other !== attack) : [...picked!, attack])}>{name}<small>{hint}</small></button>
				{/each}
			</div>
			<div class="act">
				<button class="go" disabled={busy || picked.length < KNOWN} onclick={learn}>Learn these</button>
				<button class="quiet" disabled={busy} onclick={() => pick()}>Leave it as it is</button>
			</div>
		{:else if friend}
			<div class="act">
				<button class="go" disabled={busy} onclick={giveAway}>Give it to {friend}</button>
				<button class="quiet" disabled={busy} onclick={() => step(true)}>Choose somebody else</button>
				<button class="quiet" disabled={busy} onclick={() => step(false)}>Keep it</button>
			</div>
		{:else if giving}
			<div class="act">
				{#each friends as each (each.trainerName)}
					<button class="quiet who" onclick={() => step(true, each.trainerName)}><canvas width={FACE} height={FACE} aria-hidden="true" {@attach (canvas) => drawFace(pen(canvas), lookOf(each))}></canvas>{each.trainerName}</button>
				{:else}
					<button class="quiet" onclick={() => game.openDialog('friends')}>To your friends</button>
				{/each}
				<button class="go" onclick={() => step(false)}>Keep it</button>
			</div>
		{:else}
			<form onsubmit={rename}>
				<label>Nickname<input bind:value={nickname} maxlength="20" placeholder={kind(one)} autocomplete="off" /></label>
				<button class="quiet" disabled={busy}>Save name</button>
			</form>
			<div class="act">
				<button class="quiet" onclick={() => pick(attacks(one!))}>Change its attacks<small>{attacks(one).map((each) => attackOf(each, typesOf(one!))[0]).join(', ')}</small></button>
				{#if code}
					<a class="quiet" href={resolve('/card/[[code]]', { code })} target="_blank">Open the card {spacedCode(code)}</a>
				{:else}
					<button class="quiet" disabled={busy} onclick={() => ask(async () => void ({ code } = await post<{ code: string }>(`/pokemon/${one!.id}/card`)))}>Its card, for everybody</button>
				{/if}
				{#if total! > 1}
					<button class="quiet" disabled={busy} onclick={() => step(true)}>Give it to a friend</button>
					<button class="quiet" disabled={busy} onclick={() => ((asking = true), (line = ''))}>Let it go</button>
				{:else}
					<p>It is your only one, so it stays with you</p>
				{/if}
			</div>
		{/if}
	{:else}
		{#if list.length}
			<ul class="yard" style:background-image={grass}>
				{#each list as each (each.id)}
					<li>
						<button data-id={each.id} onclick={() => show(each)}>
							<span class="stand"><img src={sprite(each.speciesId, { shiny: each.isShiny, moving: true })} alt="" loading="lazy" /></span>
							<span class="sign">{called(each)}<small>{level(each)}</small></span>
						</button>
					</li>
				{/each}
			</ul>
		{/if}
		{#if total === undefined ? !busy : list.length < total}
			<div class="act"><button class="quiet" disabled={busy} onclick={more}>{total === undefined ? 'Try again' : `Show more, ${total - list.length} are further back`}</button></div>
		{/if}
	{/if}
	<div class="sticky">
		{#if one}{#if !asking && !giving && !picked}<button class="go" onclick={() => show()}>Back to the box</button>{/if}{:else}<button class="go" onclick={() => game.closeDialog('box')}>Back to the map</button>{/if}
	</div>
</Sheet>

<style>
	h2:focus { outline: none; }
	.yard, .portrait { background-size: 192px 192px; image-rendering: pixelated; }
	.yard { display: grid; grid-template-columns: repeat(auto-fill, minmax(104px, 1fr)); gap: 6px; margin: 0 -20px 14px; padding: 14px 10px 26px; list-style: none; }
	.yard li:nth-child(3n + 2) { translate: 0 14px; }
	.yard li:nth-child(4n) { translate: 4px 5px; }
	.yard button { display: grid; justify-items: center; width: 100%; padding: 0 0 6px; border: 0; background: none; color: var(--panel-ink); cursor: pointer; }
	.stand { display: grid; place-items: end center; width: 100%; height: 92px; }
	.stand img { max-width: 112%; max-height: 92px; }
	.sign { max-width: 100%; padding: 5px 10px 6px; background: var(--panel); clip-path: var(--notch); font-weight: 400; font-size: .9375rem; line-height: 1.2; overflow-wrap: anywhere; }
	.sign small { display: block; color: var(--panel-muted); font-size: .875rem; }
	@media (hover: hover) { .yard button:hover .sign { background: var(--panel-2); } }
	.portrait { display: grid; place-items: end center; height: 208px; margin: 14px -20px 18px; padding-bottom: 28px; }
	.portrait img { height: 150px; }
	form { display: grid; grid-template-columns: minmax(0, 1fr) auto; gap: 8px; align-items: end; margin-bottom: 14px; }
	label { display: grid; gap: 4px; font-size: .9375rem; }
	.act { margin-bottom: 14px; }
	.who { grid-template-columns: 40px auto; justify-content: start; gap: 12px; min-height: 56px; overflow-wrap: anywhere; text-align: left; }
	.who canvas { width: 40px; image-rendering: pixelated; }
	.attacks { grid-template-columns: repeat(auto-fill, minmax(140px, 1fr)); }
	.act small { display: block; font-size: .875rem; line-height: 1.25; }
	.act button:has(small) { align-content: center; gap: 2px; padding: 8px 10px; }
	.attacks [aria-pressed='true'] { background: var(--panel-ink); color: var(--panel); }
	.act p { color: var(--panel-muted); }
	.go:disabled { background: var(--panel-2); color: var(--panel-muted); cursor: default; }
	.quiet:disabled { color: var(--panel-muted); cursor: default; }
</style>
