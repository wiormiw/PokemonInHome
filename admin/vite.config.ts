import adapter from '@sveltejs/adapter-static';
import { sveltekit } from '@sveltejs/kit/vite';
import { defineConfig } from 'vite';

// The AppHost gives the address of the API. Without it: `dotnet run --project src/PokemonInHome.Api`.
const api = process.env.API_HTTP ?? 'http://localhost:5080';

export default defineConfig({
	plugins: [
		sveltekit({
			compilerOptions: {
				runes: ({ filename }) => (filename.split(/[/\\]/).includes('node_modules') ? undefined : true)
			},
			// One page for all paths. In production Caddy serves it at admin.<domain>, and sends /api to the API.
			adapter: adapter({ fallback: 'index.html' }),
			csp: {
				mode: 'hash',
				directives: {
					'default-src': ['self'],
					'script-src': ['self'],
					'style-src': ['self', 'unsafe-inline'],
					'object-src': ['none'],
					'base-uri': ['self']
				}
			}
		})
	],
	// The faces are drawn by the code of the game.
	server: { fs: { allow: ['../client/src'] }, port: Number(process.env.PORT ?? 5174), proxy: { '/api': api } }
});
