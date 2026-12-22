import { afterEach, describe, expect, it, vi } from 'vitest';
import type { Owned, Species } from '#lib/api.ts';
import { closedBy, give, moreOf, offer, PAGE, release } from '#lib/collection.ts';

const pokemon = (from: number, many: number) => Array.from({ length: many }, (_, i) => ({ id: `${from + i}` }) as Owned);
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

describe('the box', () => {
	it('shows the next ones once each, also when a new one moved all of them back', async () => {
		const fetch = answers(Response.json({ items: pokemon(PAGE - 1, PAGE), totalCount: 60 }));
		const { items, total } = await moreOf(pokemon(0, PAGE));
		expect(fetch.mock.calls[0][0]).toBe(`/api/pokemon?page=2&pageSize=${PAGE}`);
		expect(items.map((one) => one.id)).toEqual(pokemon(0, 2 * PAGE - 1).map((one) => one.id));
		expect(total).toBe(60);
	});

	it('misses nobody after one went free', async () => {
		const fetch = answers(Response.json({ items: pokemon(1, PAGE), totalCount: 59 }));
		const { items } = await moreOf(pokemon(1, PAGE - 1));
		expect(fetch.mock.calls[0][0]).toContain('page=1&');
		expect(items).toHaveLength(PAGE);
	});

	it('counts a Pokémon that is gone already as free, because the first answer can be lost', async () => {
		answers('lost', new Response('{"code":"pokemon.not_found"}', { status: 404 }));
		await expect(release('a')).rejects.toMatchObject({ status: 0 });
		await expect(release('a')).resolves.toBeUndefined();
	});

	it('says why a Pokémon cannot go', async () => {
		answers(new Response('{"code":"pokemon.in_battle"}', { status: 409 }));
		await expect(release('a')).rejects.toMatchObject({ code: 'pokemon.in_battle' });
	});
});

describe('a gift', () => {
	it('knows when the Pokémon left before, because the first answer can be lost', async () => {
		const fetch = answers('lost', new Response('{"code":"pokemon.not_found"}', { status: 404 }), new Response(null, { status: 204 }));
		await expect(give('a', 'Misty')).rejects.toMatchObject({ status: 0 });
		await expect(give('a', 'Misty')).resolves.toBe(false);
		await expect(give('a', 'Misty')).resolves.toBe(true);
		expect(fetch.mock.calls[0][0]).toBe('/api/pokemon/a/gift');
	});

	it('says that a trainer is not there, and keeps the Pokémon', async () => {
		answers(new Response('{"code":"player.not_found"}', { status: 404 }));
		await expect(give('a', 'Misty')).rejects.toMatchObject({ code: 'player.not_found' });
	});
});

describe('a trade', () => {
	it('looks into the box of a friend, whatever the name is', async () => {
		const fetch = answers(Response.json({ items: pokemon(0, 3), totalCount: 3 }));
		await moreOf([], { trainer: 'Mr. M/é' });
		expect(fetch.mock.calls[0][0]).toBe(`/api/players/Mr.%20M%2F%C3%A9/pokemon?page=1&pageSize=${PAGE}`);
	});

	it('counts an offer that is there already as sent, because the first answer can be lost', async () => {
		answers('lost', new Response('{"code":"trade.already_offered"}', { status: 409 }), new Response('{"code":"trade.too_many_open"}', { status: 409 }));
		await expect(offer('a', 'b')).rejects.toMatchObject({ status: 0 });
		await expect(offer('a', 'b')).resolves.toBeUndefined();
		await expect(offer('a', 'b')).rejects.toMatchObject({ code: 'trade.too_many_open' });
	});
});

it('names the region that keeps the others closed: half is not enough', () => {
	const species = [1, 2, 3, 4].map((id) => ({ id, region: 'Kanto' }) as Species);
	expect(closedBy(['Kanto'], species, new Set([1, 2]))).toBe('Kanto');
	expect(closedBy(['Kanto'], species, new Set([1, 2, 3]))).toBeUndefined();
});
