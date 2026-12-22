<script lang="ts">
	import { onMount, type Snippet } from 'svelte';

	let { labelledby, onclose, tall = false, children }: { labelledby: string; /** Head, a middle that scrolls, and foot. */ tall?: boolean; onclose: () => void; children: Snippet } = $props();
	let dialog: HTMLDialogElement;
	onMount(() => dialog.showModal());
</script>

<dialog class={{ tall }} bind:this={dialog} aria-labelledby={labelledby} {onclose}>{@render children()}</dialog>
