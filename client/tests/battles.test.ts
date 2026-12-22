import { describe, expect, test } from 'vitest';
import type { Battle, Fighter } from '#lib/api.ts';
import { apply, hasNewTurn, movesOf, sidesOf } from '#lib/battles.ts';

const fighter = (slot: number, hp: number, more: Partial<Fighter> = {}): Fighter => ({ slot, pokemonId: `p${slot}`, speciesId: slot, type1: 'Water', hp, maxHp: 100, isShiny: false, ...more });
const before: Battle = {
	id: 'b', state: 'Active', turn: 3, deadline: '2026-01-01T00:00:00Z', lastTurn: [],
	challenger: { trainer: 'Ann', ready: false, activeSlot: 1, team: [fighter(1, 60), fighter(2, 100)] },
	opponent: { trainer: 'Bo', ready: false, activeSlot: 1, team: [fighter(1, 20), fighter(2, 90)] }
};
const after: Battle = {
	...before, turn: 4,
	challenger: { ...before.challenger, activeSlot: 2, team: [fighter(1, 60), fighter(2, 85)] },
	opponent: { ...before.opponent, activeSlot: 2, team: [fighter(1, 0), fighter(2, 90)] },
	lastTurn: [
		{ kind: 'Switch', byChallenger: true, slot: 2 },
		{ kind: 'Attack', byChallenger: false, slot: 1, type: 'Water', damage: 15, effectiveness: 1, missed: false },
		{ kind: 'Attack', byChallenger: true, slot: 2, type: 'Fire', damage: 45, effectiveness: 2, missed: false },
		{ kind: 'Faint', byChallenger: false, slot: 1 },
		{ kind: 'Switch', byChallenger: false, slot: 2 }
	]
};

test('playing the steps of a turn ends where the server ended', () => {
	const end = after.lastTurn.reduce(apply, before);
	expect(end.challenger).toEqual(after.challenger);
	expect(end.opponent).toEqual(after.opponent);
});

describe('a turn is played once', () => {
	test('the next turn is new', () => expect(hasNewTurn(before, after)).toBe(true));
	test('the same answer again is not', () => expect(hasNewTurn(after, after)).toBe(false));
	test('the last hit ends the battle in the same turn', () => expect(hasNewTurn(before, { ...after, turn: 3, state: 'Finished' })).toBe(true));
	test('somebody who gives up does not play the old turn again', () => expect(hasNewTurn(after, { ...after, state: 'Finished' })).toBe(false));
});

test('each player sees their own side', () => {
	expect(sidesOf(before, 'Ann').mine.trainer).toBe('Ann');
	expect(sidesOf(before, 'Bo').mine.trainer).toBe('Bo');
	expect(sidesOf(before, 'Bo').its.trainer).toBe('Ann');
});

test('only moves that the server takes are offered', () => {
	const team = [fighter(1, 50, { type2: 'Ice' }), fighter(2, 0), fighter(3, 10)];
	expect(movesOf({ trainer: 'Ann', ready: false, activeSlot: 1, team }).map((one) => one.action)).toEqual(['Quick', 'Primary', 'Secondary', 'SwitchTo3']);
	expect(movesOf({ trainer: 'Ann', ready: false, activeSlot: 3, team }).map((one) => one.action)).toEqual(['Quick', 'Primary', 'SwitchTo1']);
});
