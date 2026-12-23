import { describe, expect, test } from 'vitest';
import type { Battle, Fighter } from '#lib/api.ts';
import { apply, attackOf, hasNewTurn, movesOf, newsOf, poolOf, sidesOf } from '#lib/battles.ts';

const fighter = (slot: number, hp: number, more: Partial<Fighter> = {}): Fighter => ({ slot, pokemonId: `p${slot}`, speciesId: slot, type1: 'Water', hp, maxHp: 100, isShiny: false, isSlowed: false, ...more });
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

test('a rest and a slow attack show on the right one, and going out ends the slow part', () => {
	const steps: Battle['lastTurn'] = [{ kind: 'Heal', byChallenger: true, slot: 1, healed: 30 }, { kind: 'Slowed', byChallenger: false, slot: 1 }];
	const slow = steps.reduce(apply, before);
	expect([slow.challenger.team[0].hp, slow.opponent.team[0].isSlowed, slow.challenger.team[0].isSlowed]).toEqual([90, true, false]);
	expect(apply(slow, { kind: 'Switch', byChallenger: false, slot: 2 }).opponent.team[0].isSlowed).toBe(false);
});

test('only moves that the server takes are offered', () => {
	const moves: Fighter['moves'] = ['Cover', 'Heal', 'Slow'];
	const team = [fighter(1, 50, { moves, healsLeft: 1 }), fighter(2, 0), fighter(3, 10, { moves, healsLeft: 0 })];
	expect(movesOf({ trainer: 'Ann', ready: false, activeSlot: 1, team }).map((one) => one.action)).toEqual(['Cover', 'Heal', 'Slow', 'SwitchTo3']);
	expect(movesOf({ trainer: 'Ann', ready: false, activeSlot: 3, team }).map((one) => one.action)).toEqual(['Cover', 'Slow', 'SwitchTo1']);
});

describe('the attacks that a Pokémon can learn', () => {
	const pikachu = { type1: 'Electric', cover: 'Water' };
	test('one type has six, and two types have one more', () => {
		expect(poolOf(pikachu)).toEqual(['Quick', 'Primary', 'Heavy', 'Cover', 'Slow', 'Heal']);
		expect(poolOf({ ...pikachu, type2: 'Steel' }).slice(0, 3)).toEqual(['Quick', 'Primary', 'Secondary']);
	});
	test('the names say the type', () => expect(poolOf({ ...pikachu, type2: 'Steel' }).map((one) => attackOf(one, { ...pikachu, type2: 'Steel' })[0])).toEqual(['Quick', 'Electric', 'Steel', 'Heavy Electric', 'Water', 'Slowing Electric', 'Rest']));
});

test.each([
	['Pending', '', ''],
	['Active', '', ''],
	['Declined', 'No battle with Bo this time', ''],
	['Expired', 'Bo did not answer in time', ''],
	['NoTeam', 'Bo has no Pokémon yet, so there is no battle', 'Ann wants to fight with you. Catch a Pokémon first']
] as const)('the end of a question for a battle: %s', (state, asker, asked) => {
	const battle = { ...before, state };
	expect([newsOf(battle, 'Ann'), newsOf(battle, 'Bo')]).toEqual([asker, asked]);
});
