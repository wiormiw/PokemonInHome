<script lang="ts">
	import { onMount, type Snippet } from 'svelte';

	let { labelledby, onclose, children }: { labelledby: string; onclose: () => void; children: Snippet } = $props();
	let dialog: HTMLDialogElement;
	onMount(() => dialog.showModal());
</script>

<dialog bind:this={dialog} aria-labelledby={labelledby} {onclose}>{@render children()}</dialog>
