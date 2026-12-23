import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { build, type Rolldown } from 'vite';
import { expect, it } from 'vitest';

it('the app has the newest music and cards; run `pnpm phone` when this fails', async () => {
	const configFile = fileURLToPath(new URL('../vite.phone.config.ts', import.meta.url));
	const [{ output }] = (await build({ configFile, build: { write: false } })) as Rolldown.RolldownOutput[];
	expect(output[0].code === readFileSync(new URL('../../mobile/PokemonInHome.Mobile/Resources/Raw/phone.js', import.meta.url), 'utf8')).toBe(true);
}, 20_000);
