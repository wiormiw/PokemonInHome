import type { Attack, Battle, BattleAction, BattleSide, TurnEvent, Types } from './api.ts';

export const sidesOf = ({ challenger, opponent }: Battle, me: string) =>
	challenger.trainer === me ? { mine: challenger, its: opponent } : { mine: opponent, its: challenger };

export const activeOf = (side: BattleSide) => side.team.find((one) => one.slot === side.activeSlot)!;

/** False when a battle ends without a turn: somebody gave up, or the time was over. The answer then still has the turn before. */
export const hasNewTurn = (before: Battle, after: Battle) =>
	(after.turn > before.turn || after.state === 'Finished') && JSON.stringify(after.lastTurn) !== JSON.stringify(before.lastTurn);

/** The battle after one step of a turn, so the screen can show the steps one by one. */
export function apply(battle: Battle, { kind, byChallenger, slot, damage = 0, healed = 0 }: TurnEvent): Battle {
	if (kind === 'Faint') return battle;
	// Only an attack changes the other side.
	const key = byChallenger === (kind !== 'Attack') ? 'challenger' : 'opponent';
	const side = battle[key];
	const team = side.team.map((one) => (one.slot === side.activeSlot ? { ...one, hp: Math.min(one.maxHp, Math.max(0, one.hp - damage + healed)), isSlowed: kind === 'Slowed' || (kind !== 'Switch' && one.isSlowed) } : one));
	return { ...battle, [key]: { ...side, team, activeSlot: kind === 'Switch' ? slot : side.activeSlot } };
}

/** What the player can do now. The same rules as Battle.IsPossible on the server. */
export function movesOf(side: BattleSide): { action: BattleAction; slot?: number }[] {
	const { moves = [], healsLeft, slot } = activeOf(side);
	return [
		...moves.filter((one) => one !== 'Heal' || healsLeft).map((action) => ({ action })),
		...side.team.filter((one) => one.slot !== slot && one.hp > 0).map((one) => ({ action: `SwitchTo${one.slot}` as BattleAction, slot: one.slot }))
	];
}

/** A Pokémon takes this many attacks into a battle. */
export const KNOWN = 3;

/** What a Pokémon can learn. The first three are the ones that it knows from the start. The same list as MoveRules.PoolOf on the server. */
export const poolOf = ({ type2 }: Types): Attack[] => ['Quick', 'Primary', ...(type2 ? ['Secondary' as const] : []), 'Heavy', 'Cover', 'Slow', 'Heal'];

/** The name of an attack, and what it is good for. */
export const attackOf = (attack: Attack, { type1, type2, cover }: Types) =>
	({
		Quick: ['Quick', 'Weak, but goes first'],
		Primary: [type1, 'Strong'],
		Secondary: [type2 ?? '', 'Strong'],
		Heavy: [`Heavy ${type1}`, 'The strongest, often misses'],
		Cover: [cover, 'Good against its enemies'],
		Slow: [`Slowing ${type1}`, 'Weak, the other one gets slow'],
		Heal: ['Rest', 'Heals half, two times']
	})[attack];
