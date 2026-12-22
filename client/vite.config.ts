import adapter from '@sveltejs/adapter-static';
import { sveltekit } from '@sveltejs/kit/vite';
import { defineConfig } from 'vitest/config';

// The AppHost gives the address of the API. Without it: `dotnet run --project src/PokemonInHome.Api`.
const api = process.env.API_HTTP ?? 'http://localhost:5080';

export default defineConfig({
	plugins: [
		sveltekit({
			compilerOptions: {
				runes: ({ filename }) => (filename.split(/[/\\]/).includes('node_modules') ? undefined : true)
			},
			// One page for all paths. In production the API serves it, so web and API have one origin.
			adapter: adapter({ fallback: 'index.html' }),
			csp: {
				mode: 'hash',
				directives: {
					'default-src': ['self'],
					'script-src': ['self'],
					'style-src': ['self', 'unsafe-inline'],
					'img-src': ['self', 'data:', 'blob:', 'https://raw.githubusercontent.com'],
					'object-src': ['none'],
					'base-uri': ['self']
				}
			}
		})
	],
	server: {
		port: Number(process.env.PORT ?? 5173),
		proxy: { '/api': api, '/hubs': { target: api, ws: true } }
	},
	test: { include: ['tests/*.test.ts'] }
});
