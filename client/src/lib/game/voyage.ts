import type { TrainerLook } from '#lib/api.ts';
import { type Bit, drawBits, stepBits } from './bits.ts';
import { palette, type Time } from './light.ts';
import { DITHER, noise } from './nature.ts';
import { disc, dot, hash, type Ink, mix, sheet } from './pixels.ts';
import { drawTrainer } from './trainer.ts';

export type Craft = 'boat' | 'plane';
/** Seconds of a trip. */
export const TRIP = 4;
const [SW, SH] = [120, 84];
/** The place of the water line of the ship, and of the middle of the plane, in their pictures. */
const LINE = 66;
const EDGE = '#1d2b38';

/** Fast in from the left, slow in the middle, and fast out to the right. From -1 to 1. */
export const across = (part: number) => (2 * part - 1) ** 3 * 0.85 + (2 * part - 1) * 0.15;

function ship(look: TrainerLook, night: boolean) {
	const c = sheet(SW, SH);
	const box = (color: string, x: number, y: number, w: number, h: number) => {
		dot(c, EDGE, x - 1, y - 1, w + 2, h + 2);
		dot(c, color, x, y, w, h);
	};
	const deck = 46;
	// The chimney and the mast first, because the cabins stand in front of them.
	box('#ffd23f', 34, 10, 11, 18);
	dot(c, '#fff0a6', 35, 10, 2, 18);
	dot(c, '#c8503c', 34, 14, 11, 4);
	dot(c, EDGE, 34, 10, 11, 2);
	dot(c, EDGE, 74, 12, 1, 34);
	for (let i = 0; i < 9; i++) dot(c, i < 5 ? '#e2372f' : '#f7fafa', 65 + i, 13 + (i >> 2), 1, 5);
	for (const [x, y, w] of [[28, 24, 34], [18, 34, 56]]) {
		box('#e9f0f2', x, y, w, 11);
		dot(c, '#ffffff', x, y, w, 2);
		dot(c, '#b9c8cf', x, y + 9, w, 2);
		for (let at = x + 4; at < x + w - 5; at += 8) {
			dot(c, EDGE, at, y + 3, 5, 5);
			dot(c, night ? '#ffe39a' : '#7fc4dd', at + 1, y + 4, 3, 3);
			if (!night) dot(c, '#d8f3fa', at + 1, y + 4);
		}
	}
	drawTrainer(c, look, 92, deck + 1, { facing: 'right', night });
	for (let x = 78; x < 114; x += 4) dot(c, '#e9f0f2', x, deck - 5, 1, 5);
	dot(c, '#ffffff', 77, deck - 6, 38, 1);
	for (let y = 0; y < 24; y++) {
		const [left, right] = [Math.round(5 + y * 0.35), Math.round(117 - y * 0.75 - (y > 18 ? (y - 18) * 1.2 : 0))];
		const [bright, dim] = y < 2 ? ['#ffffff', '#dbe5e8'] : y < 10 ? ['#e9f0f2', '#c3d0d6'] : y < 13 ? ['#e2614e', '#b8402f'] : ['#33587a', '#233f58'];
		for (let x = left; x <= right; x++) dot(c, x === left || x === right || y === 23 ? EDGE : (x - left) / (right - left) + DITHER[(y & 3) * 4 + (x & 3)] * 0.25 > 0.45 ? bright : dim, x, deck + y);
	}
	for (let x = 16; x < 104; x += 11) {
		disc(c, EDGE, x, deck + 6, 2);
		dot(c, night ? '#ffe39a' : '#7fc4dd', x - 1, deck + 5, 2, 2);
	}
	return c.canvas;
}

function plane(look: TrainerLook, night: boolean) {
	const c = sheet(SW, SH);
	const mid = 42;
	// The tail, the far wing, and the trainer in the open seat, all behind the body.
	for (let i = 0; i < 18; i++) dot(c, i === 0 || i === 17 ? EDGE : '#e2614e', 8 + Math.round(i * 0.3), mid - 4 - i, 17 - Math.round(i * 0.55), 1);
	for (let i = 0; i < 9; i++) dot(c, '#a8412f', 48 - i, mid - 9 - i, 22, 1);
	drawTrainer(c, look, 66, mid + 7, { facing: 'right', night });
	for (let x = 8; x < 104; x++) {
		const s = (x - 8) / 95;
		const [up, down] = [3 + 9 * Math.sin(Math.min(1, s * 1.35) * Math.PI * 0.5) * (s > 0.88 ? Math.sqrt(1 - ((s - 0.88) / 0.13) ** 2) : 1), 3 + 11 * Math.sin(Math.min(1, s * 1.25) * Math.PI * 0.5) * (s > 0.85 ? Math.sqrt(1 - ((s - 0.85) / 0.16) ** 2) : 1)];
		const [top, end] = [Math.round(mid - up), Math.round(mid + down)];
		// The seat is cut out of the top.
		for (let y = x > 56 && x < 77 ? Math.max(top, mid - 7) : top; y <= end; y++) {
			const deep = (y - top) / (end - top) + DITHER[(y & 3) * 4 + (x & 3)] * 0.12;
			dot(c, y === top || y === end || x === 8 || x === 103 ? EDGE : Math.abs(y - mid - 1) < 2 ? '#e2614e' : deep < 0.22 ? '#fff0a6' : deep < 0.72 ? '#ffd23f' : '#d99a14', x, y);
		}
	}
	// The glass in front of the seat.
	for (let i = 0; i < 6; i++) dot(c, '#bfeaf5', 77 - Math.floor(i / 2), mid - 8 - i, 2, 1);
	for (let i = 0; i < 13; i++) dot(c, i === 0 || i === 12 ? EDGE : i < 3 ? '#ff8d78' : i > 9 ? '#a8412f' : '#e2614e', 46 - i, mid + 4 + i, 30 - Math.floor(i / 3), 1);
	// It can land on the water.
	for (const x of [44, 74]) dot(c, EDGE, x, mid + 14, 2, 10);
	for (let x = 32; x < 92; x++) {
		const [top, end] = [mid + 23 + (x > 84 ? x - 84 >> 1 : 0), mid + 30 - (x < 40 ? (40 - x) >> 1 : 0)];
		for (let y = top; y <= end; y++) dot(c, y === top || y === end ? EDGE : y < top + 3 ? '#f7fafa' : '#b9c8cf', x, y);
	}
	return c.canvas;
}

function cloud(seed: number, wide: number, light: string, dim: string) {
	const high = Math.round(wide * 0.42);
	const c = sheet(wide, high);
	for (const [color, down] of [[dim, 0], [light, -2]] as const)
		for (let i = 0; i < 6; i++) {
			const r = Math.round(high * (0.24 + 0.24 * hash(i, seed)) * (i === 2 || i === 3 ? 1.1 : 0.8));
			disc(c, color, Math.round(r + (wide - 2 * r) * (i / 5)), high - r + down, r);
		}
	return c.canvas;
}

/** The way to another region, on the water or in the air. The world moves, and the boat or the plane stays near the middle. */
export class Voyage {
	private readonly craft: OffscreenCanvas;
	private readonly sky: OffscreenCanvas;
	private readonly clouds: OffscreenCanvas[];
	private readonly islands: OffscreenCanvas[];
	private readonly sea: string[];
	private readonly bits: Bit[] = [];
	private readonly foam: string;
	private spark = 0;
	private readonly level: number;

	constructor(private readonly c: Ink, private readonly W: number, private readonly H: number, private readonly by: Craft, look: TrainerLook, time: Time) {
		const night = time === 'night';
		const { sky } = palette(time, 'Meadow', false);
		this.craft = (by === 'boat' ? ship : plane)(look, night);
		this.level = Math.round(H * (by === 'boat' ? 0.56 : 0.84));
		this.sea = ['#5fc0d6', '#3f9fc4', '#3287b2', '#276f9b', '#1d5880'].map((color) => (night ? mix(color, '#08182c', 0.6) : time === 'day' ? color : mix(color, sky[3], 0.22)));
		this.foam = night ? '#6f93ad' : '#f4fdff';
		const paper = sheet(W, H);
		for (let y = 0; y < this.level; y++)
			for (let x = 0; x < W; x++) {
				const at = (y / this.level) * 4;
				const i = Math.min(3, Math.floor(at));
				dot(paper, sky[(at - i - 0.5) * 2.2 + 0.5 > (DITHER[(y & 3) * 4 + (x & 3)] + 0.5) ? i + 1 : i], x, y);
			}
		this.sky = paper.canvas;
		const [light, dim] = night ? ['#2c4c6b', '#1f3a56'] : ['#ffffff', mix(sky[3], '#ffffff', 0.35)];
		this.clouds = [34, 48, 70, 110].map((wide, i) => cloud(i + 3, wide, light, dim));
		this.islands = [90, 60, 120].map((wide, seed) => {
			const c = sheet(wide, 30);
			for (let x = 0; x < wide; x++) {
				const top = Math.round(29 - Math.sin((x / wide) * Math.PI) * (10 + 14 * noise(x / 9, seed * 7)));
				for (let y = top; y < 30; y++) {
					const color = y > 27 ? '#ead9a5' : noise(x / 4, y / 3 + seed) + (y - top) * 0.03 > 0.55 ? '#4f9a62' : '#6fb56c';
					dot(c, mix(color, night ? '#0f2438' : sky[3], night ? 0.65 : 0.35), x, y);
				}
			}
			return c.canvas;
		});
	}

	/** One thing after the other passes from the right to the left, again and again. */
	private pass(things: OffscreenCanvas[], many: number, speed: number, time: number, seed: number, y: (i: number) => number) {
		const span = this.W + 260;
		for (let i = 0; i < many; i++) {
			const thing = things[i % things.length];
			const x = (((((i + hash(i, seed) * 0.7) / many) * span - time * speed) % span) + span) % span;
			this.c.drawImage(thing, Math.round(x) - 130, Math.round(y(i)) - thing.height);
		}
	}

	draw(time: number, dt: number) {
		const { c, W, H, level, sea, by } = this;
		const isBoat = by === 'boat';
		c.drawImage(this.sky, 0, 0);
		this.pass(this.clouds.slice(0, 2), 6, isBoat ? 9 : 26, time, 1, (i) => level * (0.25 + 0.6 * hash(i, 2)));
		if (!isBoat) this.pass(this.clouds.slice(1, 3), 5, 70, time, 4, (i) => level * (0.3 + 0.75 * hash(i, 5)));
		this.pass(this.islands, 3, isBoat ? 16 : 20, time, 7, () => level + 1);
		for (let y = level; y < H; y++) {
			const near = (y - level) / (H - level);
			dot(c, sea[Math.min(4, Math.floor(near * 5 + (y % 2 ? 0.35 : 0)))], 0, y, W, 1);
		}
		for (let i = 0; i < W * 0.4; i++) {
			const near = hash(i, 11) ** 1.4;
			const x = ((hash(i, 12) * W - time * (isBoat ? 30 + near * 150 : 14 + near * 30)) % W + W) % W;
			dot(c, i % 3 ? mix(sea[1], this.foam, 0.45) : this.foam, Math.round(x), Math.round(level + 2 + near * (H - level - 3)), 2 + Math.round(near * 8), 1);
		}

		const x = Math.round(W / 2 + across(time / TRIP) * (W / 2 + SW));
		const swell = Math.sin(time * 3.1);
		const y = Math.round(isBoat ? level + (H - level) * 0.34 + swell * 2 : H * 0.42 + swell * 4 + Math.sin(time * 1.7) * 3);
		const lean = Math.cos(time * 3.1) * (isBoat ? 0.035 : 0.05);
		if ((this.spark += dt) > 0.05) {
			this.spark = 0;
			if (isBoat) {
				this.bits.push({ x: x - 21, y: y - 57, vx: -26, vy: -9, life: 1.5, size: 3 + Math.floor(Math.random() * 3), color: '#e4e8ea' });
				for (let i = 0; i < 3; i++) this.bits.push({ x: x + 42, y: y - 1, vx: -40 - Math.random() * 50, vy: -10 - Math.random() * 26, life: 0.7, size: 1 + (i % 2), color: this.foam });
			} else this.bits.push({ x: x - 52, y: y - 2 + Math.random() * 4, vx: -70, vy: 0, life: 0.7, size: 2, color: '#ffffff' });
		}
		stepBits(this.bits, dt, isBoat ? 12 : 0);
		drawBits(c, this.bits);
		// It leans a little: small strips, each one a bit higher or lower.
		for (let strip = 0; strip < SW; strip += 6) c.drawImage(this.craft, strip, 0, 6, SH, x - SW / 2 + strip, y - (isBoat ? LINE : 42) + Math.round((strip - SW / 2) * lean), 6, SH);

		if (isBoat) {
			// The water in front of the ship hides its lowest part.
			for (let i = x - 56; i < x + 44; i++) {
				const top = y - 1 + Math.round(Math.sin(i * 0.22 + time * 9) * 1.2);
				dot(c, sea[2], i, top + 1, 1, 5);
				dot(c, this.foam, i, top, 1, i % 5 ? 1 : 2);
			}
			for (let i = 0; i < 70; i++) if (hash(i, Math.floor(time * 12)) > 0.35) dot(c, this.foam, x - 56 - i * 2, y + 1 + Math.round(Math.sin(i * 0.4 - time * 8) * (1 + i * 0.05)), 2, 1);
			for (let i = 0; i < 3; i++) this.gull(x - 66 + i * 21 + Math.sin(time * 1.3 + i) * 8, y - 66 - i * 7 + Math.sin(time * 2 + i * 2) * 4, Math.sin(time * 11 + i * 2) > 0);
		} else {
			const nose = y + Math.round(45 * lean);
			const long = Math.floor(time * 30) % 2 ? 15 : 9;
			dot(c, EDGE, x + 43, nose - 2, 4, 5);
			c.globalAlpha = 0.75;
			dot(c, '#f7fafa', x + 47, nose - long, 2, long * 2);
			c.globalAlpha = 1;
			this.pass(this.clouds.slice(3), 2, 190, time, 8, (i) => H * (0.3 + i * 0.62));
		}
	}

	private gull(x: number, y: number, up: boolean) {
		const [a, b] = [Math.round(x), Math.round(y)];
		for (const side of [-1, 1]) for (let i = 1; i < 6; i++) dot(this.c, i > 4 ? '#5b6b78' : '#ffffff', a + side * i, b + (up ? -Math.round(i * 0.7) : Math.round(i * 0.3)), 1, i < 3 ? 2 : 1);
		dot(this.c, '#ffffff', a - 1, b, 4, 2);
		dot(this.c, '#f0a93c', a + 3, b);
	}
}
