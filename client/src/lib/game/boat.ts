import { dot, type Ink, sheet } from './pixels.ts';
import type { Facing } from './tailor.ts';

const [W, H] = [70, 62];
/** Half of the length from the side, half of it from the front, half of the width from the side and from the front. */
const [LONG, SHORT, DEEP, WIDE] = [27, 19, 7, 12];
const WOOD = { line: '#4a2c1a', shine: '#f3d29a', rim: '#dba869', plank: '#a5673a', seam: '#7c4a29', shade: '#5f3820', paint: '#c8503c', white: '#f4ead2', bench: '#c98f52' };

/** Along the boat 1 is the bow and -1 the stern. How wide it is there, from 0 to 1. */
const wide = (s: number) => (s > 0 ? Math.sqrt(Math.max(0, 1 - s ** 2.3)) : s > -0.86 ? 1 - 0.16 * s * s : 0.88 * Math.sqrt(Math.max(0, 1 - ((-s - 0.86) / 0.14) ** 2)));
const rise = (s: number) => (s > 0 ? 5 * s ** 3 : 1.6 * s * s);

type Layers = { behind: OffscreenCanvas; front: OffscreenCanvas };
/** A rowing boat in two pictures: the trainer sits between them, and the near side hides the legs. */
export function paintBoat(facing: Facing, light: (color: string) => string, night: boolean): Layers {
	const [behind, front] = [sheet(W, H), sheet(W, H)];
	const turned = facing === 'left' || facing === 'right';
	const sign = facing === 'right' || facing === 'down' ? 1 : -1;
	const along = (x: number, y: number) => (turned ? (x * sign) / LONG : (y * sign) / SHORT);
	const inside = (x: number, y: number) => {
		const s = along(x, y);
		return Math.abs(s) <= 1 && Math.abs(turned ? (y + rise(s)) / DEEP : x / WIDE) <= wide(s);
	};
	/** The last row of the hull in this column. */
	const bottom = (x: number, edge: number) => {
		if (!turned) return edge + 8 * (1 - 0.55 * (x / WIDE) ** 4);
		const s = along(x, 0);
		return s > 0 ? 15 - 17 * s ** 7 : 15 - 6 * s ** 8;
	};
	const colors = new Map<number, [color: string, isFront: boolean]>();
	const set = (x: number, y: number, color: string, isFront: boolean) => colors.set((y + H / 2) * W + x + W / 2, [color, isFront]);

	for (let x = -W / 2 + 1; x < W / 2 - 1; x++) {
		let edge: number | undefined;
		for (let y = -H / 2 + 1; y < H / 2 - 1; y++) {
			if (inside(x, y)) {
				edge = y;
				const s = along(x, y);
				const isNear = !inside(x, y + 1) || !inside(x, y + 2);
				if (isNear || !inside(x, y - 2) || !inside(x - 2, y) || !inside(x + 2, y)) set(x, y, !inside(x, y - 1) || !inside(x - 1, y) ? WOOD.shine : WOOD.rim, isNear);
				else if (!inside(x, y - 3)) set(x, y, WOOD.shade, false);
				else if (!inside(x, y - 6)) set(x, y, WOOD.seam, false);
				else {
					const bench = [-0.5, 0.36].map((b) => s - b).find((d) => Math.abs(d) < 0.12);
					const board = turned ? y % 3 === 0 : x % 4 === 0;
					set(x, y, bench !== undefined ? (bench * sign < -0.04 ? WOOD.shine : WOOD.bench) : board ? WOOD.seam : WOOD.plank, false);
				}
			} else if (edge !== undefined && y <= bottom(x, edge)) {
				const k = y - edge;
				const stem = turned ? along(x, 0) > 0.9 : facing === 'down' && Math.abs(x) < 2;
				set(x, y, y + 1 > bottom(x, edge) ? WOOD.shade : k === 1 ? WOOD.seam : stem ? WOOD.rim : k < 4 ? WOOD.white : k < 5 ? WOOD.paint : k % 3 === 0 ? WOOD.seam : WOOD.plank, true);
			}
		}
	}
	for (const [i, [color, isFront]] of [...colors]) {
		for (const j of [i - 1, i + 1, i - W, i + W]) if (!colors.has(j)) colors.set(j, [WOOD.line, isFront]);
		colors.set(i, [color, isFront]);
	}
	for (const [i, [color, isFront]] of colors) dot(isFront ? front : behind, light(color), i % W, Math.floor(i / W));

	// A bag at the stern, and a lamp at the bow for the night.
	const at = (s: number): [number, number] => (turned ? [W / 2 + s * sign * LONG, H / 2 - rise(s)] : [W / 2, H / 2 + s * sign * SHORT]);
	const [bx, by] = at(-0.74).map(Math.round);
	for (const [color, x, y, w, h] of [[WOOD.line, -5, -6, 9, 9], ['#3f6f9e', -4, -5, 7, 7], ['#6c9cc8', -4, -5, 7, 2], [WOOD.white, -1, -2, 2, 2]] as const) dot(behind, light(color), bx + x, by + y, w, h);
	const [lx, ly] = at(0.8).map(Math.round);
	const near = facing === 'down' ? front : behind;
	for (const [color, x, y, w, h] of [[WOOD.line, -3, -9, 6, 9], ['#d99a14', -2, -8, 4, 1]] as const) dot(near, light(color), lx + x, ly + y, w, h);
	dot(near, night ? '#ffe98a' : light('#ffe9a8'), lx - 2, ly - 7, 4, 5);
	return { behind: behind.canvas, front: front.canvas };
}

export const drawBoat = (c: Ink, picture: OffscreenCanvas, x: number, y: number) => c.drawImage(picture, x - W / 2, y - H / 2);

function rod(c: Ink, color: string, [ax, ay]: number[], [bx, by]: number[], thick: number) {
	const n = Math.max(1, Math.ceil(Math.hypot(bx - ax, by - ay)));
	for (let i = 0; i <= n; i++) dot(c, color, Math.round(ax + ((bx - ax) * i) / n), Math.round(ay + ((by - ay) * i) / n), thick, thick);
}

/** The oars pull through the water and come back over it. `far` draws the one behind the boat. */
export function drawOars(c: Ink, x: number, y: number, facing: Facing, rounds: number, light: (color: string) => string, far: boolean) {
	const turned = facing === 'left' || facing === 'right';
	const sign = facing === 'right' || facing === 'down' ? 1 : -1;
	const turn = rounds * Math.PI * 2;
	const lift = Math.max(0, -Math.sin(turn)) * 6;
	for (const side of turned ? [far ? -1 : 1] : far ? [] : [-1, 1]) {
		const sweep = Math.cos(turn) * sign;
		const lock = turned ? [x, y + (side < 0 ? -6 : 7)] : [x + side * WIDE, y + 1];
		const hand = turned ? [x + sweep * 3 + sign * 4, y + side * 2 - 4] : [x + side * 5, y - 4 + sweep * 2];
		const blade = turned ? [x + sweep * (side < 0 ? 22 : 14), y + (side < 0 ? -11 - lift * 0.3 : 18 - lift)] : [x + side * 25, y + 6 + sweep * 9 - lift];
		const neck = [lock[0] + (blade[0] - lock[0]) * 0.62, lock[1] + (blade[1] - lock[1]) * 0.62];
		rod(c, light(WOOD.line), hand, neck, 2);
		rod(c, light(WOOD.rim), hand, neck, 1);
		rod(c, light(WOOD.line), neck, blade, 4);
		rod(c, light(WOOD.white), [neck[0] + 1, neck[1] + 1], [blade[0] + 1, blade[1] + 1], 2);
		if (!lift) for (const [a, b, w] of [[-4, 4, 5], [3, 5, 4], [0, 6, 5]]) dot(c, light('#e9fbff'), Math.round(blade[0]) + a, Math.round(blade[1]) + b, w, 1);
	}
}
