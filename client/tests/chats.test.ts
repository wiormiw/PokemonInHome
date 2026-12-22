import { afterEach, describe, expect, it, vi } from 'vitest';
import type { FeedPost, Message } from '#lib/api.ts';
import { ago, isNewer, newest, PAGE, say, tell } from '#lib/chats.ts';

const lines = (from: number, many: number) => Array.from({ length: many }, (_, i) => ({ id: `m${from - i}`, from: 'Mika', text: `${from - i}`, at: '' }) as Message);
const ids = (list: Message[]) => list.map((one) => one.id);

describe('the messages on the screen, newest first', () => {
	it('puts the new ones before the old ones, once each', () => expect(ids(newest(lines(100, PAGE + 10), lines(102, PAGE)))).toEqual(ids(lines(102, PAGE + 12))));
	it('starts again when so many came that some are missing between', () => expect(ids(newest(lines(100, PAGE), lines(200, PAGE)))).toEqual(ids(lines(200, PAGE))));
	it('a short page is everything there is', () => expect(ids(newest(lines(9, 9), lines(9, 3)))).toEqual(ids(lines(9, 3))));
});

describe('sending', () => {
	const answers = (...list: (Response | 'lost')[]) => {
		const fetch = vi.fn(async (_path: string) => {
			const next = list.shift()!;
			if (next === 'lost') throw new TypeError('network');
			return next;
		});
		vi.stubGlobal('fetch', fetch);
		return fetch;
	};
	afterEach(() => vi.unstubAllGlobals());
	const mine = (id: string, text: string) => ({ id, from: 'Me', text, at: '' });
	const page = (...items: object[]) => Response.json({ items });

	it('knows that a message arrived when only the answer was lost', async () => {
		answers('lost', page(mine('m2', 'hi')));
		await expect(say('/friends/Mika', 'Me', { text: 'hi' }, [])).resolves.toBeUndefined();
	});
	it('does not take the same words from before for the new ones', async () => {
		answers('lost', page(mine('m1', 'hi')));
		await expect(say('/friends/Mika', 'Me', { text: 'hi' }, [mine('m1', 'hi')])).rejects.toMatchObject({ status: 0 });
	});
	it('says the first trouble when nothing answers', async () => {
		answers('lost', 'lost');
		await expect(say('/friends/Mika', 'Me', { text: 'hi' }, [])).rejects.toMatchObject({ status: 0 });
	});
	it('does not look when the server said no', async () => {
		const fetch = answers(new Response('{"code":"chat.too_fast"}', { status: 409 }));
		await expect(say('/friends/Mika', 'Me', { text: 'hi' }, [])).rejects.toMatchObject({ code: 'chat.too_fast' });
		expect(fetch).toHaveBeenCalledTimes(1);
	});
});

it('a chat is new until its last message was on the screen', () => {
	expect([isNewer('b', undefined), isNewer('b', 'a'), isNewer('b', 'b'), isNewer('a', 'b'), isNewer(undefined, 'a')]).toEqual([true, true, false, false, false]);
});

describe('the news', () => {
	const post = (more: Partial<FeedPost>) => ({ id: 'n', kind: 'Trade', trainer: 'Mika', at: '', isShiny: false, isOtherShiny: false, ...more }) as FeedPost;
	const words = (more: Partial<FeedPost>) => tell(post(more), 'Me', (id) => ({ 1: 'Bulbasaur', 25: 'Pikachu', 243: 'Raikou' })[id]!);
	it.each([
		[{ otherTrainer: 'Tomo', speciesId: 1, otherSpeciesId: 25, isOtherShiny: true }, 'Mika traded Bulbasaur for a shiny Pikachu with Tomo'],
		[{ trainer: 'Me', otherTrainer: 'Tomo', speciesId: 1, otherSpeciesId: 25 }, 'You traded Bulbasaur for Pikachu with Tomo'],
		[{ kind: 'Gift', otherTrainer: 'Me', speciesId: 25 }, 'Mika gave Pikachu to you'],
		[{ kind: 'BattleWon', otherTrainer: 'Me' }, 'Mika won against you'],
		[{ kind: 'BattleDrawn', trainer: 'Me', otherTrainer: 'Tomo' }, 'You and Tomo fought, and nobody won'],
		[{ kind: 'BattleDrawn', otherTrainer: 'Me' }, 'Mika and you fought, and nobody won'],
		[{ kind: 'LegendCaught', speciesId: 243 }, 'Mika caught the legend Raikou'],
		[{ kind: 'LegendCaught', speciesId: 243, isShiny: true }, 'Mika caught a shiny Raikou, a legend'],
		[{ kind: 'ShinyCaught', trainer: 'Me', speciesId: 25, isShiny: true }, 'You caught a shiny Pikachu'],
		[{ kind: 'RegionOpened', region: 'Johto' }, 'Mika came to Johto for the first time']
	] as [Partial<FeedPost>, string][])('%j', (more, sentence) => expect(words(more)).toBe(sentence));

	it('says how long ago it was, also when the clock of the device is late', () => {
		const now = Date.parse('2026-12-22T12:00:00Z');
		expect(['2026-12-22T12:00:30Z', '2026-12-22T11:58:00Z', '2026-12-22T09:00:00Z', '2026-12-21T11:00:00Z', '2026-12-10T12:00:00Z'].map((at) => ago(at, now))).toEqual(['just now', '2 minutes ago', '3 hours ago', 'yesterday', '12 days ago']);
	});
});
