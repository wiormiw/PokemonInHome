import { type Bit, drawBits, stepBits } from './bits.ts';
import { drawTrainer, type Look } from './figures.ts';
import { calm, dot, hash, pen } from './pixels.ts';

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

	constructor(
		private readonly behind: HTMLCanvasElement,
		private readonly before: HTMLCanvasElement,
		private readonly other: Look
	) {}

	resize(width: number, height: number) {
		this.spots = spotsOf(height);
		this.cell = width < 700 ? 3 : 4;
		this.W = Math.ceil(width / this.cell);
		this.H = Math.ceil(height / this.cell);
		for (const canvas of [this.behind, this.before]) {
			canvas.width = this.W;
			canvas.height = this.H;
		}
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
		const wall = Math.round(H * (this.spots[1][1] - 0.08));
		dot(back, '#3a241b', 0, 0, W, wall);
		for (let y = wall, k = 0; y < H; y += 5 + k++) {
			dot(back, k % 2 ? '#a87446' : '#b27d4c', 0, y, W, 5 + k);
			dot(back, '#80552f', 0, y, W);
			for (let i = 0; i < 6; i++) dot(back, '#80552f', Math.floor(hash(i, k) * W), y, 1, 5 + k);
		}
		dot(back, '#241611', 0, wall - 3, W, 4);
		for (let x = 12; x < W; x += 46) {
			dot(back, '#241611', x, 0, 5, wall);
			const [lamp, high] = [x + 25, Math.round(wall * 0.78)];
			back.globalAlpha = 0.14 + 0.03 * Math.sin(clock * 3 + x);
			for (let r = 15; r > 4; r -= 4) dot(back, '#ffd98a', lamp - r, high - r, r * 2, r * 2);
			back.globalAlpha = 1;
			dot(back, '#fff0c0', lamp - 3, high - 4, 6, 9);
			dot(back, '#241611', lamp - 4, high - 6, 8, 2);
			dot(back, '#241611', lamp - 4, high + 5, 8, 2);
		}
		this.spots.forEach(([left, top], i) => {
			const [x, y] = [Math.round(left * W), Math.round(top * H)];
			for (let r = -8; r <= 8; r++) {
				const w = Math.round(Math.sqrt(81 - r * r) * 4.2);
				dot(back, i ? '#3f6f8c' : '#b5503f', x - w, y + r, w * 2);
			}
			const aside = (i ? 27 : -20) * (W < 200 ? 0.6 : 1);
			drawTrainer(back, Math.round(x + aside), y - 5, i === 1, i ? this.other : {});
		});
		front.clearRect(0, 0, W, H);
		drawBits(front, this.bits);
	}
}
