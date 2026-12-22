<script lang="ts">
	import { onMount, type Snippet } from 'svelte';

	let { labelledby, onclose, tall = false, stays = false, children }: { labelledby: string; /** A touch beside it does not close it, because there is something typed in. */ stays?: boolean; /** Head, a middle that scrolls, and foot. */ tall?: boolean; onclose: () => void; children: Snippet } = $props();
	let dialog: HTMLDialogElement;
	onMount(() => dialog.showModal());

	/** The dark around a dialog belongs to the dialog too, so only the place tells them apart. */
	function beside(event: PointerEvent) {
		if (stays || event.target !== dialog) return;
		const { left, right, top, bottom } = dialog.getBoundingClientRect();
		if (event.clientX < left || event.clientX > right || event.clientY < top || event.clientY > bottom) dialog.close();
	}
</script>

<dialog class={{ tall }} bind:this={dialog} aria-labelledby={labelledby} {onclose} onpointerdown={beside}>{@render children()}</dialog>
