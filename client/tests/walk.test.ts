import { describe, expect, it } from 'vitest';
import { type Kind, makeCave, makeLand, REGIONS, type Place } from '#lib/game/land.ts';
import { TILE, Walk } from '#lib/game/walk.ts';

const seconds = (walk: Walk, many: number) => {
	for (let i = 0; i < many * 30; i++) walk.step(1 / 30);
};

describe.each(REGIONS)('%s', (region) => {
	it('has every place, and a way to each of them from home', () => {
		const walk = new Walk(makeLand(region));
		const places = new Set(walk.reach().line.map((i) => walk.land.tiles[i].place));
		expect(places).toEqual(new Set<Place>(['Meadow', 'Forest', 'Shore', 'Sea', 'Mountain', 'Town']));
	});

	it('has a way into the cave and out again', () => {
		for (const land of [makeLand(region), makeCave(region)]) {
			const walk = new Walk(land);
			expect(walk.reach().line.some((i) => land.tiles[i].kind === 'door')).toBe(true);
		}
	});

	it('has a cave mouth that looks at the player, with nothing in front of it', () => {
		const { tiles, cols, mouth } = makeLand(region);
		const [x, y] = mouth!;
		const at = (a: number, b: number) => tiles[(y + b) * cols + x + a];
		for (const a of [-1, 0, 1]) {
			expect([at(a, -3).kind, at(a, -2).kind]).toEqual(['wall', 'door']);
			for (const b of [-1, 0, 1]) expect(at(a, b).solid).toBe(false);
		}
	});

	it('is the same map each time', () => {
		expect(makeLand(region).tiles).toEqual(makeLand(region).tiles);
	});
});

describe('walking', () => {
	it('goes around what is in the way and arrives', () => {
		const walk = new Walk(makeLand('Kanto'));
		const { line } = walk.reach();
		const goal = line[600];
		const [x, y] = walk.middle(goal);
		walk.walkTo(x, y);
		for (let i = 0; i < 3000 && walk.path.length; i++) {
			walk.step(1 / 30);
			expect(walk.land.tiles[walk.tileAt()].solid).toBe(false);
		}
		expect(walk.tileAt()).toBe(goal);
	});

	it('stops at a tree when a key is held', () => {
		const walk = new Walk(makeLand('Kanto'));
		walk.keys.add('left');
		seconds(walk, 60);
		expect(walk.free(walk.me.x, walk.me.y)).toBe(true);
	});

	it('follows a sound until it bumps into it', () => {
		const walk = new Walk(makeLand('Kanto'));
		walk.fill();
		walk.follow();
		let hit;
		for (let i = 0; i < 3000 && !hit; i++) {
			walk.step(1 / 30);
			hit = walk.touching();
		}
		expect(hit).toBeDefined();
	});

	it('steps back out of the reach of a sound', () => {
		const walk = new Walk(makeLand('Kanto'));
		walk.fill();
		const spot = walk.land.spots[0];
		walk.me = { x: spot.x, y: spot.y };
		walk.stepBack(spot);
		expect(walk.touching()).toBeUndefined();
	});

	it('starts at home when the kept spot is not free any more', () => {
		const land = makeLand('Kanto');
		const wall = land.tiles.findIndex((tile) => tile.solid);
		const walk = new Walk(land, [wall % land.cols, Math.floor(wall / land.cols)]);
		expect(walk.tileAt()).toBe(land.start[1] * land.cols + land.start[0]);
	});
});

describe('running, swimming and rowing', () => {
	/** The way in one second with this kind of ground everywhere, so nothing is in the way. */
	const inOneSecond = (kind: Kind, running: boolean) => {
		const land = makeLand('Kanto');
		const place: Place = kind === 'deep' ? 'Sea' : 'Meadow';
		const walk = new Walk({ ...land, tiles: land.tiles.map((tile) => ({ ...tile, kind, place, solid: false })) });
		const { x } = walk.me;
		walk.running = running;
		walk.keys.add('right');
		seconds(walk, 1);
		return { far: walk.me.x - x, move: walk.move };
	};

	it('is faster than walking, on land and on water', () => {
		for (const kind of ['floor', 'shallow', 'deep'] as const) expect(inOneSecond(kind, true).far).toBeGreaterThan(inOneSecond(kind, false).far * 1.3);
	});

	it('is slower in the water without a boat', () => {
		expect(inOneSecond('shallow', false).far).toBeLessThan(inOneSecond('floor', false).far);
	});

	it('moves in the way that fits the ground', () => {
		expect([inOneSecond('floor', false), inOneSecond('floor', true), inOneSecond('shallow', true), inOneSecond('deep', false)].map((one) => one.move)).toEqual(['walk', 'run', 'swim', 'row']);
	});

	it('stands still after the stop, and floats in the water', () => {
		const walk = new Walk(makeLand('Kanto'));
		walk.keys.add('right');
		walk.step(1 / 30);
		walk.stop();
		walk.step(1 / 30);
		expect(walk.move).toBe('stand');
		walk.tile.kind = 'shallow';
		expect(walk.move).toBe('float');
	});
});
