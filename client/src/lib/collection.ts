import { api, ApiError, type Owned, type Species } from './api.ts';
import type { Region } from './game/land.ts';

export const PAGE = 24;

/** The next Pokémon of the box, after the ones that are here. The pages move when one comes or goes, so the same one can come twice. */
export async function moreOf(here: Owned[], forBattle = false) {
	const { items, totalCount } = await api<{ items: Owned[]; totalCount: number }>(`/pokemon?page=${Math.floor(here.length / PAGE) + 1}&pageSize=${PAGE}${forBattle ? '&forBattle=true' : ''}`);
	const known = new Set(here.map((one) => one.id));
	return { items: [...here, ...items.filter((one) => !known.has(one.id))], total: totalCount };
}

/** For ever. One that is not there any more went free before, and only the answer was lost. */
export async function release(id: string) {
	try {
		await api(`/pokemon/${id}`, undefined, 'DELETE');
	} catch (error) {
		if (!(error instanceof ApiError && error.status === 404)) throw error;
	}
}

/** The open region that needs more catches before the next one opens. The same rule as RegionRules.IsDone on the server. */
export const closedBy = (open: Region[], species: Species[], caught: Set<number>) =>
	open.find((region) => {
		const local = species.filter((one) => one.region === region);
		return local.filter((one) => caught.has(one.id)).length * 2 <= local.length;
	});
