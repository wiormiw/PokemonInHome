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
	private asking = 0;

	constructor(private readonly from: { forBattle?: boolean; trainer?: string } = {}) {}

	more = () => this.read(this.items);

	find(search: string) {
		this.turn++;
		this.search = search;
		return this.read([]);
	}

	/** After news from the server: the new ones come on top, and the others stay on the screen. */
	async renew() {
		// An answer that is on its way is new enough.
		if (this.total === undefined || this.asking) return;
		const [turn, search] = [this.turn, this.search];
		const { items: page, total } = await moreOf([], { ...this.from, search });
		if (turn !== this.turn || this.asking) return;
		const [now, before] = [new Set(page.map((one) => one.id)), new Set(this.items.map((one) => one.id))];
		// Everything above the lowest one that is still on the first page belongs to it, so it is there or it is gone.
		const end = this.items.findLastIndex((one) => now.has(one.id)) + 1;
		const grown = page.filter((one) => !before.has(one.id)).length - this.items.slice(0, end).filter((one) => !now.has(one.id)).length;
		// When the number does not fit, something changed further back. Those come again with the button.
		this.items = grown === total - this.total ? [...page, ...this.items.slice(end)] : page;
		this.total = total;
		if (!search) this.all = total;
	}

	private async read(here: Owned[]) {
		const [turn, search] = [this.turn, this.search];
		this.asking++;
		try {
			const next = await moreOf(here, { ...this.from, search });
			if (turn !== this.turn) return;
			({ items: this.items, total: this.total } = next);
			if (!search) this.all = next.total;
		} finally {
			this.asking--;
		}
	}
}
