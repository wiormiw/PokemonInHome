import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vite';

/** One old-fashioned script for the web view of the app. The result is in the repository, so the app builds without Node. */
export default defineConfig({
	publicDir: false,
	logLevel: 'warn',
	build: {
		target: 'es2020',
		outDir: fileURLToPath(new URL('../mobile/PokemonInHome.Mobile/Resources/Raw', import.meta.url)),
		emptyOutDir: false,
		lib: { entry: fileURLToPath(new URL('src/phone.ts', import.meta.url)), formats: ['iife'], name: 'pokemonInHome', fileName: () => 'phone.js' }
	}
});
