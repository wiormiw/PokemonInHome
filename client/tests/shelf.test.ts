import { afterEach, expect, it, vi } from 'vitest';
import { Shelf } from '#lib/shelf.svelte.ts';

afterEach(() => vi.unstubAllGlobals());

it('shows what was typed last, also when an older answer comes later', async () => {
	const open: Record<string, (value: Response) => void> = {};
	vi.stubGlobal('fetch', vi.fn((path: string) => new Promise<Response>((done) => (open[new URL(path, 'http://game').searchParams.get('search') ?? ''] = done))));
	const answer = (search: string, id: string) => open[search]!(Response.json({ items: [{ id }], totalCount: 1 }));
	const shelf = new Shelf({ trainer: 'Blue' });

	const first = shelf.find('pi');
	const second = shelf.find('pika & co');
	answer('pika & co', 'pikachu');
	answer('pi', 'pidgey');
	await Promise.all([first, second]);

	expect(shelf.items.map((one) => one.id)).toEqual(['pikachu']);
	expect(shelf.all).toBeUndefined();
});

// Each letter is one Pokémon, and the first page is what the server says is on top now.
it.each([
	['ABC', 'ABC', 3, 'ABC', 'a meeting without a catch'],
	['ABC', 'NABC', 4, 'NABC', 'one new on top'],
	['ABCDEF', 'NAB', 7, 'NABCDEF', 'the ones further back stay'],
	['ABCDEF', 'ACD', 5, 'ACDEF', 'B is gone'],
	['ABC', 'AB', 2, 'AB', 'the last one is gone'],
	['ABCDEF', 'ABC', 5, 'ABC', 'one further back is gone, and nobody knows which one'],
	['ABCDEF', 'NAB', 6, 'NAB', 'a trade: one came, and one further back went'],
	['A', '', 0, '', 'nobody is left']
])('brings %s up to date with %s of %i', async (before, page, total, after) => {
	const letters = (text: string) => [...text].map((id) => ({ id }));
	const ask = vi.fn(async () => Response.json({ items: letters(before), totalCount: before.length }));
	vi.stubGlobal('fetch', ask);
	const shelf = new Shelf();
	await shelf.renew();
	expect(ask).not.toHaveBeenCalled();
	await shelf.more();

	ask.mockResolvedValue(Response.json({ items: letters(page), totalCount: total }));
	await shelf.renew();

	expect(shelf.items.map((one) => one.id).join('')).toBe(after);
	expect([shelf.total, shelf.all]).toEqual([total, total]);
});
