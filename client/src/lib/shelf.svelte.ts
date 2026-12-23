import type { Owned } from './api.ts';
import { moreOf } from './collection.ts';

/** A box on the screen: page after page, and only the ones that somebody looks for. */
export class Shelf {
	items = $state.raw<Owned[]>([]);
	/** How many there are with these words. Nothing before the first answer. */
	total = $state<number>();
	/** How many live there in all. */
	all = $state<number>();
	search = $state('');
	/** Goes up with each search, so a late answer does not win over a newer one. */
	private turn = 0;

	constructor(private readonly from: { forBattle?: boolean; trainer?: string } = {}) {}

	more = () => this.read(this.items);

	find(search: string) {
		this.turn++;
		this.search = search;
		return this.read([]);
	}

	private async read(here: Owned[]) {
		const [turn, search] = [this.turn, this.search];
		const next = await moreOf(here, { ...this.from, search });
		if (turn !== this.turn) return;
		({ items: this.items, total: this.total } = next);
		if (!search) this.all = next.total;
	}
}
