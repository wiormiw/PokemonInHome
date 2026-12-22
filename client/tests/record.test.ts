import { describe, expect, it } from 'vitest';
import type { BattleRecord, FinishedBattle, TrainerRecord } from '#lib/api.ts';
import { lastTeam, statsOf } from '#lib/record.ts';

const record: TrainerRecord = { since: '2026-12-22T10:00:00Z', caught: 1240, shinies: 2, legends: 1, trades: 3 };
const battles = (more: Partial<BattleRecord> = {}): BattleRecord => ({ won: 0, lost: 0, drawn: 0, open: [], finished: [], lastTeam: [], ...more });

describe('the trainer card', () => {
	it('counts what the trainer did', () => {
		expect(statsOf(record, battles({ won: 2, lost: 1 }), 57, 386, 4).map(({ name, value }) => `${name}: ${value}`)).toEqual([
			'Pokémon caught: 1,240', 'Pokédex: 57 of 386', 'Shiny ones: 2', 'Legends: 1', 'Battles won: 2 of 3', 'Win rate: 67%', 'Trades: 3', 'Friends: 4'
		]);
	});
	it('has no win rate before the first battle', () => expect(statsOf(record, battles(), 0, 386, 0).find((one) => one.name === 'Win rate')!.value).toBe('None yet'));
	it('shows my side of the last battle', () => {
		const member = (speciesId: number) => ({ speciesId, isShiny: false, hasFainted: false });
		const last = { challenger: 'Mika', opponent: 'Me', challengerTeam: [member(1)], opponentTeam: [member(25)] } as FinishedBattle;
		expect(lastTeam(battles({ finished: [last] }), 'Me').map((one) => one.speciesId)).toEqual([25]);
		expect(lastTeam(battles({ finished: [last] }), 'Mika').map((one) => one.speciesId)).toEqual([1]);
		expect(lastTeam(battles(), 'Me')).toEqual([]);
	});
});
