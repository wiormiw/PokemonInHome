<script lang="ts">
	import '@fontsource/dotgothic16/latin-400.css';
	import '../app.css';
	import { onMount } from 'svelte';
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import { api } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
	import SignIn from '#lib/SignIn.svelte';
	import Wait from '#lib/Wait.svelte';
	import type { LayoutProps } from './$types';

	let { children }: LayoutProps = $props();
	const task = new Task();
	const pages = $derived([
		{ path: '/', name: 'Reports', isOpen: desk.may('HandleReports') },
		{ path: '/players', name: 'Players', isOpen: desk.may('SuspendPlayers') },
		{ path: '/staff', name: 'Staff', isOpen: desk.may('ManageStaff') },
		{ path: '/account', name: 'You', isOpen: true }
	]);

	const isAllowed = $derived(pages.some((one) => one.path === page.url.pathname && one.isOpen));
	// The address stays when somebody else signs in, and everybody can type one.
	$effect(() => {
		if (desk.me && !isAllowed) void goto('/', { replaceState: true });
	});

	onMount(() => void desk.open());

	const signOut = () =>
		task.run(async () => {
			await api('/auth/logout', undefined, 'POST');
			desk.me = undefined;
			desk.line = '';
		});
</script>

<svelte:head><title>Pokémon in Home, staff</title></svelte:head>

{#if desk.me}
	<header>
		<strong>Pokémon in Home</strong>
		<nav aria-label="Pages">
			{#each pages.filter((one) => one.isOpen) as one (one.path)}<a href={one.path} aria-current={page.url.pathname === one.path ? 'page' : undefined}>{one.name}</a>{/each}
		</nav>
		<button onclick={signOut} disabled={task.busy}>Sign out</button>
	</header>
	<main>
		<p class="trouble" aria-live="assertive">{task.trouble}</p>
		{#if isAllowed}{@render children()}{/if}
	</main>
{:else if desk.me === null}
	<main><Wait /></main>
{:else}
	<SignIn />
{/if}

<style>
	header { display: grid; grid-template-columns: auto 1fr auto; gap: 0 32px; align-items: center; padding: 8px max(16px, (100% - 1120px) / 2); background: var(--bar); color: var(--bar-ink); --ring: var(--sun); }
	strong { font: 400 1.25rem/1 var(--pixel); }
	nav { display: flex; gap: 4px; }
	a { display: grid; align-items: center; min-height: 40px; padding: 0 12px; border-radius: 8px; color: var(--bar-soft); text-decoration: none; }
	a:hover { color: var(--bar-ink); }
	a[aria-current] { background: var(--bar-on); color: var(--bar-ink); }
	header button { border-color: transparent; background: none; color: var(--bar-soft); }
	header button:hover { background: var(--bar-on); color: var(--bar-ink); }
	main { display: grid; gap: 24px; width: min(1120px, 100% - 32px); margin: 32px auto 64px; }
	@media (max-width: 760px) {
		header { grid-template-columns: 1fr auto; }
		nav { grid-column: 1 / -1; grid-row: 2; }
		nav a { flex: 1; min-height: 44px; padding: 0 4px; justify-content: center; }
		main { margin-top: 24px; }
	}
</style>
