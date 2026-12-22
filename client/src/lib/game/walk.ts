import type { Kind, Land, Place, Spot } from './land.ts';
import { pick } from './pixels.ts';
import type { Move } from './tailor.ts';

export const TILE = 16;
export type Way = 'up' | 'down' | 'left' | 'right';
type Point = [number, number];

/** The kinds of ground where something can hide. */
const HIDES: Record<Place, Kind[]> = {
	Meadow: ['tuft'], Forest: ['tuft', 'floor'], Shore: ['shallow'], Sea: ['deep'], Mountain: ['floor'], Cave: ['floor'], Town: ['floor', 'flower']
};
const NEIGHBORS: Point[] = [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]];

/** Pixels in a second, first without running, and the pixels in one round of the legs or the arms. */
const PACE = { walk: [68, 34], run: [116, 50], swim: [46, 34], fastSwim: [70, 38], row: [84, 62], fastRow: [122, 74] } as const;

/** The words for a direction: "north", "southeast". */
export function compass(dx: number, dy: number): string {
	const across = Math.abs(dx) > Math.abs(dy) * 0.5 ? (dx < 0 ? 'west' : 'east') : '';
	return (Math.abs(dy) > Math.abs(dx) * 0.5 ? (dy < 0 ? 'north' : 'south') : '') + across;
}

/** One trainer on one map: where they are, where they go, and what is near. It draws nothing. */
export class Walk {
	me = { x: 0, y: 0 };
	path: Point[] = [];
	keys = new Set<Way>();
	facing: Way = 'down';
	/** Rounds of the legs or the arms since the last stop. 0 when the trainer stands. */
	stride = 0;
	running = false;

	constructor(
		readonly land: Land,
		at: Point = land.start
	) {
		const tile = land.tiles[at[1] * land.cols + at[0]];
		// A kept spot can be a tree or a door after a new version of the map.
		const [x, y] = tile && !tile.solid && tile.kind !== 'door' ? at : land.start;
		this.me = { x: (x + 0.5) * TILE, y: (y + 0.5) * TILE };
	}

	get tile() {
		return this.land.tiles[this.tileAt()];
	}

	get move(): Move {
		const { kind } = this.tile;
		if (kind === 'deep') return 'row';
		if (kind === 'shallow') return this.stride ? 'swim' : 'float';
		return this.stride ? (this.running ? 'run' : 'walk') : 'stand';
	}

	tileAt(x = this.me.x, y = this.me.y) {
		return Math.floor(y / TILE) * this.land.cols + Math.floor(x / TILE);
	}

	middle(i: number): Point {
		return [((i % this.land.cols) + 0.5) * TILE, (Math.floor(i / this.land.cols) + 0.5) * TILE];
	}

	free(x: number, y: number) {
		return [[-4, -3], [4, -3], [-4, 1], [4, 1]].every(([a, b]) => this.open(Math.floor((x + a) / TILE), Math.floor((y + b) / TILE)));
	}

	private open(x: number, y: number) {
		const { cols, rows, tiles } = this.land;
		return x >= 0 && x < cols && y >= 0 && y < rows && !tiles[y * cols + x].solid;
	}

	/** All tiles that can be reached, nearest first. So nobody gets stuck behind a tree. */
	reach() {
		const { cols } = this.land;
		const from = this.tileAt();
		const came = new Map([[from, -1]]);
		const line = [from];
		for (const i of line) {
			const [x, y] = [i % cols, Math.floor(i / cols)];
			for (const [a, b] of NEIGHBORS) {
				const n = (y + b) * cols + x + a;
				if (!this.open(x + a, y + b) || came.has(n)) continue;
				// Not through the gap between two corners.
				if (a && b && !(this.open(x + a, y) && this.open(x, y + b))) continue;
				came.set(n, i);
				line.push(n);
			}
		}
		return { came, line };
	}

	/** The way to a tile, from `reach`. */
	way(goal: number, { came, line } = this.reach()): Point[] {
		const way: Point[] = [];
		for (let i = goal; i !== line[0]; i = came.get(i)!) way.unshift(this.middle(i));
		return way;
	}

	/** Goes to the free tile that is nearest to this point. */
	walkTo(x: number, y: number) {
		const all = this.reach();
		const far = (i: number) => Math.hypot(this.middle(i)[0] - x, this.middle(i)[1] - y);
		this.path = this.way(all.line.reduce((best, i) => (far(i) < far(best) ? i : best)), all);
	}

	/** Goes to the nearest sound, first in this place. */
	follow() {
		const { line } = this.reach();
		const steps = new Map(line.map((i, n) => [i, n]));
		const here = this.tile.place;
		const [near] = this.land.spots
			.filter((spot) => steps.has(this.tileAt(spot.x, spot.y)))
			.toSorted((a, b) => +(b.place === here) - +(a.place === here) || steps.get(this.tileAt(a.x, a.y))! - steps.get(this.tileAt(b.x, b.y))!);
		if (near) this.walkTo(near.x, near.y);
	}

	nearest(): Spot | undefined {
		const here = this.tile.place;
		const far = (spot: Spot) => Math.hypot(spot.x - this.me.x, spot.y - this.me.y);
		return this.land.spots.toSorted((a, b) => +(b.place === here) - +(a.place === here) || far(a) - far(b))[0];
	}

	touching() {
		return this.land.spots.find((spot) => Math.hypot(spot.x - this.me.x, spot.y - this.me.y) < 11);
	}

	stop() {
		this.path = [];
		this.keys.clear();
	}

	step(dt: number) {
		const { me, keys } = this;
		const { kind } = this.tile;
		const [speed, round] = PACE[kind === 'deep' ? (this.running ? 'fastRow' : 'row') : kind === 'shallow' ? (this.running ? 'fastSwim' : 'swim') : this.running ? 'run' : 'walk'];
		const pace = speed * dt;
		let [dx, dy] = [0, 0];
		const steered = keys.size > 0;
		if (steered) {
			this.path = [];
			dx = +keys.has('right') - +keys.has('left');
			dy = +keys.has('down') - +keys.has('up');
			const n = Math.hypot(dx, dy) || 1;
			dx *= pace / n;
			dy *= pace / n;
		} else if (this.path.length) {
			[dx, dy] = [this.path[0][0] - me.x, this.path[0][1] - me.y];
			const far = Math.hypot(dx, dy);
			if (far <= pace) this.path.shift();
			else {
				dx *= pace / far;
				dy *= pace / far;
			}
		}
		if (!dx && !dy) {
			this.stride = 0;
			return;
		}
		this.stride += pace / round;
		this.facing = Math.abs(dx) > Math.abs(dy) ? (dx > 0 ? 'right' : 'left') : dy > 0 ? 'down' : 'up';
		if (!steered || this.free(me.x + dx, me.y)) me.x += dx;
		if (!steered || this.free(me.x, me.y + dy)) me.y += dy;
	}

	/** Out of the reach of a sound, so the player does not bump into it again at once. */
	stepBack(spot: Spot) {
		const from = Math.atan2(this.me.y - spot.y, this.me.x - spot.x);
		for (let r = 26; r > 12; r -= 2)
			for (let a = 0; a < 12; a++) {
				const turn = from + (a % 2 ? 1 : -1) * a * 0.26;
				const [x, y] = [spot.x + Math.cos(turn) * r, spot.y + Math.sin(turn) * r];
				if (!this.free(x, y)) continue;
				this.me = { x, y };
				return;
			}
	}

	/** One more sound in this place, not next to the player and not next to another one. */
	grow(place: Place, { line } = this.reach()) {
		const { tiles, spots, cols } = this.land;
		const good = line
			.filter((i) => tiles[i].place === place && HIDES[place].includes(tiles[i].kind))
			.map((i) => ({ x: ((i % cols) + 0.5) * TILE, y: (Math.floor(i / cols) + 0.6) * TILE }))
			.filter((one) => Math.hypot(one.x - this.me.x, one.y - this.me.y) > 70 && spots.every((spot) => Math.hypot(spot.x - one.x, spot.y - one.y) > 56));
		if (good.length) spots.push({ ...pick(good), place, seed: Math.random() * 9 });
	}

	/** Puts back all sounds that are missing. */
	fill() {
		const all = this.reach();
		for (const [place, many] of Object.entries(this.land.many) as [Place, number][])
			for (let i = this.land.spots.filter((spot) => spot.place === place).length; i < many; i++) this.grow(place, all);
	}
}
