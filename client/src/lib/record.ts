import type { BattleRecord, TeamMember, TrainerRecord } from './api.ts';

/** The lines of the trainer card, two in a row. */
export function statsOf(record: TrainerRecord, { won, lost, drawn }: BattleRecord, kinds: number, all: number, friends: number) {
	const fights = won + lost + drawn;
	const number = (value: number) => value.toLocaleString('en');
	return [
		{ name: 'Pokémon caught', value: number(record.caught) },
		{ name: 'Pokédex', value: `${kinds} of ${all}` },
		{ name: 'Shiny ones', value: number(record.shinies) },
		{ name: 'Legends', value: number(record.legends) },
		{ name: 'Battles won', value: `${number(won)} of ${number(fights)}` },
		{ name: 'Win rate', value: fights ? `${Math.round((won / fights) * 100)}%` : 'None yet' },
		{ name: 'Trades', value: number(record.trades) },
		{ name: 'Friends', value: number(friends) }
	];
}

/** My side of the last battle. */
export const lastTeam = ({ finished: [last] }: BattleRecord, me: string): TeamMember[] => (!last ? [] : last.challenger === me ? last.challengerTeam : last.opponentTeam);
