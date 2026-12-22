import type { Battle, BattleAction, BattleSide, TurnEvent } from './api.ts';

export const sidesOf = ({ challenger, opponent }: Battle, me: string) =>
	challenger.trainer === me ? { mine: challenger, its: opponent } : { mine: opponent, its: challenger };

export const activeOf = (side: BattleSide) => side.team.find((one) => one.slot === side.activeSlot)!;

/** False when a battle ends without a turn: somebody gave up, or the time was over. The answer then still has the turn before. */
export const hasNewTurn = (before: Battle, after: Battle) =>
	(after.turn > before.turn || after.state === 'Finished') && JSON.stringify(after.lastTurn) !== JSON.stringify(before.lastTurn);

/** The battle after one step of a turn, so the screen can show the steps one by one. */
export function apply(battle: Battle, { kind, byChallenger, slot, damage }: TurnEvent): Battle {
	if (kind === 'Faint') return battle;
	const key = byChallenger === (kind === 'Switch') ? 'challenger' : 'opponent';
	const side = battle[key];
	const after = kind === 'Switch' ? { ...side, activeSlot: slot } : { ...side, team: side.team.map((one) => (one.slot === side.activeSlot ? { ...one, hp: Math.max(0, one.hp - damage!) } : one)) };
	return { ...battle, [key]: after };
}

/** What the player can do now. The same rules as Battle.IsPossible on the server. */
export function movesOf(side: BattleSide): { action: BattleAction; type?: string; slot?: number }[] {
	const { type1, type2, slot } = activeOf(side);
	return [
		{ action: 'Quick' },
		{ action: 'Primary', type: type1 },
		...(type2 ? [{ action: 'Secondary' as const, type: type2 }] : []),
		...side.team.filter((one) => one.slot !== slot && one.hp > 0).map((one) => ({ action: `SwitchTo${one.slot}` as BattleAction, slot: one.slot }))
	];
}
