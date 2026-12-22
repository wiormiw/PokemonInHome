import { afterEach, beforeEach, expect, it, vi } from 'vitest';
import { ApiError, api } from '#lib/api.ts';
import { look, settle, throwBall } from '#lib/encounters.ts';

const met = { id: 'e1', speciesId: 25, level: 5, expiresAt: '2026-12-22T10:05:00Z', isShiny: false };
const owned = { id: 'p1', speciesId: 25, level: 5, caughtAt: '2026-12-22T10:01:00Z', isShiny: false };
const refuse = (status: number, code: string) => () => Response.json({ status, code, detail: code }, { status });
const answer = (body: unknown, status = 200) => () => Response.json(body, { status });
const drop = () => Promise.reject(new TypeError('Failed to fetch'));

let calls: string[];
/** The answers of the server, in order. */
const server = (...answers: (() => Response | Promise<Response>)[]) => {
	vi.stubGlobal('fetch', (path: string, init?: RequestInit) => {
		calls.push(`${init?.method ?? 'GET'} ${path}`);
		const next = answers.shift();
		if (!next) throw new Error(`No answer for ${path}`);
		return next();
	});
};

beforeEach(() => {
	calls = [];
	vi.useFakeTimers();
});
afterEach(() => {
	vi.unstubAllGlobals();
	vi.useRealTimers();
});

it('waits when it looks too soon', async () => {
	server(refuse(409, 'encounter.too_soon'), answer(met, 201));
	const found = look('Meadow');
	await vi.runAllTimersAsync();
	expect((await found).id).toBe('e1');
});

it('asks for the one that is there already when the first answer was lost', async () => {
	server(answer(met));
	expect((await look('Meadow', { again: true })).id).toBe('e1');
	expect(calls).toEqual(['GET /api/encounters/active']);
});

it('does not take the one that I left alone for a new one', async () => {
	server(answer(met), answer({ ...met, id: 'e2' }, 201));
	expect((await look('Meadow', { again: true, known: 'e1' })).id).toBe('e2');
});

it('looks for a legend on its own path', async () => {
	server(answer(met, 201));
	await look('Legend');
	expect(calls).toEqual(['POST /api/encounters/legend']);
});

it('gives the outcome of the server', async () => {
	server(answer({ outcome: 'Caught', pokemonId: 'p1' }));
	expect(await throwBall(met)).toEqual({ outcome: 'Caught', pokemonId: 'p1' });
});

it('never throws a second time when an answer is lost, but asks', async () => {
	server(drop, refuse(404, 'encounter.none_active'), answer({ items: [owned] }));
	expect(await throwBall(met)).toEqual({ outcome: 'Caught', pokemonId: 'p1' });
	expect(calls.filter((call) => call.includes('throws'))).toHaveLength(1);
});

it('says that a lost throw did not count when it still stands there', async () => {
	server(drop, answer(met));
	expect((await throwBall(met)).outcome).toBe('Lost');
});

it('does not take an older one of the same kind for this one', async () => {
	server(refuse(404, 'encounter.none_active'), answer({ items: [{ ...owned, caughtAt: '2026-12-22T09:59:00Z' }] }));
	expect((await settle(met)).outcome).toBe('Fled');
});

it('says when it walked away by itself', async () => {
	server(refuse(409, 'encounter.expired'));
	expect((await throwBall(met)).outcome).toBe('Gone');
});

it('tells a dropped connection from a refusal', async () => {
	server(drop, refuse(401, 'unauthorized'));
	await expect(api('/passport')).rejects.toMatchObject({ status: 0 });
	await expect(api('/passport')).rejects.toSatisfy((error) => error instanceof ApiError && error.status === 401);
});
