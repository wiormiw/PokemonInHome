import { api, ApiError, post, type Encounter, type Owned } from '#lib/api.ts';
import type { Place } from '#lib/game/land.ts';
import { sleep } from '#lib/game/pixels.ts';

/** How long a wild one stays, the same as EncounterRules.Lifetime on the server. */
const LIFETIME = 5 * 60_000;

export type Throw = {
	/** Lost: the throw did not count, and it still stands there. Gone: it walked away before the throw. */
	outcome: 'Missed' | 'Fled' | 'Caught' | 'Lost' | 'Gone';
	pokemonId?: string;
};

const refusedWith = (error: unknown, ...codes: string[]) => error instanceof ApiError && codes.includes(error.code);

/** The one that stands in front of the player now, for example after a reload. */
export async function active(): Promise<Encounter | undefined> {
	try {
		return await api<Encounter>('/encounters/active');
	} catch (error) {
		if (refusedWith(error, 'encounter.none_active')) return undefined;
		throw error;
	}
}

/**
 * Asks the server who is there.
 * `again` is for a second try after a lost answer: somebody can stand there already, and a legend comes only once in an hour.
 * `known` is the last one that the player met, so that one is not new.
 */
export async function look(where: Place | 'Legend', { again = false, known }: { again?: boolean; known?: string } = {}): Promise<Encounter> {
	if (again) {
		const there = await active();
		if (there && there.id !== known) return there;
	}
	for (let tries = 0; ; tries++) {
		try {
			return await (where === 'Legend' ? post<Encounter>('/encounters/legend') : api<Encounter>('/encounters', { place: where }));
		} catch (error) {
			if (tries === 5 || !refusedWith(error, 'encounter.too_soon')) throw error;
			await sleep(800);
		}
	}
}

export async function throwBall(at: Encounter): Promise<Throw> {
	try {
		return await post<Throw>(`/encounters/${at.id}/throws`);
	} catch (error) {
		if (refusedWith(error, 'encounter.expired', 'encounter.not_found')) return { outcome: 'Gone' };
		// The throw can have counted, also when no answer came. So ask, and never throw a second time.
		if (refusedWith(error, 'offline', 'encounter.not_active') || (error instanceof ApiError && error.status >= 500)) return settle(at);
		throw error;
	}
}

/** What happened to a throw without an answer. */
export async function settle(at: Encounter): Promise<Throw> {
	if ((await active())?.id === at.id) return { outcome: 'Lost' };
	const { items } = await api<{ items: Owned[] }>('/pokemon?pageSize=5');
	const began = Date.parse(at.expiresAt) - LIFETIME;
	const mine = items.find((one) => one.speciesId === at.speciesId && one.level === at.level && Date.parse(one.caughtAt) >= began);
	return mine ? { outcome: 'Caught', pokemonId: mine.id } : { outcome: 'Fled' };
}
