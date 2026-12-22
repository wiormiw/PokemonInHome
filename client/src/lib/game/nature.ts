import type { Time } from './light.ts';
import { dot, hash, type Ink, mix, sheet } from './pixels.ts';

// Trees, rocks and houses with light and shadow, for the map and for the place where a Pokémon stands.
// The light comes from the top left, the shadows are a little blue and the lights a little yellow, the same as on the Pokémon.
export type Ramp = [edge: string, dark: string, base: string, light: string, shine: string];
export const ramp = (base: string): Ramp => [mix(base, '#14202e', 0.62), mix(base, '#1b3a4a', 0.26), base, mix(base, '#fff3a8', 0.22), mix(base, '#fffbe0', 0.45)];
export const DITHER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5].map((one) => one / 16 - 0.5);

export const LUCK = Float32Array.from({ length: 4096 }, (_, i) => hash(i, 5));
/** Soft hills between 0 and 1. */
export function noise(x: number, y: number) {
	const [i, j] = [Math.floor(x), Math.floor(y)];
	const [a, b] = [x - i, y - j];
	const [u, v] = [a * a * (3 - 2 * a), b * b * (3 - 2 * b)];
	const at = (p: number, q: number) => LUCK[((q & 63) << 6) | (p & 63)];
	const [top, low] = [at(i, j) + (at(i + 1, j) - at(i, j)) * u, at(i, j + 1) + (at(i + 1, j + 1) - at(i, j + 1)) * u];
	return top + (low - top) * v;
}

export function shadow(c: Ink, x: number, y: number, w: number, h: number) {
	c.fillStyle = 'rgb(12 28 44 / .3)';
	for (let j = -h; j <= h; j++) {
		const half = Math.round(Math.sqrt(1 - (j / (h + 0.5)) ** 2) * w);
		c.fillRect(x - half, y + j, half * 2, 1);
	}
}

/** The noise as one picture that repeats, for places where each pixel of a map asks for it. */
const CLOTH = 256;
let cloth: Float32Array | undefined;
export function quickNoise() {
	const all = (cloth ??= Float32Array.from({ length: CLOTH * CLOTH }, (_, i) => noise((i % CLOTH) / 4, Math.floor(i / CLOTH) / 4)));
	return (x: number, y: number) => all[((y * 4) & 255) * CLOTH + ((x * 4) & 255)];
}

/** Round lumps in the light, each one a little before the one behind it, with a dark line around all of them. */
export function lumps(w: number, h: number, balls: [x: number, y: number, r: number][], inks: Ramp, seed: number, rough: number) {
	const c = sheet(w, h);
	const owner = (x: number, y: number) => {
		for (let i = balls.length; i--; ) {
			const [a, b, r] = balls[i];
			const edge = r + (noise(x / 2.2 + seed * 7 + i, y / 2.2 + i * 3) - 0.5) * rough;
			if ((x - a) ** 2 + (y - b) ** 2 <= edge * edge) return i;
		}
		return -1;
	};
	for (let y = 0; y < h; y++)
		for (let x = 0; x < w; x++) {
			const mine = owner(x, y);
			if (mine < 0) continue;
			const beside = [owner(x - 1, y), owner(x + 1, y), owner(x, y - 1), owner(x, y + 1)];
			const [a, b, r] = balls[mine];
			const shine = (-(x - a) * 0.55 - (y - b) * 0.85) / r + (hash(x + seed * 40, y) - 0.5) * rough * 0.16;
			let tone = shine > 0.62 ? 4 : shine > 0.2 ? 3 : shine > -0.38 ? 2 : 1;
			if (beside[3] > mine || beside[1] > mine) tone = 1;
			if (beside.includes(-1)) tone = 0;
			dot(c, inks[tone], x, y);
		}
	return c.canvas;
}

export const crown = (i: number, inks: Ramp) => {
	const lean = (hash(i, 3) - 0.5) * 3;
	return lumps(32, 32, [[16, 14, 11], [8, 17, 6.5], [24, 17, 6.5], [16 + lean, 7, 6.5], [11, 11, 6], [21 + lean, 12, 6], [12, 21, 6], [20, 21, 6], [16 + lean, 16, 5.5]], inks, i, 2.6);
};
export const rock = (i: number, inks: Ramp) => lumps(18, 18, [[9, 10, 7], [5 + i, 12, 4.5], [12, 11 - i, 4.5]], inks, i + 20, 1.1);

export function pine(i: number, inks: Ramp) {
	const c = sheet(32, 40);
	const tiers = [[2, 13, 6], [8, 21, 9], [15, 29, 11], [22, 37, 13]];
	for (const [from, to, wide] of [...tiers].reverse())
		for (let y = from; y < to; y++) {
			const half = Math.round(((y - from + 1) / (to - from)) * wide + (hash(y + i * 9, 4) - 0.5) * 1.6);
			for (let x = -half; x <= half; x++) {
				const jag = y > to - 4 && hash(x + 40, to + i) > 0.55 + (to - y) * 0.1;
				if (jag) continue;
				const side = x / (half + 1) + (hash(x + i * 50, y) - 0.5) * 0.5;
				dot(c, inks[Math.abs(x) === half || y === to - 1 ? 0 : side < -0.45 ? 4 : side < 0 ? 3 : side < 0.5 ? 2 : 1], 16 + x, y);
			}
		}
	return c.canvas;
}

export function trunk(c: Ink, x: number, y: number, half: number, inks: Ramp, tall = 11) {
	for (let j = -tall; j <= 1; j++) {
		const w = half + (j > -1 ? 1 : 0);
		dot(c, inks[0], x - w - 1, y + j, w * 2 + 2);
		dot(c, inks[2], x - w, y + j, w * 2);
		dot(c, inks[3], x - w, y + j, 1);
		dot(c, inks[1], x + w - 2, y + j, 2);
		if (j < 5 - tall) dot(c, inks[0], x - w, y + j, w * 2);
	}
}

export function house(ground: Ink, tops: Ink, X: number, Y: number, roof: string, light: (hex: string) => string, time: Time) {
	const [wall, wood, tile, stone] = ['#ecdfc3', '#8a6242', roof, '#a59c90'].map((one) => ramp(one).map(light));
	// The shadow falls to the right.
	ground.fillStyle = 'rgb(12 28 44 / .3)';
	ground.fillRect(X + 64, Y + 20, 5, 30);
	ground.fillRect(X + 3, Y + 48, 66, 4);

	dot(ground, wall[0], X, Y + 14, 64, 34);
	dot(ground, wall[2], X + 1, Y + 14, 62, 33);
	dot(ground, wall[1], X + 1, Y + 20, 62, 4);
	dot(ground, wall[3], X + 1, Y + 26, 2, 16);
	for (let i = 0; i < 26; i++) dot(ground, wall[1], X + 2 + Math.floor(hash(i, X) * 58), Y + 26 + Math.floor(hash(i, Y + 3) * 15), 3);
	for (let x = 0; x < 64; x += 8) {
		dot(ground, stone[0], X + x, Y + 42, 8, 6);
		dot(ground, stone[2], X + x + 1, Y + 43, 6, 4);
		dot(ground, stone[3], X + x + 1, Y + 43, 6, 1);
	}
	for (const x of [0, 21, 40, 61]) {
		dot(ground, wood[0], X + x, Y + 18, 3, 25);
		dot(ground, wood[2], X + x, Y + 18, 2, 24);
	}

	dot(ground, wood[0], X + 26, Y + 27, 12, 21);
	dot(ground, wood[2], X + 27, Y + 28, 10, 20);
	for (const x of [29, 32, 35]) dot(ground, wood[1], X + x, Y + 28, 1, 20);
	dot(ground, wood[3], X + 27, Y + 28, 10);
	dot(ground, light('#ffd23f'), X + 34, Y + 39, 2, 2);
	dot(ground, stone[0], X + 24, Y + 48, 16, 3);
	dot(ground, stone[3], X + 25, Y + 48, 14, 2);

	// In the evening somebody is at home.
	const isDay = time === 'day' || time === 'dawn';
	const glass = isDay ? ramp('#6fa5b8').map(light) : ['#5b3a1e', '#e8a94a', '#ffd873', '#ffe9a0', '#fff6d0'];
	for (const w of [6, 46]) {
		dot(ground, wood[0], X + w - 1, Y + 26, 14, 12);
		dot(ground, glass[2], X + w, Y + 27, 12, 10);
		dot(ground, glass[1], X + w, Y + 33, 12, 4);
		for (let i = 0; i < 4; i++) dot(ground, glass[4], X + w + 1 + i, Y + 31 - i, 2);
		dot(ground, wood[1], X + w + 5, Y + 27, 2, 10);
		dot(ground, wood[2], X + w - 2, Y + 38, 16, 3);
		dot(ground, wood[0], X + w - 2, Y + 40, 16, 1);
		for (let i = 0; i < 5; i++) dot(ground, light(['#f08a7a', '#ffd23f', '#f3efe6'][i % 3]), X + w - 1 + i * 3, Y + 36, 2, 2);
	}

	dot(tops, stone[0], X + 46, Y - 12, 10, 14);
	dot(tops, stone[2], X + 47, Y - 11, 8, 12);
	dot(tops, stone[3], X + 47, Y - 11, 3, 12);
	dot(tops, stone[0], X + 45, Y - 13, 12, 3);
	for (let y = 0; y < 28; y++) {
		const cut = Math.max(0, 7 - y);
		const [left, wide] = [X - 4 + cut, 72 - cut * 2];
		const row = y % 6;
		dot(tops, tile[y === 0 || y === 27 ? 0 : row === 5 ? 1 : row === 0 ? 3 : 2], left, Y - 6 + y, wide);
		if (y && y < 27) for (let x = (Math.floor(y / 6) % 2) * 4 + 3; x < 72; x += 8) if (x > cut && x < 72 - cut) dot(tops, tile[row > 3 ? 0 : 1], X - 4 + x, Y - 6 + y);
		dot(tops, tile[0], left, Y - 6 + y);
		dot(tops, tile[0], left + wide - 1, Y - 6 + y);
	}
	dot(tops, tile[4], X + 5, Y - 5, 54);
}
