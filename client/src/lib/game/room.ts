import type { TrainerLook } from '#lib/api.ts';
import { type Bit, drawBits, stepBits } from './bits.ts';
import { DITHER, noise, ramp } from './nature.ts';
import { calm, dot, hash, type Ink, pen, sheet } from './pixels.ts';
import { PARTS } from './tailor.ts';
import { drawTrainer } from './trainer.ts';

/** Where the two Pokémon stand, as parts of the screen, mine first. On a short screen they stand higher, over the buttons. */
export const spotsOf = (height: number) => (height < 740 ? [[0.2, 0.56], [0.8, 0.37]] : [[0.2, 0.68], [0.8, 0.46]]);

/** An old hall with lamps, where two trainers fight. */
export class Room {
	private readonly bits: Bit[] = [];
	private clock = 0;
	private W = 1;
	private H = 1;
	cell = 4;
	private spots = spotsOf(1000);
	/** The hall without the trainers and the light of the lamps. */
	private hall = sheet(1, 1);
	private lamps: [x: number, y: number][] = [];

	constructor(
		private readonly behind: HTMLCanvasElement,
		private readonly before: HTMLCanvasElement,
		private readonly looks: [mine: TrainerLook, its: TrainerLook]
	) {}

	resize(width: number, height: number) {
		this.spots = spotsOf(height);
		// A trainer is 72 cells tall and needs that much room over the farther spot.
		this.cell = width < 700 || height < 740 ? 3 : 4;
		this.W = Math.ceil(width / this.cell);
		this.H = Math.ceil(height / this.cell);
		for (const canvas of [this.behind, this.before]) {
			canvas.width = this.W;
			canvas.height = this.H;
		}
		this.paintHall();
	}

	/** Sparks at one of the two spots. */
	burst(spot: 0 | 1, many: number, color: string) {
		if (calm) return;
		const [x, y] = [this.spots[spot][0] * this.W, this.spots[spot][1] * this.H - 14];
		for (let i = 0; i < many; i++) this.bits.push({ x, y, vx: (Math.random() - 0.5) * 70, vy: -15 - Math.random() * 45, life: 0.9, size: i % 3 ? 1 : 2, color });
	}

	step(dt: number) {
		if (!calm) this.clock += dt;
		stepBits(this.bits, dt, 90, 1);
		this.draw();
	}

	private draw() {
		const { W, H, clock } = this;
		const [back, front] = [pen(this.behind), pen(this.before)];
		back.drawImage(this.hall.canvas, 0, 0);
		for (const [x, y] of this.lamps) {
			back.fillStyle = '#ffd98a';
			back.globalAlpha = 0.07 + 0.015 * Math.sin(clock * 3 + x);
			for (const r of [22, 16, 11, 7]) round(back, x, y, r, r);
		}
		back.globalAlpha = 1;
		this.spots.forEach(([left, top], i) => {
			const narrow = W < 200;
			// On a phone the trainer stands behind the Pokémon and not beside it, or half of them is outside.
			const x = Math.max(17, Math.min(W - 17, Math.round(left * W) + (i ? 24 : -26)));
			const y = Math.round(top * H) - (narrow || i ? 9 : 5);
			back.fillStyle = 'rgb(20 10 20 / .35)';
			round(back, x, y - 1, 13, 4);
			// On a small phone the big one would stand behind the names.
			drawTrainer(back, this.looks[i], x, y, { size: narrow && H < 247 ? 'small' : 'big', facing: i ? 'left' : 'right', time: clock + i });
		});
		front.clearRect(0, 0, W, H);
		drawBits(front, this.bits);
	}

	private paintHall() {
		const { W, H } = this;
		const c = (this.hall = sheet(W, H));
		const wall = Math.round(H * (this.spots[1][1] - 0.08));
		const [panel, beam, plank, brass] = ['#6a3f2e', '#4a2b22', '#b47e4c', '#d9a441'].map(ramp);

		// The wall: boards that stand, darker to the top.
		for (let y = 0; y < wall; y++)
			for (let x = 0; x < W; x++) {
				const board = Math.floor(x / 11);
				const v = noise(x / 1.6 + board * 7, y / 16) * 0.5 + (y / wall) * 0.42 + hash(board, 3) * 0.16 + DITHER[(y & 3) * 4 + (x & 3)] * 0.12;
				dot(c, x % 11 === 0 ? panel[0] : x % 11 === 1 ? panel[v > 0.5 ? 2 : 1] : panel[v > 0.72 ? 2 : v > 0.36 ? 1 : 0], x, y);
			}
		// The floor: planks get wider when they are near.
		for (let y = wall, k = 0; y < H; k++) {
			const tall = 4 + k;
			for (let j = 0; j < tall && y + j < H; j++)
				for (let x = 0; x < W; x++) {
					const length = 46 + k * 7;
					const at = x + Math.floor(hash(k, 1) * length);
					const own = hash(Math.floor(at / length), k);
					const v = noise(x / 13 + own * 50, (y + j) / 1.5) * 0.55 + own * 0.35 + DITHER[((y + j) & 3) * 4 + (x & 3)] * 0.12;
					const near = Math.min(1, k / 5);
					dot(c, j === tall - 1 || at % length === 0 ? plank[near < 0.4 ? 0 : 1] : j === 0 ? plank[3] : plank[v > 0.7 ? 3 : v > 0.24 ? 2 : 1], x, y + j);
				}
			y += tall;
		}
		// A rail, and the shadow of the wall on the floor.
		const bar = (y: number, tall: number) => {
			dot(c, beam[0], 0, y, W, tall);
			dot(c, beam[2], 0, y + 1, W, tall - 2);
			dot(c, beam[4], 0, y + 1, W);
		};
		bar(wall - 24, 5);
		bar(wall - 5, 6);
		c.fillStyle = 'rgb(30 12 20 / .3)';
		c.fillRect(0, wall + 1, W, 3);
		c.fillRect(0, wall + 4, W, 2);

		this.lamps = [];
		for (let x = 14; x < W + 20; x += 58) {
			dot(c, beam[0], x - 5, 0, 10, wall - 1);
			dot(c, beam[2], x - 4, 0, 8, wall - 2);
			dot(c, beam[3], x - 4, 0, 2, wall - 2);
			dot(c, beam[1], x + 2, 0, 2, wall - 2);
			const [lamp, high] = [x + 29, Math.round(wall * 0.66)];
			this.lamps.push([lamp, high]);
			dot(c, brass[0], lamp - 1, high - 13, 3, 8);
			dot(c, brass[3], lamp, high - 13, 1, 7);
			for (const [y, w] of [[-7, 4], [-6, 6], [7, 6], [8, 4]]) {
				dot(c, brass[0], lamp - w, high + y, w * 2 + 1);
				dot(c, brass[y < 0 ? 3 : 2], lamp - w + 1, high + y, w * 2 - 1);
			}
			dot(c, brass[0], lamp - 5, high - 5, 11, 12);
			dot(c, '#ffd98a', lamp - 4, high - 5, 9, 12);
			dot(c, '#fff3cf', lamp - 2, high - 3, 5, 8);
			dot(c, '#ffffff', lamp - 1, high - 1, 3, 5);
			dot(c, brass[1], lamp - 5, high, 1);
			dot(c, brass[1], lamp + 5, high, 1);
		}
		// Each trainer has a carpet in the color of their clothes.
		this.spots.forEach(([left, top], i) => {
			const [x, y, cloth] = [Math.round(left * W), Math.round(top * H), ramp(PARTS.shirtColor[this.looks[i].shirtColor])];
			for (const [r, color] of [[40, 'rgb(30 12 20 / .3)'], [39, cloth[0]], [38, cloth[2]], [34, cloth[4]], [32, cloth[1]], [12, cloth[3]], [10, cloth[1]]] as const) {
				c.fillStyle = color;
				round(c, x, y + (r === 40 ? 2 : 0), r, Math.round(r * 0.26));
			}
		});
	}
}

function round(c: Ink, x: number, y: number, w: number, h: number) {
	for (let j = -h; j <= h; j++) {
		const half = Math.round(Math.sqrt(1 - (j / (h + 0.5)) ** 2) * w);
		c.fillRect(x - half, y + j, half * 2 + 1, 1);
	}
}
