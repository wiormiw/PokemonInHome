import type { Land, Region } from './land.ts';
import { lit, type Time } from './light.ts';
import { crown, DITHER, house, LUCK, pine, quickNoise, type Ramp, ramp, rock, shadow, trunk } from './nature.ts';
import { dot, hash, type Ink, mix, pen, sheet } from './pixels.ts';
import { TILE } from './walk.ts';

const BASE: Record<string, string> = { Meadow: '#74b653', Forest: '#4d8b46', Shore: '#e4d199', Mountain: '#b29c76', Cave: '#565064', Town: '#8cc46a', Sea: '#3f8fc0', road: '#dcc89c', shallow: '#72c6da', deep: '#3f8fc0', reef: '#3f8fc0', door: '#0b0a12' };
const LOOK: Record<Region, Record<string, string>> = {
	Kanto: {},
	Johto: { Meadow: '#9ab04c', Forest: '#8a7a3c', Town: '#a9b45a' },
	Hoenn: { Meadow: '#5fbc63', Forest: '#3a9058', Shore: '#f0dfb0', Town: '#77cc74', shallow: '#74d6d6', deep: '#2f93b8', Mountain: '#b98d6c' }
};
const LEAF: Record<Region, [string, string]> = { Kanto: ['#2e6b3c', '#4a9147'], Johto: ['#a8542f', '#cf8a3a'], Hoenn: ['#1f7a55', '#3fae62'] };

export const deepColor = (region: Region) => LOOK[region].deep ?? BASE.deep;

/** How high each ground lies. The higher one gets an edge, and its shadow falls on the lower one. */
const HIGH: Record<string, number> = { deep: 0, reef: 0, shallow: 1, Shore: 2, road: 3, Mountain: 3, Cave: 3, Meadow: 4, Forest: 4, Town: 4, wall: 5, door: 5 };
const FLAT = ['deep', 'reef', 'shallow', 'road', 'wall', 'door'];

/** The whole map as two pictures: the ground, and the tops of trees and roofs that cover the trainer. */
export function paintGround(land: Land, time: Time) {
	const { cols, rows, tiles, region } = land;
	const color: Record<string, string> = { ...BASE, ...LOOK[region], wall: land.dark ? '#565064' : '#94816a' };
	const [ground, tops] = [sheet(cols * TILE, rows * TILE), sheet(cols * TILE, rows * TILE)];
	const light = (hex: string) => (land.dark ? mix(hex, '#0b0a12', 0.1) : lit(hex, time));
	const inLight = (one: string) => ramp(one).map(light) as Ramp;

	// A soft shadow on the ground, or sand looks dirty.
	const floor = (name: string) => (name === 'wall' ? inLight(color[name]) : inLight(color[name]).with(1, light(mix(color[name], '#5a5a3a', 0.13))).with(3, light(mix(color[name], '#fff3a8', 0.13)))) as Ramp;
	paintFloor(ground, land, floor, light('#f2fdff'));

	const leaves = LEAF[region];
	const once = <T>(make: (kind: number) => T, many: number) => Array.from({ length: many }, (_, i) => make(i));
	const round = once((i) => crown(i, inLight([leaves[0], leaves[1], mix(leaves[0], leaves[1], 0.5)][i % 3])), 6);
	const pines = once((i) => pine(i, inLight(mix(leaves[0], '#123a3a', region === 'Johto' ? 0 : 0.25))), 3);
	const wood = inLight('#8a5f3e');
	const grass = (['Meadow', 'Forest', 'Town'] as const).map((place) => once((i) => tuft(i, inLight(mix(color[place], '#1d6b3a', 0.32))), 4));
	const rocks = Object.fromEntries((['Shore', 'Mountain', 'Cave', 'Sea'] as const).map((place) => [place, once((i) => rock(i, inLight({ Shore: '#b3ab9b', Mountain: '#9b8a74', Cave: '#837b94', Sea: '#8f9a9f' }[place])), 3)]));

	for (let y = 0; y < rows; y++)
		for (let x = 0; x < cols; x++) {
			const { place, kind } = tiles[y * cols + x];
			const [X, Y] = [x * TILE, y * TILE];
			const luck = hash(x * 7, y * 13);
			const pickOne = <T>(list: T[]) => list[Math.floor(luck * list.length)];
			if (kind === 'tuft') ground.drawImage(pickOne(grass[place === 'Forest' ? 1 : 0]), X - 1, Y - 4);
			else if (kind === 'flower') flowers(ground, X, Y, luck, light, inLight(mix(color[place], '#1d6b3a', 0.32)));
			else if (kind === 'stone' || kind === 'reef') {
				shadow(ground, X + 9, Y + 13, 8, 3);
				ground.drawImage(pickOne(rocks[kind === 'reef' ? 'Sea' : place] ?? rocks.Mountain), X - 1, Y - 1);
			} else if (kind === 'tree') {
				const isPine = place === 'Forest' ? luck > 0.62 : place === 'Mountain';
				shadow(ground, X + 10, Y + 14, 11, 4);
				trunk(ground, X + 8, Y + 14, isPine ? 2 : 3, wood);
				tops.drawImage(isPine ? pickOne(pines) : pickOne(round), X + 8 - 16, Y + (isPine ? -26 : -20));
			}
		}
	land.houses.forEach(([x, y], i) => house(ground, tops, x * TILE, y * TILE, ['#c05a45', '#4a7f9e', '#7b9150'][i % 3], light, time));
	if (land.mouth) mouth(ground, (land.mouth[0] + 0.5) * TILE, (land.mouth[1] - 1) * TILE, inLight('#a8957c'), light);
	return { ground: ground.canvas, tops: tops.canvas };
}

/** The way into the cave: an arch of stones, twice as high as a trainer, and the dark behind it. */
function mouth(c: Ink, X: number, Y: number, stone: Ramp, light: (hex: string) => string) {
	const [wide, tall] = [25, 58];
	const half = (y: number, more: number) => (y < 32 ? wide + more : Math.round((wide + more) * Math.sqrt(Math.max(0, 1 - ((y - 32) / (tall + more - 32)) ** 2))));
	for (let y = 0; y < tall + 9; y++) {
		const [out, inner] = [half(y, 9), y < tall ? half(y, 0) : 0];
		for (let x = -out; x < out; x++) {
			const px = X + x;
			const py = Y - y - 1;
			if (Math.abs(x + 0.5) < inner) {
				// The ground still has light at the front, and the walls end in the dark.
				const deep = Math.min(1, y / 20 + (DITHER[(py & 3) * 4 + (px & 3)] + 0.5) * 0.16);
				dot(c, light(mix('#5a4d42', '#0b0a12', Math.max(deep, 0.35 + (Math.abs(x) > inner - 4 ? 0.3 : 0)))), px, py);
				continue;
			}
			// Around the arch the stones follow the curve, and at the sides they lie on each other.
			const along = y < 32 ? y : 32 + Math.atan2(y - 32, Math.abs(x)) * 30;
			const [row, at] = [Math.floor(along / 9), along % 9];
			const rim = Math.abs(x + 0.5) > out - 1.5 || Math.abs(x + 0.5) < inner + 1.5;
			dot(c, stone[rim || at < 1 ? 0 : at > 7 ? 4 : hash(row, x > 0 ? 3 : 8) > 0.5 ? 3 : 2], px, py);
		}
	}
	// A post for a torch on each side. The flames are on the map view, because they move.
	for (const side of [-1, 1]) {
		dot(c, stone[0], X + side * 41 - 2, Y - 25, 4, 25);
		dot(c, light('#8a6242'), X + side * 41 - 1, Y - 24, 2, 23);
		dot(c, stone[0], X + side * 41 - 4, Y - 29, 8, 5);
	}
}

/** Each pixel looks a little beside itself for its tile, so the edges are not squares. */
function paintFloor(c: Ink, land: Land, rampOf: (name: string) => Ramp, foam: string) {
	const { cols, rows, tiles } = land;
	const W = cols * TILE;
	const H = rows * TILE;
	const noise = quickNoise();
	const names = Object.keys(HIGH);
	const nameOf = (i: number) => {
		const { kind, place } = tiles[i];
		return FLAT.includes(kind) ? kind : place === 'Sea' ? 'deep' : place;
	};
	const of = tiles.map((_, i) => names.indexOf(nameOf(i)));
	const high = names.map((name) => HIGH[name]);
	const bytes = (hex: string) => (0xff << 24) | (parseInt(hex.slice(5, 7), 16) << 16) | (parseInt(hex.slice(3, 5), 16) << 8) | parseInt(hex.slice(1, 3), 16);
	const used = new Set(of);
	const inks = names.map((name, i) => (used.has(i) ? rampOf(name).map(bytes) : []));
	const white = bytes(foam);
	const sunny = ['#c9b98a', '#dfd09c'].map(bytes);
	const [WALL, DOOR, SHALLOW, DEEP, SHORE, ROAD] = ['wall', 'door', 'shallow', 'deep', 'Shore', 'road'].map((name) => names.indexOf(name));

	// Only a tile beside another ground can have an edge. All others skip the search, which is most of the map.
	const plain = of.map((one, i) => {
		const [x, y] = [i % cols, Math.floor(i / cols)];
		for (let b = Math.max(0, y - 1); b <= Math.min(rows - 1, y + 1); b++) for (let a = Math.max(0, x - 1); a <= Math.min(cols - 1, x + 1); a++) if (of[b * cols + a] !== one) return false;
		return true;
	});
	const map = new Uint8Array(W * H);
	for (let y = 0; y < H; y++)
		for (let x = 0; x < W; x++) {
			const tile = (y >> 4) * cols + (x >> 4);
			const own = of[tile];
			if (plain[tile] || own === WALL || own === DOOR) {
				map[y * W + x] = own;
				continue;
			}
			const a = Math.max(0, Math.min(W - 1, Math.round(x + (noise(x / 8, y / 8) - 0.5) * 13)));
			const b = Math.max(0, Math.min(H - 1, Math.round(y + (noise(x / 8 + 31, y / 8 + 17) - 0.5) * 13)));
			const near = of[(b >> 4) * cols + (a >> 4)];
			map[y * W + x] = near === WALL || near === DOOR ? own : near;
		}

	const picture = new ImageData(W, H);
	const out = new Uint32Array(picture.data.buffer);
	const at = (x: number, y: number) => map[Math.max(0, Math.min(H - 1, y)) * W + Math.max(0, Math.min(W - 1, x))];
	for (let y = 0; y < H; y++)
		for (let x = 0; x < W; x++) {
			const m = map[y * W + x];
			const edge = !plain[(y >> 4) * cols + (x >> 4)];
			const ink = inks[m];
			const h = high[m];
			const grain = DITHER[(y & 3) * 4 + (x & 3)];
			if (m === DOOR) {
				// Inside the cave the way out lies in the sun.
				out[y * W + x] = land.dark ? sunny[hash(x, y) > 0.9 ? 1 : 0] : 0xff120a0b;
				continue;
			}
			if (m === WALL) {
				// The rock is a pile of blocks: in the front one sees their faces, and above only the dark top.
				const wallAt = (dx: number, dy: number) => of[Math.max(0, Math.min(rows - 1, (y >> 4) + dy)) * cols + Math.max(0, Math.min(cols - 1, (x >> 4) + dx))] === WALL;
				const row = y + Math.round(noise(x / 9, 3) * 4);
				const layer = Math.floor(row / 8);
				const wide = x + Math.floor(LUCK[layer & 4095] * 11) + Math.round(noise(3, y / 5) * 3);
				const [inX, inY] = [wide % 13, row % 8];
				const front = !wallAt(0, 1);
				const rim = (!wallAt(0, -1) && (y & 15) < 2) || (!wallAt(-1, 0) && (x & 15) < 2);
				const low = (front && (y & 15) > 13) || (!wallAt(1, 0) && (x & 15) > 13);
				const own = LUCK[(Math.floor(wide / 13) * 17 + layer * 57) & 4095];
				let tone = inY === 7 || inX === 12 ? 0 : inY < 2 && inX < 10 ? 3 : inX < 2 ? 3 : inY > 5 || inX > 9 ? 1 : own > 0.6 ? 2 : own > 0.25 ? 2 : 1;
				if (!front) tone = Math.max(0, tone - 1);
				if (rim) tone = 4;
				if (low) tone = 0;
				out[y * W + x] = ink[tone];
				continue;
			}
			const soft = noise(x / 26, y / 26) * 0.65 + noise(x / 6 + 9, y / 6) * 0.35 + grain * 0.16;
			let tone = soft < 0.38 ? 1 : soft > 0.64 ? 3 : 2;
			if (m === SHALLOW || m === DEEP) {
				let far = 0;
				for (let d = 1; edge && !far && d < 6; d++) if (high[at(x, y - d)] > h || high[at(x, y + d)] > h || high[at(x - d, y)] > h || high[at(x + d, y)] > h) far = d;
				if (far && m === SHALLOW) {
					out[y * W + x] = far < 3 ? white : ink[far === 3 ? 4 : 3];
					continue;
				}
				tone = far ? (far < 4 ? 4 : 3) : tone === 3 ? 2 : tone;
			} else {
				const speck = LUCK[(x * 31 + y * 57 + ((x * y) >> 3)) & 4095];
				if (m === SHORE && (y + Math.round(Math.sin(x * 0.17) * 2)) % 9 === 0 && noise(x / 12, y / 12) > 0.55) tone = 1;
				else if (m === ROAD ? speck > 0.985 : speck > 0.992) tone = 4;
				else if (speck < 0.012) tone = 1;
				if (edge) {
					if (high[at(x, y + 1)] < h || high[at(x - 1, y)] < h || high[at(x + 1, y)] < h) tone = 0;
					else if (high[at(x, y - 1)] < h || high[at(x, y + 3)] < h) tone = 4;
					if (high[at(x, y - 1)] > h || high[at(x, y - 2)] > h) tone = 0;
					else if (high[at(x, y - 4)] > h || high[at(x - 2, y)] > h) tone = 1;
				}
			}
			out[y * W + x] = ink[tone];
		}
	c.putImageData(picture, 0, 0);
}

/** High grass: three rows of leaves, the front one last. */
function tuft(i: number, inks: Ramp) {
	const c = sheet(18, 20);
	for (const [row, base] of [9, 14, 19].entries())
		for (let k = 0; k < 4; k++) {
			const x = 1 + k * 4 + (row % 2) * 2 + Math.round(hash(k + i * 5, row) * 1.4);
			const tall = 6 + Math.floor(hash(k + i * 3, row + 7) * 3);
			dot(c, inks[0], x, base - tall + 2, 3, tall - 1);
			dot(c, inks[1], x - 1, base - 3, 5, 3);
			dot(c, inks[2], x, base - tall + 3, 2, tall - 3);
			dot(c, inks[3], x, base - tall + 1, 1, tall - 2);
			dot(c, inks[2], x + 2, base - tall + 3, 1, 2);
			dot(c, inks[4], x, base - tall + 1);
		}
	return c.canvas;
}

function flowers(c: Ink, X: number, Y: number, luck: number, light: (hex: string) => string, leaf: Ramp) {
	const petals = ramp(['#f3efe6', '#ffd23f', '#f08a7a', '#a98be0'][Math.floor(luck * 40) % 4]).map(light);
	for (const [a, b] of [[4, 6], [11, 11], [12, 3]].slice(0, luck > 0.05 ? 3 : 2)) {
		dot(c, leaf[0], X + a, Y + b + 1, 1, 4);
		dot(c, leaf[1], X + a - 2, Y + b + 3, 2);
		dot(c, leaf[3], X + a + 1, Y + b + 2, 2);
		dot(c, petals[0], X + a - 2, Y + b - 1, 5, 3);
		dot(c, petals[0], X + a - 1, Y + b - 2, 3, 5);
		dot(c, petals[2], X + a - 1, Y + b - 1, 3, 3);
		dot(c, petals[4], X + a - 1, Y + b - 1, 2, 1);
		dot(c, light('#d98b1f'), X + a, Y + b);
	}
}

/** A piece of meadow that repeats, for the garden of the box. */
export function lawn(region: Region, time: Time) {
	const canvas = Object.assign(document.createElement('canvas'), { width: 64, height: 64 });
	const c = pen(canvas);
	const base = LOOK[region].Meadow ?? BASE.Meadow;
	dot(c, lit(base, time), 0, 0, 64, 64);
	for (let i = 0; i < 46; i++) {
		const [x, y] = [Math.floor(hash(i, 3) * 62), 4 + Math.floor(hash(i, 8) * 58)];
		const blade = lit(mix(base, i % 3 ? '#123d1e' : '#ffffff', 0.2), time);
		dot(c, blade, x, y - 2, 1, 3);
		dot(c, blade, x + 2, y - 1, 1, 2);
	}
	for (const [x, y, petal] of [[12, 20, '#ffffff'], [47, 9, '#ffd23f'], [33, 51, '#f08a7a']] as const) {
		dot(c, lit(petal, time), x - 1, y, 3, 1);
		dot(c, lit(petal, time), x, y - 1, 1, 3);
	}
	return canvas.toDataURL();
}
