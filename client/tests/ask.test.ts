import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import { gather, TOUCHES } from '#lib/ask.ts';

beforeEach(() => void vi.useFakeTimers());
afterEach(() => void vi.useRealTimers());

test('messages that come together are one question, without the parts that nobody touched', () => {
	const ask = vi.fn();
	const need = gather(ask);
	need(...TOUCHES.TradeCompleted);
	need(...TOUCHES.PokedexChanged);
	need(...TOUCHES.PokedexChanged);
	expect(ask).not.toHaveBeenCalled();
	vi.runAllTimers();
	expect(ask.mock.calls).toEqual([[new Set(['trades', 'me'])]]);
});

test('a later message is a new question', () => {
	const ask = vi.fn();
	const need = gather(ask);
	need('chats');
	vi.runAllTimers();
	need('gifts');
	vi.runAllTimers();
	expect(ask.mock.calls).toEqual([[new Set(['chats'])], [new Set(['gifts'])]]);
});

test('meeting a Pokémon only asks about the trainer', () => expect(TOUCHES.PokedexChanged).toEqual(['me']));
