import { hash } from './pixels.ts';

// The names are the names of the server.
export const REGIONS = ['Kanto', 'Johto', 'Hoenn'] as const;
export const REGION_WORDS: Record<Region, string> = { Kanto: 'Green hills, and the sea in the east', Johto: 'Old forests and red leaves', Hoenn: 'Warm islands and a lot of water' };
export type Region = (typeof REGIONS)[number];
export type Place = 'Meadow' | 'Forest' | 'Shore' | 'Sea' | 'Mountain' | 'Cave' | 'Town';
export type Kind = 'floor' | 'road' | 'tuft' | 'flower' | 'tree' | 'stone' | 'shallow' | 'deep' | 'reef' | 'wall' | 'door' | 'house';
export type Tile = { place: Place; kind: Kind; solid: boolean };
/** Something that moves. Only the server knows who it is. */
export type Spot = { x: number; y: number; place: Place; seed: number };
export type Land = {
	region: Region;
	dark: boolean;
	cols: number;
	rows: number;
	tiles: Tile[];
	houses: [number, number][];
	spots: Spot[];
	/** How many spots each place has at the same time. */
	many: Partial<Record<Place, number>>;
	start: [number, number];
	/** Where a trainer comes out of the cave. */
	mouth?: [number, number];
	/** The door of a cave to the outside. */
	exit?: [number, number];
};

const HOME: [number, number] = [37, 33];
const MOUTH: [number, number] = [39, 9];

/** The same plan for each region, seen from another side and with another coast. */
const TURN: Record<Region, (x: number, y: number) => [number, number]> = {
	Kanto: (x, y) => [x, y],
	Johto: (x, y) => [95 - x, y],
	Hoenn: (x, y) => [x, 63 - y]
};

export function makeLand(region: Region): Land {
	const [cols, rows] = [96, 64];
	const seed = REGIONS.indexOf(region) * 31;
	const turn = TURN[region];
	const warm = region === 'Hoenn';
	const wave = (x: number, y: number) => Math.sin(x * 0.31 + y * 0.17) * 1.6 + Math.sin(y * 0.43 - x * 0.11) * 1.4 + Math.sin(x * 0.9 + y * 0.7) * 0.5;
	const tiles: Tile[] = [];
	// The mouth looks at the player on each map. In Hoenn the mountain is in the south, and there it stands beside the road.
	const [mx, my] = warm ? [45, 54] : turn(...MOUTH);

	for (let y = 0; y < rows; y++) {
		for (let x = 0; x < cols; x++) {
			const [u, v] = turn(x, y);
			const n = wave(u + seed, v);
			const luck = hash(x + seed, y);
			let place: Place = 'Meadow';
			if (u + n > (warm ? 50 : 54)) place = 'Shore';
			else if (u + n < 21) place = 'Forest';
			else if (v + n < 19) place = 'Mountain';
			else if (v + n * 0.6 > 47) place = 'Town';

			const rock = Math.hypot((x - mx) * 0.62, y - my + 2) < 4.4 && y <= my;
			const down = Math.abs(u - 37 - Math.round(Math.sin(v * 0.22) * 2)) < 1.2 && v > 8 && v < 56;
			const across = Math.abs(v - 33 - Math.round(Math.sin(u * 0.2) * 2)) < 1.2 && u > 8 && u < 56 && place !== 'Shore';
			const wet = warm ? 53 : 58;
			let kind: Kind = 'floor';

			if (rock) {
				place = 'Mountain';
				kind = y === my && Math.abs(x - mx) < 2 ? 'door' : 'wall';
			} else if (place === 'Shore') {
				if (u + n > wet + 6 || u > 74) {
					place = 'Sea';
					kind = luck > 0.985 ? 'reef' : 'deep';
				} else if (u + n > wet) kind = 'shallow';
				else if (luck > 0.97) kind = 'stone';
			} else if (down || across) kind = 'road';
			else if (place === 'Forest') kind = luck > 0.76 ? 'tree' : luck < 0.3 ? 'tuft' : 'floor';
			else if (place === 'Mountain') kind = luck > 0.9 ? 'stone' : 'floor';
			else if (place === 'Meadow') {
				if (Math.sin(u * 0.55 + 1) + Math.sin(v * 0.6 + u * 0.15) > 0.55) kind = 'tuft';
				else kind = luck > 0.97 ? 'tree' : luck < 0.06 ? 'flower' : 'floor';
			} else kind = luck > 0.95 ? 'tree' : luck < 0.1 ? 'flower' : 'floor';

			if (place !== 'Shore' && place !== 'Sea' && (u < 2 || v < 2 || v > rows - 3)) kind = place === 'Mountain' ? 'stone' : 'tree';
			const edge = place === 'Sea' && (u > 94 || v < 1 || v > 62);
			tiles.push({ place, kind, solid: edge || ['tree', 'stone', 'reef', 'wall'].includes(kind) });
		}
	}

	const houses = ([[28, 51], [35, 55], [42, 51], [31, 58], [44, 58]] as const).map(
		([x, y]): [number, number] => (region === 'Johto' ? [92 - x, y] : warm ? [x, 61 - y] : [x, y])
	);
	for (const [hx, hy] of houses)
		for (let y = -1; y < 4; y++)
			for (let x = -1; x < 5; x++) {
				const body = x >= 0 && x < 4 && y >= 0 && y < 3;
				tiles[(hy + y) * cols + hx + x] = { place: 'Town', kind: body ? 'house' : 'road', solid: body };
			}

	// A trodden place before the mouth, without stones.
	for (let y = 1; y < 4; y++) for (let x = -2; x < 3; x++) tiles[(my + y) * cols + mx + x] = { place: 'Mountain', kind: Math.abs(x) + y < 5 ? 'road' : 'floor', solid: false };

	const start = turn(...HOME);
	for (let y = -1; y < 2; y++)
		for (let x = -1; x < 2; x++) Object.assign(tiles[(start[1] + y) * cols + start[0] + x], { solid: false, kind: 'road' });

	return {
		region, dark: false, cols, rows, tiles, houses, spots: [], start,
		many: { Meadow: 8, Forest: 8, Shore: 8, Sea: 10, Mountain: 8, Town: 8 },
		mouth: [mx, my + 2]
	};
}

export function makeCave(region: Region): Land {
	const [cols, rows] = [48, 44];
	const seed = REGIONS.indexOf(region) * 3 + 1;
	const tiles: Tile[] = [];
	for (let y = 0; y < rows; y++)
		for (let x = 0; x < cols; x++) {
			const n = Math.sin(x * 0.55 + seed) + Math.sin(y * 0.6 + seed * 2) + Math.sin((x - y) * 0.33);
			const way = (Math.abs(x - 24 - Math.sin(y * 0.3) * 5) < 1.8 && y > 4) || Math.hypot(x - 24, y - 39) < 4;
			const edge = x < 2 || y < 2 || x > cols - 3 || y > rows - 3;
			const door = y >= rows - 2 && Math.abs(x - 24) < 3;
			const open = door || (!edge && (way || n < 0.75));
			const stone = open && !way && !door && hash(x + seed, y) > 0.94;
			tiles.push({ place: 'Cave', kind: door ? 'door' : !open ? 'wall' : stone ? 'stone' : 'floor', solid: !open || stone });
		}
	return { region, dark: true, cols, rows, tiles, houses: [], spots: [], many: { Cave: 9 }, start: [24, 39], exit: [24, rows - 2] };
}
