<script lang="ts">
	import '@fontsource/jersey-25/400.css';
	import '@fontsource-variable/atkinson-hyperlegible-next/wght.css';
	import '../app.css';
	import type { LayoutProps } from './$types';

	let { children }: LayoutProps = $props();
</script>

{@render children()}
