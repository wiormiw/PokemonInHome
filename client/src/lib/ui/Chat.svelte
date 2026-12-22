<script lang="ts">
	import { onMount, tick, untrack } from 'svelte';
	import { api, type Message, type Owned, post } from '#lib/api.ts';
	import { ago, messagesOf, newest, PAGE, say } from '#lib/chats.ts';
	import { moreOf } from '#lib/collection.ts';
	import { called, type Game } from '#lib/game/game.svelte.ts';
	import { sprite } from '#lib/game/sprites.ts';
	import Picker from './Picker.svelte';
	import Sheet from './Sheet.svelte';

	let { game }: { game: Game } = $props();
	const me = untrack(() => game.passport!.trainerName);
	const { who = '', id } = untrack(() => game.deal);
	const key = id ?? who;
	const path = id ? `/groups/${id}` : `/friends/${encodeURIComponent(who)}`;
	let lines = $state.raw<Message[]>([]);
	let isAll = $state(true);
	let words = $state('');
	let line = $state('');
	let busy = $state(false);
	/** What the middle shows. */
	let view = $state<'talk' | 'show' | 'trainers' | 'unfriend' | 'block' | 'leave'>('talk');
	let box = $state.raw<Owned[]>([]);
	let total = $state<number>();
	let reported = $state.raw<string[]>([]);
	let read = $state(false);
	let head: HTMLHeadingElement, middle: HTMLElement;
	let input = $state<HTMLInputElement>();

	const group = $derived(game.chats?.groups.find((one) => one.id === id));
	const title = $derived(id ? (group?.name ?? 'Group') : who);
	const friend = $derived(game.friends.find((one) => one.trainerName === who));
	const free = $derived(game.friends.filter((one) => one.state === 'Friend' && !group?.members.includes(one.trainerName) && !group?.invited.includes(one.trainerName)));
	const about = $derived(
		{
			talk: id ? (group?.members.length === 1 ? 'Only you are here. Invite somebody' : (group?.members.join(', ') ?? '')) : friend?.isOnline ? 'Online now' : 'Not online, but it waits here',
			show: 'Which one do you want to show?',
			trainers: 'Everybody can invite a friend. The first one can send somebody away',
			unfriend: `You cannot talk, trade or fight with ${who} any more. You can ask each other again`,
			block: `${who} cannot write to you or ask you again, and does not get a message about it`,
			leave: 'You will not see this group any more'
		}[view]
	);

	/** One question to the server. The words on the screen stay when it fails. */
	async function ask(what: () => Promise<unknown>, done = '') {
		if (busy) return;
		busy = true;
		line = '';
		try {
			await what();
			line = done;
		} catch (error) {
			line = game.trouble(error);
		} finally {
			busy = false;
		}
	}

	/** Goes up with each reading, so an old answer does not win over a newer one. */
	let reading = 0;
	async function load() {
		const mine = ++reading;
		try {
			const page = await messagesOf(path);
			if (mine !== reading) return;
			const atEnd = !read || middle.scrollHeight - middle.scrollTop - middle.clientHeight < 80;
			const next = newest(lines, page);
			// Everything is here when the first page was short, or when nothing older came before.
			if (!read || next === page) isAll = page.length < PAGE;
			lines = next;
			if (!read) line = '';
			read = true;
			await tick();
			if (view !== 'talk') return;
			if (atEnd) middle.scrollTop = middle.scrollHeight;
			game.sawChat(key, lines[0]?.id);
		} catch (error) {
			if (mine === reading) line = game.trouble(error);
		}
	}
	$effect(() => {
		void game.chatNews;
		untrack(() => void load());
	});
	// Only with a keyboard: on a phone it would open over the words at once.
	onMount(() => (matchMedia('(pointer: fine)').matches ? input! : head).focus());

	const older = () =>
		ask(async () => {
			const page = await messagesOf(path, Math.floor(lines.length / PAGE) + 1);
			const known = new Set(lines.map((one) => one.id));
			const height = middle.scrollHeight;
			lines = [...lines, ...page.filter((one) => !known.has(one.id))];
			isAll = page.length < PAGE;
			await tick();
			// The words under the eyes stay where they are.
			middle.scrollTop += middle.scrollHeight - height;
		});

	async function turn(next: typeof view) {
		view = next;
		line = '';
		await tick();
		if (next === 'talk') {
			middle.scrollTop = middle.scrollHeight;
			game.sawChat(key, lines[0]?.id);
		} else middle.scrollTop = 0;
		head.focus();
	}
	async function sent() {
		await load();
		middle.scrollTop = middle.scrollHeight;
	}
	const send = (event: SubmitEvent) => {
		event.preventDefault();
		const text = words.trim();
		if (!text) return;
		return ask(async () => {
			await say(path, me, { text }, lines);
			// Somebody can write the next words while these are on their way.
			if (words.trim() === text) words = '';
			await sent();
		});
	};
	const more = () => ask(async () => void ({ items: box, total } = await moreOf(box)));
	async function choose() {
		await turn('show');
		if (total === undefined) await more();
	}
	const show = (one: Owned) =>
		ask(async () => {
			await say(path, me, { pokemonId: one.id }, lines);
			await turn('talk');
			await sent();
		});
	const report = (one: Message) =>
		ask(async () => {
			await post(`/messages/${one.id}/report`);
			reported = [...reported, one.id];
		});
	const block = () =>
		ask(async () => {
			await api('/blocks', { trainerName: who });
			game.need('friends', 'blocks', 'chats');
			game.openDialog('friends');
		});
	const unfriend = () =>
		ask(async () => {
			await api(`/friends/${encodeURIComponent(who)}`, undefined, 'DELETE');
			game.need('friends', 'chats', 'battles');
			game.openDialog('friends');
		});
	const remove = (name: string) =>
		ask(async () => {
			await api(`${path}/members/${encodeURIComponent(name)}`, undefined, 'DELETE');
			game.need('chats');
			if (name === me) game.openDialog('friends');
		});
	const invite = (name: string) =>
		ask(async () => {
			await api(`${path}/invites`, { trainerName: name });
			game.need('chats');
		}, `${name} got your invite`);
</script>

<Sheet labelledby="chatName" tall onclose={() => game.closeDialog('chat')}>
	<header>
		<h2 id="chatName" tabindex="-1" bind:this={head}>{title}</h2>
		<p class="soft" aria-live="polite">{line || about}</p>
		{#if view === 'talk'}
			<div class="tools">
				<button class="quiet" onclick={choose}>Show a Pokémon</button>
				{#if id}
					<button class="quiet" onclick={() => turn('trainers')}>Trainers</button>
					<button class="quiet" onclick={() => turn('leave')}>Leave</button>
				{:else}
					<button class="quiet" onclick={() => turn('unfriend')}>Remove friend</button>
					<button class="quiet" onclick={() => turn('block')}>Block</button>
				{/if}
			</div>
		{/if}
	</header>
	<!-- It scrolls, so the keyboard has to reach it. -->
	<!-- svelte-ignore a11y_no_noninteractive_tabindex -->
	<div class="middle" bind:this={middle} tabindex="0" role="region" aria-label={view === 'talk' ? 'Messages' : about}>
		{#if view === 'talk'}
			{#if read && !isAll}<button class="quiet older" disabled={busy} onclick={older}>Show older words</button>{/if}
			{#if read && !lines.length}<p class="empty">Nobody said anything yet</p>{/if}
			<ol role="log">
				{#each lines.toReversed() as one (one.id)}
					{const mine = $derived(one.from === me)}
					<li class={{ mine }}>
						{#if id && !mine}<b>{one.from}</b>{/if}
						{#if one.pokemon}
							{const shown = $derived(one.pokemon)}
							<div class={['shown says', one.from === me && 'own']}>
								<img src={sprite(shown.speciesId, { shiny: shown.isShiny })} alt="" />
								<span>{called(game, shown)}<small>{shown.isShiny ? 'Shiny, level' : 'Level'} {shown.level}, caught by {shown.originalTrainer === me ? 'you' : shown.originalTrainer}</small></span>
							</div>
						{/if}
						{#if one.text}<p class={['says', one.from === me && 'own']}>{one.text}</p>{/if}
						<small>{ago(one.at)}{#if !mine}<button disabled={busy || reported.includes(one.id)} onclick={() => report(one)}>{reported.includes(one.id) ? 'Reported, thank you' : 'Report'}</button>{/if}</small>
					</li>
				{/each}
			</ol>
		{:else if view === 'show'}
			<Picker {game} list={box} {total} {busy} onpick={show} onmore={more} />
		{:else if view === 'trainers' && group}
			<ul>
				{#each group.members as name (name)}
					<li><div>{name}{name === me ? ', you' : ''}</div>{#if group.members[0] === me && name !== me}<button class="quiet" disabled={busy} onclick={() => remove(name)}>Send away</button>{/if}</li>
				{/each}
				{#each group.invited as name (name)}
					<li><div>{name}<small>Did not answer yet</small></div>{#if group.members[0] === me}<button class="quiet" disabled={busy} onclick={() => remove(name)}>Take it back</button>{/if}</li>
				{/each}
				{#each free as one (one.trainerName)}
					<li><div>{one.trainerName}</div><button class="quiet" disabled={busy} onclick={() => invite(one.trainerName)}>Invite</button></li>
				{/each}
			</ul>
		{/if}
	</div>
	<footer>
		{#if view === 'talk'}
			<form onsubmit={send}>
				<input bind:this={input} bind:value={words} maxlength="300" autocomplete="off" aria-label="Your message" placeholder="Write something" enterkeyhint="send" />
				<button class="quiet" disabled={busy}>Send</button>
			</form>
			<button class="go" onclick={() => game.openDialog('friends')}>Back to your friends</button>
		{:else}
			{#if view === 'unfriend'}<button class="quiet" disabled={busy} onclick={unfriend}>Remove {who}</button>
			{:else if view === 'block'}<button class="quiet" disabled={busy} onclick={block}>Block {who}</button>
			{:else if view === 'leave'}<button class="quiet" disabled={busy} onclick={() => remove(me)}>Leave the group</button>{/if}
			<button class="go" onclick={() => turn('talk')}>Back to the chat</button>
		{/if}
	</footer>
</Sheet>

<style>
	h2:focus { outline: none; }
	.soft { margin-bottom: 12px; overflow-wrap: anywhere; }
	.tools { display: flex; flex-wrap: wrap; gap: 6px; margin-bottom: 12px; }
	.tools .quiet { padding: 0 14px; }
	.middle { margin: 0 -12px; padding: 12px; overflow-y: auto; overscroll-behavior: contain; border-block: 1px solid var(--panel-2); }
	.older { width: 100%; margin-bottom: 14px; }
	.empty { color: var(--panel-muted); }
	ol { display: grid; gap: 10px; margin: 0; padding: 0; list-style: none; }
	ol li { justify-self: start; max-width: 85%; min-width: 0; }
	ol li.mine { justify-self: end; }
	ol b { display: block; margin-bottom: 3px; font-weight: 600; font-size: 1rem; }
	ol p, .shown { width: fit-content; padding: 3px 8px 5px; background: var(--panel-2); line-height: 1.35; overflow-wrap: anywhere; }
	.mine p, .mine .shown { margin-left: auto; background: var(--panel-ink); color: var(--panel); }
	.shown + p { margin-top: 4px; }
	.shown { display: flex; align-items: center; gap: 10px; }
	.shown img { width: 72px; height: 72px; object-fit: contain; image-rendering: pixelated; }
	small { display: block; color: var(--panel-muted); font-weight: 400; font-size: 1rem; }
	.mine small { text-align: right; }
	.mine .shown small { color: inherit; text-align: left; }
	ol li > small button { min-height: 32px; padding: 0 10px; border: 0; background: none; color: inherit; font: inherit; text-decoration: underline; cursor: pointer; }
	ol li > small button:disabled { text-decoration: none; cursor: default; }
	ol li > small button:focus-visible { outline-offset: -3px; }
	ul { margin: 0; padding: 0; list-style: none; }
	ul li { display: flex; align-items: center; gap: 12px; min-height: 60px; padding: 8px 0; border-bottom: 1px solid var(--panel-2); }
	ul div { flex: 1; min-width: 0; overflow-wrap: anywhere; font-weight: 600; }
	footer { display: grid; gap: 10px; padding-top: 12px; }
	form { display: grid; grid-template-columns: minmax(0, 1fr) auto; gap: 8px; }
</style>
