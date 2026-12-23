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
