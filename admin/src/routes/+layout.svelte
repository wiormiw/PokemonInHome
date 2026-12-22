<script lang="ts">
	import '../app.css';
	import { onMount } from 'svelte';
	import { page } from '$app/state';
	import { api } from '#lib/api.ts';
	import { desk, Task } from '#lib/desk.svelte.ts';
	import SignIn from '#lib/SignIn.svelte';
	import type { LayoutProps } from './$types';

	let { children }: LayoutProps = $props();
	const task = new Task();
	const pages = $derived([
		{ path: '/', name: 'Reports', isOpen: desk.may('HandleReports') },
		{ path: '/players', name: 'Players', isOpen: desk.may('SuspendPlayers') },
		{ path: '/staff', name: 'Staff', isOpen: desk.may('ManageStaff') },
		{ path: '/account', name: 'Your account', isOpen: true }
	]);

	onMount(() => void desk.open());

	const signOut = () =>
		task.run(async () => {
			await api('/auth/logout', undefined, 'POST');
			desk.me = undefined;
			desk.line = '';
		});
</script>

<svelte:head><title>Staff · Pokémon in Home</title></svelte:head>

{#if desk.me}
	<header>
		<b>Pokémon in Home</b>
		<nav aria-label="Pages">
			{#each pages.filter((one) => one.isOpen) as one (one.path)}<a href={one.path} aria-current={page.url.pathname === one.path ? 'page' : undefined}>{one.name}</a>{/each}
		</nav>
		<div class="row me"><small>{desk.me.email}, {desk.me.role.toLowerCase()}</small><button onclick={signOut} disabled={task.busy}>Sign out</button></div>
	</header>
	<p class="trouble note" aria-live="assertive">{task.trouble}</p>
	<main>{@render children()}</main>
{:else if desk.me === null}
	<p class="note soft">One moment</p>
{:else}
	<SignIn />
{/if}

<style>
	header { display: flex; flex-wrap: wrap; gap: 8px 24px; align-items: center; padding: 12px 24px; border-bottom: 1px solid var(--line); background: var(--sheet); }
	nav { display: flex; flex-wrap: wrap; gap: 4px; }
	a { padding: 8px 12px; border-radius: 8px; color: var(--soft); text-decoration: none; }
	a:hover { color: var(--ink); }
	a[aria-current] { background: var(--ground); color: var(--ink); font-weight: 600; }
	.me { margin-left: auto; }
	.me small { overflow-wrap: anywhere; }
	main { display: grid; gap: 24px; width: min(880px, 100% - 32px); margin: 32px auto 64px; }
	.note { padding: 16px 24px; }
</style>
