<script lang="ts">
	import type { Shelf } from '#lib/shelf.svelte.ts';

	/** The words are for a box. `onfail` hears why it did not work. */
	let { shelf, onfail }: { shelf: Shelf; onfail: (error: unknown) => void } = $props();
	let timer: ReturnType<typeof setTimeout> | undefined;

	/** After a short rest, so a name is one question and not one for each letter. */
	function type(event: Event & { currentTarget: HTMLInputElement }) {
		const words = event.currentTarget.value.trim();
		clearTimeout(timer);
		timer = setTimeout(() => shelf.find(words).catch(onfail), 250);
	}
	$effect(() => () => clearTimeout(timer));
</script>

<!-- It stays while somebody searches, also when nobody is found. In a small box everybody can be seen at once. -->
{#if shelf.search || (shelf.all ?? 0) > 6}
	<label>Search<input type="search" value={shelf.search} oninput={type} maxlength="30" placeholder="A name, or shiny" autocomplete="off" enterkeyhint="search" /></label>
	{#if shelf.search && shelf.total === 0}<p role="status">Nobody here has that name</p>{/if}
{/if}

<style>
	label { display: grid; gap: 4px; margin-bottom: 14px; font-size: 1rem; }
	input { appearance: none; }
	p { margin-bottom: 14px; color: var(--panel-muted); }
</style>
