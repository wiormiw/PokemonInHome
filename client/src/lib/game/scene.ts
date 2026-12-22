import { type Bit, curtains, drawBits, stepBits } from './bits.ts';
import type { Place } from './land.ts';
import { GROUND, lit, type Palette, palette, type Time } from './light.ts';
import { calm, dot, hash, type Ink, mix, pen, pick, sheet } from './pixels.ts';

const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

/** The place where a Pokémon stands in front of you: hills behind it, and grass or water before its feet. */
export class Scene {
	private readonly back: CanvasRenderingContext2D;
	private readonly front: CanvasRenderingContext2D;
	private sky = sheet(1, 1);
	private colors: Palette = palette('day', 'Meadow', false);
	private time: Time = 'day';
	private place: Place = 'Meadow';
	private aura = false;
	private clock = 0;
	private readonly pokes: { x: number; y: number; power: number }[] = [];
	private readonly bits: Bit[] = [];
	W = 1;
	H = 1;
	/** Screen pixels for one pixel of the picture. */
	cell = 4;

	constructor(
		readonly behind: HTMLCanvasElement,
		readonly before: HTMLCanvasElement
	) {
		this.back = pen(behind);
		this.front = pen(before);
	}

	get feet() {
		return Math.round(this.H * 0.685);
	}
	private get horizon() {
		return Math.round(this.H * 0.54);
	}
	private get wet() {
		return this.place === 'Shore' || this.place === 'Sea';
	}

	resize(width: number, height: number) {
		this.cell = width < 700 ? 3 : 4;
		this.W = Math.ceil(width / this.cell);
		this.H = Math.ceil(height / this.cell);
		for (const canvas of [this.behind, this.before]) {
			canvas.width = this.W;
			canvas.height = this.H;
		}
		this.paintSky();
		this.draw();
	}

	show(place: Place, time: Time, aura = false): Palette {
		Object.assign(this, { place, time, aura });
		this.colors = palette(time, place, aura);
		this.pokes.length = this.bits.length = 0;
		this.paintSky();
		this.draw();
		return this.colors;
	}

	/** Pushes the grass apart, for example at the feet of the Pokémon. */
	poke(power: number, x = this.W / 2, y = this.feet + 8) {
		if (this.pokes.length < 12) this.pokes.push({ x, y, power });
	}

	burst(many: number, { x = this.W / 2, y = this.feet, color }: { x?: number; y?: number; color?: string } = {}) {
		for (let i = 0; i < many; i++)
			this.bits.push({
				x, y, vx: (Math.random() - 0.5) * 50, vy: -20 - Math.random() * 45, life: 1.4, size: Math.random() > 0.7 ? 2 : 1,
				color: color ?? (this.wet ? '#ffffff' : pick([this.colors.grass[0], this.colors.orb, '#ffd23f']))
			});
	}

	/** A ring of little stars around a shiny one. */
	glitter() {
		for (let k = 0; k < 12; k++) {
			const turn = (k / 12) * Math.PI * 2;
			this.bits.push({ x: this.W / 2 + Math.cos(turn) * 12, y: this.feet - 22 + Math.sin(turn) * 10, vx: Math.cos(turn) * 34, vy: Math.sin(turn) * 26 - 16, life: 1.1, size: k % 2 ? 2 : 1, color: k % 3 ? '#fff6c8' : '#ffffff' });
		}
	}

	/** A finger or a mouse goes through the grass. */
	touch(x: number, y: number, firm: boolean) {
		const [px, py] = [x / this.cell, y / this.cell];
		if (calm || py < this.horizon) return;
		this.poke(firm ? 1.3 : 0.45, px, py + 6);
		if (firm) this.burst(7, { x: px, y: py });
	}

	step(dt: number) {
		this.clock += dt;
		for (let i = this.pokes.length; i--; ) if ((this.pokes[i].power *= 1 - dt * 3.2) < 0.04) this.pokes.splice(i, 1);
		stepBits(this.bits, dt, 55, 1);
		if (this.bits.length < 14 && Math.random() < dt * 2)
			this.bits.push({ x: Math.random() * this.W, y: this.H * (0.5 + Math.random() * 0.3), vx: 6 - Math.random() * 12, vy: -12, life: 1.6, size: 1, color: this.time === 'night' ? '#ffe98a' : this.colors.orb });
	}

	draw() {
		const { back, front, W, H, place, horizon: hz, feet } = this;
		const { far, near, field, grass } = this.colors;
		const { tall } = GROUND[place];
		back.drawImage(this.sky.canvas, 0, 0);
		if (place !== 'Cave') this.clouds();
		if (this.aura) curtains(back, W, H * 0.4, this.clock);
		this.hills(far, hz, 2, H * 0.035);
		if (place === 'Mountain') this.peaks();
		if (!this.wet) this.hills(near, hz + 2, 5, H * 0.02);
		if (place === 'Town') this.houses();
		else if (place === 'Meadow' || place === 'Forest') this.trees();
		if (place === 'Forest') this.trunks();
		dot(back, field, 0, hz + 2, W, H - hz);
		front.clearRect(0, 0, W, H);
		const [middle, low, bottom] = [0.62, 0.79, 0.9].map((part) => Math.round(H * part));
		if (this.wet) {
			this.water(back, hz + 2, grass[0], 0.5);
			this.water(back, middle, grass[1], 0.65);
			this.water(front, feet - 3, grass[2], 1);
			this.water(front, low, grass[3], 1.25);
		} else {
			this.blades(back, 0, hz + 9, 6 * tall);
			this.blades(back, 1, middle, 8 * tall);
			this.blades(back, 2, feet - 2, 9 * tall);
			this.blades(front, 3, feet + 9, 11 * tall);
			this.blades(front, 4, low, 17 * tall);
		}
		if (place === 'Sea') this.water(front, bottom, grass[4], 1.6);
		else this.blades(front, 5, bottom, 22 * tall);
		drawBits(front, this.bits);
	}

	private light(color: string) {
		return lit(color, this.time);
	}

	private paintSky() {
		const { W, H, time, horizon: hz } = this;
		const { sky, orb } = this.colors;
		const c = (this.sky = sheet(W, H));
		for (let y = 0; y < hz; y++)
			for (let x = 0; x < W; x++) {
				const at = (y / hz) * 4;
				const i = Math.min(3, Math.floor(at));
				dot(c, sky[(at - i - 0.5) * 2.2 + 0.5 > (BAYER[(y % 4) * 4 + (x % 4)] + 0.5) / 16 ? i + 1 : i], x, y);
			}
		if (this.place === 'Cave') {
			for (let x = 0; x < W; x++) dot(c, '#0d0c13', x, 0, 1, 3 + Math.abs(Math.sin(x * 0.19) * 9 * hash(Math.floor(x / 17))) + hash(x) * 3);
			return;
		}
		if (time === 'night' || this.aura) for (let i = 0; i < W * 0.5; i++) dot(c, i % 5 ? '#7fa3bd' : '#f3f1d6', Math.floor(hash(i) * W), Math.floor(hash(i, 3) * hz * 0.8));
		const low = time === 'dawn' || time === 'dusk';
		const r = low ? 13 : 8;
		const [cx, cy] = [Math.round(W * 0.78), Math.round(hz * (low ? 0.84 : 0.74))];
		// At night a second circle cuts the crescent out.
		for (let y = -r; y <= r; y++)
			for (let x = -r; x <= r; x++) if (x * x + y * y <= r * r && !(time === 'night' && (x - 4) ** 2 + (y + 3) ** 2 <= 40)) dot(c, orb, cx + x, cy + y);
	}

	private hills(color: string, base: number, seed: number, big: number) {
		for (let x = 0; x < this.W; x++) {
			const y = Math.round(base - big - Math.sin(x * 0.021 + seed) * big - Math.sin(x * 0.057 + seed * 2) * big * 0.4 - Math.sin(x * 0.13 + seed) * big * 0.12);
			dot(this.back, color, x, y, 1, this.H - y);
		}
	}

	private clouds() {
		const { back, W, clock } = this;
		const night = this.time === 'night';
		const color = night ? '#1b3a59' : this.colors.sky[4];
		back.globalAlpha = night ? 1 : 0.8;
		for (let i = 0; i < 5; i++) {
			const span = W + 90;
			const x = Math.round((((hash(i, 9) * span - clock * (0.7 + i * 0.15)) % span) + span) % span) - 60;
			const y = Math.round(this.horizon * (0.62 + hash(i, 4) * 0.22));
			const w = 22 + Math.floor(hash(i, 5) * 26);
			dot(back, color, x, y, w, 3);
			dot(back, color, x + 5, y - 2, w - 13, 2);
			dot(back, color, x + 9, y - 4, Math.max(4, w - 24), 2);
			dot(back, color, x - 4, y + 2, w + 9, 1);
		}
		back.globalAlpha = 1;
	}

	private houses() {
		const { back, horizon } = this;
		const glass = this.time === 'day' || this.time === 'dawn' ? this.light('#54788a') : '#ffd873';
		for (let i = 0; i < this.W / 34 + 2; i++) {
			const [x, w, h, b] = [Math.round(i * 34 - 20 + hash(i) * 8), 18 + Math.floor(hash(i, 1) * 8), 11 + Math.floor(hash(i, 2) * 6), horizon + 2];
			dot(back, this.light(['#e6d8bb', '#cfdcd8', '#e3c7b0'][i % 3]), x, b - h, w, h);
			for (let y = 0; y < 6; y++) dot(back, this.light(['#b5503f', '#3f6f8c', '#6b7f4a'][i % 3]), x - 2 + y, b - h - y, w + 4 - y * 2, 1);
			dot(back, glass, x + 3, b - h + 4, 3, 3);
			dot(back, glass, x + w - 6, b - h + 4, 3, 3);
		}
	}

	private trunks() {
		const { back, horizon } = this;
		for (let i = 0; i < this.W / 27 + 2; i++) {
			const x = Math.round(i * 27 - 14 + hash(i, 7) * 12);
			const top = Math.round(horizon * 0.66);
			dot(back, this.light('#4a3b2c'), x - 1, top, 7, horizon - top + 5);
			const r = 13 + Math.floor(hash(i, 8) * 5);
			for (let y = -r; y <= r; y++) {
				const w = Math.round(Math.sqrt(r * r - y * y) * 1.4 + hash(i, y) * 3);
				dot(back, this.light(i % 2 ? '#2f6a40' : '#285d3a'), x + 2 - w, top + y, w * 2, 1);
			}
		}
	}

	private peaks() {
		const { back, horizon: hz } = this;
		for (let x = 0; x < this.W; x++) {
			const u = x / 46;
			const k = Math.floor(u);
			const h = (1 - Math.abs(u - k - 0.5) * 2) * hz * (0.16 + hash(k, 6) * 0.16) + hash(x + 9) * 2;
			dot(back, this.light('#8d8794'), x, hz - h, 1, h + 2);
			if (h > hz * 0.19) dot(back, this.light('#f1f4f5'), x, hz - h, 1, 3 + hash(x) * 3);
		}
	}

	private trees() {
		const { back, horizon } = this;
		const { tree } = this.colors;
		for (let i = 0; i < this.W / 9 + 2; i++) {
			const [x, h, b] = [Math.round(i * 9 - 9 + hash(i) * 6), 8 + Math.floor(hash(i, 1) * 13), horizon + 2];
			if (hash(i, 2) > 0.45) {
				for (let y = 0; y < h; y++) {
					const w = Math.floor(1 + (y * 0.42 + (y % 4)) * 0.7);
					dot(back, tree, x - w, b - h + y, w * 2 + 1, 1);
				}
			} else {
				const r = Math.floor(h * 0.45);
				for (let y = -r; y <= r; y++) {
					const w = Math.round(Math.sqrt(r * r - y * y));
					dot(back, tree, x - w, b - h + r + y, w * 2 + 1, 1);
				}
				dot(back, tree, x, b - r, 1, r);
			}
		}
		dot(back, tree, 0, horizon - 1, this.W, 4);
	}

	private water(c: Ink, base: number, color: string, seed: number) {
		dot(c, color, 0, base, this.W, this.H - base);
		const foam = mix(color, '#ffffff', 0.35);
		for (let i = 0; i < this.W / 14; i++)
			dot(c, foam, Math.round((hash(i, seed * 9) * this.W + Math.sin(this.clock * 0.8 + i) * 5 + this.W) % this.W), base + 1 + Math.round(hash(i, 3 + seed) * 14), Math.floor(4 + hash(i, 5) * 7), 1);
	}

	private blades(c: Ink, row: number, base: number, tall: number) {
		const { clock, W } = this;
		const gap = row > 3 ? 3 : 2;
		dot(c, this.colors.grass[row], 0, base, W, this.H - base);
		for (let i = -8; i < W / gap + 8; i++) {
			const x = i * gap + hash(i, row);
			const h = tall * (0.55 + hash(i, row + 20) * 0.6);
			let bend = calm ? 1 : (Math.sin(clock * 1.5 + i * 0.16 + row) + Math.sin(clock * 0.6 + i * 0.05) * 1.3) * h * 0.13;
			for (const one of this.pokes) {
				const d = x - one.x;
				if (Math.abs(d) < 20 && Math.abs(base - one.y) < 34) bend += Math.sign(d || 1) * (1 - Math.abs(d) / 20) * one.power * h * 0.7;
			}
			const s = h / 3 + 1;
			c.fillRect(Math.round(x), Math.round(base - s), 2, Math.ceil(s) + 1);
			c.fillRect(Math.round(x + bend * 0.4), Math.round(base - s * 2), h > 12 ? 2 : 1, Math.ceil(s) + 1);
			c.fillRect(Math.round(x + bend), Math.round(base - h), 1, Math.ceil(s) + 1);
		}
	}
}
