import type { Land, Region } from './land.ts';
import { lit, type Time } from './light.ts';
import { disc, dot, hash, type Ink, mix, pen, sheet } from './pixels.ts';
import { TILE } from './walk.ts';

const BASE: Record<string, string> = { Meadow: '#74b653', Forest: '#4d8b46', Shore: '#e4d199', Mountain: '#b29c76', Cave: '#565064', Town: '#8cc46a', Sea: '#3f8fc0', road: '#dcc89c', shallow: '#72c6da', deep: '#3f8fc0', reef: '#3f8fc0', door: '#0b0a12' };
const LOOK: Record<Region, Record<string, string>> = {
	Kanto: {},
	Johto: { Meadow: '#9ab04c', Forest: '#8a7a3c', Town: '#a9b45a' },
	Hoenn: { Meadow: '#5fbc63', Forest: '#3a9058', Shore: '#f0dfb0', Town: '#77cc74', shallow: '#74d6d6', deep: '#2f93b8', Mountain: '#b98d6c' }
};
const LEAF: Record<Region, [string, string]> = { Kanto: ['#2e6b3c', '#4a9147'], Johto: ['#a8542f', '#cf8a3a'], Hoenn: ['#1f7a55', '#3fae62'] };

export const deepColor = (region: Region) => LOOK[region].deep ?? BASE.deep;

/** The whole map as two pictures: the ground, and the tops of trees and roofs that cover the trainer. */
export function paintGround(land: Land, time: Time) {
	const { cols, rows, tiles, region } = land;
	const color = { ...BASE, ...LOOK[region] };
	const [ground, tops] = [sheet(cols * TILE, rows * TILE), sheet(cols * TILE, rows * TILE)];
	const light = (hex: string) => (land.dark ? mix(hex, '#0b0a12', 0.1) : lit(hex, time));

	for (let y = 0; y < rows; y++)
		for (let x = 0; x < cols; x++) {
			const { place, kind } = tiles[y * cols + x];
			const [X, Y] = [x * TILE, y * TILE];
			const base = color[kind] ?? color[place];
			const luck = (i: number) => hash(x * 7 + i, y * 13 + i);
			dot(ground, light(base), X, Y, TILE, TILE);
			for (let i = 0; i < 5; i++) dot(ground, light(mix(base, i % 2 ? '#ffffff' : '#000000', 0.1)), X + Math.floor(luck(i) * 14), Y + Math.floor(luck(i + 9) * 15), 2, 1);
			raggedEdge(x, y, base, luck);

			if (kind === 'tuft') {
				dot(ground, light(mix(base, '#123d1e', 0.22)), X, Y, TILE, TILE);
				for (const row of [4, 9, 14])
					for (let i = 0; i < TILE; i += 2) {
						const tall = 3 + Math.floor(hash(X + i, Y + row) * 4);
						dot(ground, light(mix(base, '#123d1e', hash(X + i, row) > 0.5 ? 0.42 : 0.08)), X + i, Y + row - tall + 2, 1, tall);
					}
			} else if (kind === 'flower') {
				const petal = light(['#ffffff', '#ffd23f', '#f08a7a'][Math.floor(luck(1) * 3)]);
				for (const [a, b] of [[4, 5], [11, 10]]) {
					dot(ground, petal, X + a - 1, Y + b, 3, 1);
					dot(ground, petal, X + a, Y + b - 1, 1, 3);
					dot(ground, light('#d98b1f'), X + a, Y + b);
				}
			} else if (kind === 'stone') {
				const stone = place === 'Cave' ? '#7a7389' : place === 'Shore' ? '#a8a294' : '#8b7a63';
				disc(ground, light(mix(stone, '#000000', 0.35)), X + 8, Y + 10, 7, 0.75);
				disc(ground, light(stone), X + 8, Y + 8, 6, 0.8);
				dot(ground, light(mix(stone, '#ffffff', 0.3)), X + 4, Y + 5, 5, 1);
			} else if (kind === 'reef') {
				disc(ground, light('#2b6f93'), X + 8, Y + 9, 8, 0.7);
				disc(ground, light('#8a8f92'), X + 8, Y + 7, 5, 0.8);
				dot(ground, light('#c9d6d6'), X + 5, Y + 4, 5, 1);
			} else if (kind === 'wall') {
				dot(ground, light('#3a3546'), X, Y, TILE, TILE);
				dot(ground, light('#2c2837'), X, Y + 11, TILE, 5);
				dot(ground, light('#4a4458'), X + Math.floor(luck(2) * 9), Y + 3, 6, 2);
			} else if (kind === 'tree') {
				const leaf = LEAF[region][place === 'Forest' ? 0 : 1];
				disc(ground, light(mix(color[place], '#000000', 0.3)), X + 8, Y + 14, 7, 0.4);
				dot(ground, light('#5b4430'), X + 6, Y + 6, 4, 9);
				disc(tops, light(mix(leaf, '#000000', 0.3)), X + 8, Y - 1, 10);
				disc(tops, light(leaf), X + 8, Y - 3, 9);
				disc(tops, light(mix(leaf, '#ffffff', 0.16)), X + 6, Y - 6, 4);
			}
		}
	land.houses.forEach(([x, y], i) => house(ground, tops, x * TILE, y * TILE, ['#b5503f', '#3f6f8c', '#6b7f4a'][i % 3], light, time));
	return { ground: ground.canvas, tops: tops.canvas };

	/** Where two grounds meet, one grows a little into the other. */
	function raggedEdge(x: number, y: number, base: string, luck: (i: number) => number) {
		const smooth = ['deep', 'reef', 'door'];
		if (smooth.includes(tiles[y * cols + x].kind)) return;
		for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
			const next = x + dx < 0 || x + dx >= cols ? undefined : tiles[(y + dy) * cols + x + dx];
			if (!next || next.kind === 'door' || next.kind === 'reef') continue;
			const other = color[next.kind] ?? color[next.place];
			if (other === base) continue;
			for (let i = 0; i < TILE; i += 2) {
				if (luck(i + dx * 3 + dy * 5) <= 0.5) continue;
				const d = 1 + Math.floor(luck(i + 40) * 3);
				if (dx) dot(ground, light(other), x * TILE + (dx > 0 ? TILE - d : 0), y * TILE + i, d, 2);
				else dot(ground, light(other), x * TILE + i, y * TILE + (dy > 0 ? TILE - d : 0), 2, d);
			}
		}
	}
}

function house(ground: Ink, tops: Ink, X: number, Y: number, roof: string, light: (hex: string) => string, time: Time) {
	dot(ground, light('#eadfc6'), X, Y + 16, 64, 32);
	dot(ground, light('#cbbd9f'), X, Y + 45, 64, 3);
	dot(ground, light('#6a4a34'), X + 27, Y + 30, 10, 18);
	dot(ground, light('#e5b94a'), X + 34, Y + 39, 1, 2);
	// In the evening somebody is at home.
	const glass = time === 'day' || time === 'dawn' ? light('#6fa5b8') : '#ffd873';
	for (const w of [8, 46]) {
		dot(ground, light('#8a7458'), X + w - 1, Y + 28, 12, 10);
		dot(ground, glass, X + w, Y + 29, 10, 8);
		dot(ground, light('#8a7458'), X + w + 5, Y + 29, 1, 8);
	}
	for (let y = 0; y < 26; y++) {
		const cut = Math.max(0, 6 - y);
		dot(tops, light(y % 5 === 4 ? mix(roof, '#000000', 0.25) : roof), X - 3 + cut, Y - 4 + y, 70 - cut * 2, 1);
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
