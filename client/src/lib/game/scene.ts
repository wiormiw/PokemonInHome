import { type Bit, curtains, drawBits, stepBits } from './bits.ts';
import type { Place } from './land.ts';
import { GROUND, lit, type Palette, palette, type Time } from './light.ts';
import { crown, DITHER, house, noise, pine, type Ramp, ramp, rock, trunk } from './nature.ts';
import { calm, dot, hash, type Ink, mix, pen, pick, sheet } from './pixels.ts';

const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

/** The place where a Pokémon stands in front of you: hills behind it, and grass or water before its feet. */
export class Scene {
	private readonly back: CanvasRenderingContext2D;
	private readonly front: CanvasRenderingContext2D;
	private sky = sheet(1, 1);
	/** Everything between the sky and the grass. It does not move, so it is painted one time. */
	private land = sheet(1, 1);
	private colors: Palette = palette('day', 'Meadow', false);
	private time: Time = 'day';
	private place: Place = 'Meadow';
	private aura = false;
	private clock = 0;
	private readonly pokes: { x: number; y: number; power: number }[] = [];
	private readonly bits: Bit[] = [];
	/** Each place is painted one time for a size of the window. It takes a quarter of a second, and that is a jump on the screen. */
	private readonly painted = new Map<string, [sky: OffscreenCanvasRenderingContext2D, land: OffscreenCanvasRenderingContext2D]>();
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
		this.painted.clear();
		this.paint();
		this.draw();
	}

	private paint() {
		const key = [this.place, this.time, this.aura].join();
		if (!this.painted.has(key)) {
			this.paintSky();
			this.paintLand();
			this.painted.set(key, [this.sky, this.land]);
		}
		[this.sky, this.land] = this.painted.get(key)!;
	}

	show(place: Place, time: Time, aura = false): Palette {
		Object.assign(this, { place, time, aura });
		this.colors = palette(time, place, aura);
		this.pokes.length = this.bits.length = 0;
		this.paint();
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
		const { grass } = this.colors;
		const { tall } = GROUND[place];
		back.drawImage(this.sky.canvas, 0, 0);
		if (place !== 'Cave') this.clouds();
		if (this.aura) curtains(back, W, H * 0.4, this.clock);
		back.drawImage(this.land.canvas, 0, 0);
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
			// The back wall, with cracks and a little light from below.
			const stone = ramp(mix(sky[3], '#8a80a0', 0.14));
			for (let y = 0; y < hz; y++)
				for (let x = 0; x < W; x++) {
					const v = noise(x / 11, y / 17) * 0.6 + noise(x / 4 + 7, y / 7) * 0.25 + (y / hz) * 0.3 + DITHER[(y & 3) * 4 + (x & 3)] * 0.1;
					if (v > 0.62) dot(c, stone[v > 0.8 ? 2 : 1], x, y);
				}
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

	private paintLand() {
		const { W, H, place, horizon: hz } = this;
		const { far, near, field, tree } = this.colors;
		const c = (this.land = sheet(W, H));
		const row = (gap: number, seed: number, paint: (x: number, luck: number, i: number) => void) => {
			for (let i = 0; i < W / gap + 2; i++) paint(Math.round(i * gap - gap / 2 + hash(i, seed) * gap * 0.6), hash(i, seed + 1), i);
		};
		this.hills(c, far, hz, 2, H * 0.035);
		if (place === 'Mountain') this.peaks(c);
		if (!this.wet) this.hills(c, near, hz + 2, 5, H * 0.02);

		if (place === 'Town') {
			const small = this.leaves(mix(tree, near, 0.35));
			row(24, 3, (x, luck) => c.drawImage(small.round[Math.floor(luck * 4)], x - 16, hz - 26));
			row(92, 7, (x, _, i) => house(c, c, x - 14, hz - 43, ['#c05a45', '#4a7f9e', '#7b9150'][i % 3], (hex) => this.light(hex), this.time));
		} else if (place === 'Meadow' || place === 'Forest') {
			// Far trees are nearly as pale as the hills.
			const [pale, dark] = [this.leaves(mix(tree, near, 0.5)), this.leaves(tree)];
			row(13, 3, (x, luck) => c.drawImage(luck > 0.6 ? pale.pines[Math.floor(luck * 9) % 3] : pale.round[Math.floor(luck * 7) % 4], x - 16, hz - (luck > 0.6 ? 34 : 25) + Math.round(luck * 4)));
			const wood = ramp(this.light('#6b4a34'));
			row(place === 'Forest' ? 21 : 47, 9, (x, luck, i) => {
				const isPine = hash(i, 12) > 0.5;
				trunk(c, x, hz + 3, 2, wood);
				c.drawImage(isPine ? dark.pines[i % 3] : dark.round[i % 4], x - 16, hz - (isPine ? 38 : 31) + Math.round(luck * 3));
			});
			if (place === 'Forest') row(64, 15, (x) => {
				// Near trees, so tall that one sees only the trunk and the lowest leaves.
				trunk(c, x, hz + 7, 5, wood, Math.round(hz * 0.5));
				for (const [a, b] of [[-26, 8], [6, 6], [-10, 16], [-14, -6]]) c.drawImage(dark.round[Math.abs(a) % 4], x + a, Math.round(hz * 0.5) - 14 + b);
			});
		} else if (place === 'Cave' || place === 'Mountain') {
			const stones = Array.from({ length: 3 }, (_, i) => rock(i, ramp(place === 'Cave' ? mix(near, '#8a80a0', 0.35) : this.light('#9b8a74'))));
			row(23, 5, (x, luck) => c.drawImage(stones[Math.floor(luck * 3)], x - 9, hz - 12 + Math.round(luck * 4)));
		}

		const inks = this.soft(field);
		for (let y = hz + 2; y < H; y++)
			for (let x = 0; x < W; x++) dot(c, inks[this.tone(x, y * 2.4, 22)], x, y);
	}

	private leaves(color: string) {
		const inks = ramp(color);
		return { round: Array.from({ length: 4 }, (_, i) => crown(i, inks)), pines: Array.from({ length: 3 }, (_, i) => pine(i, inks)) };
	}

	/** Three tones that are near each other, for big faces. */
	private soft = (color: string): Ramp => ramp(color).with(1, mix(color, '#1b3a4a', 0.13)).with(3, mix(color, '#fff3a8', 0.12)) as Ramp;
	private tone(x: number, y: number, wide: number) {
		const v = noise(x / wide, y / wide) * 0.7 + noise(x / 5 + 9, y / 5) * 0.3 + DITHER[(y & 3) * 4 + (x & 3)] * 0.14;
		return v < 0.4 ? 1 : v > 0.62 ? 3 : 2;
	}

	private hills(c: Ink, color: string, base: number, seed: number, big: number) {
		const inks = this.soft(color);
		const top = (x: number) => Math.round(base - big - Math.sin(x * 0.021 + seed) * big - Math.sin(x * 0.057 + seed * 2) * big * 0.4 - Math.sin(x * 0.13 + seed) * big * 0.12);
		for (let x = 0; x < this.W; x++) {
			const y0 = top(x);
			// The side that goes up to the right looks into the light.
			const slope = top(x - 4) - top(x + 4);
			for (let y = y0; y < base + 4; y++) {
				const deep = y - y0;
				const v = slope * 0.05 + 0.5 - deep * 0.02 + (noise(x / 9 + seed, y / 5) - 0.5) * 0.7 + DITHER[(y & 3) * 4 + (x & 3)] * 0.2;
				dot(c, deep < 1 ? inks[3] : inks[v > 0.66 ? 3 : v > 0.3 ? 2 : 1], x, y);
			}
		}
	}

	/** One side of each mountain is in the light, the other one in the shadow, and the snow lies on both. */
	private peaks(c: Ink) {
		const { horizon: hz, W } = this;
		const [stone, snow] = [ramp(this.light('#8d8794')), ramp(this.light('#e4ecf2'))];
		for (const [wide, seed, part] of [[62, 6, 0.24], [44, 2, 0.13]])
			for (let k = -1; k < W / wide + 1; k++) {
				const [tip, high] = [k * wide + wide / 2 + (hash(k, seed) - 0.5) * 16, hz * (part + hash(k, seed + 1) * 0.16)];
				const half = wide * 0.72;
				for (let x = Math.floor(tip - half); x <= tip + half; x++) {
					const h = Math.round((1 - Math.abs(x - tip) / half) * high + (noise(x / 4, seed + k * 3) - 0.5) * 7);
					for (let y = 0; y < h; y++) {
						const ridge = tip + (noise(y / 5, k + seed) - 0.5) * 14 + (h - y) * 0.12;
						const left = x < ridge;
						const grain = noise(x / 3 + y / 5, y / 4 + k) + DITHER[(y & 3) * 4 + (x & 3)] * 0.2;
						const white = y > high * 0.62 + noise(x / 4, seed) * high * 0.24;
						const tone = left ? (grain > 0.62 ? 4 : grain > 0.3 ? 3 : 2) : grain > 0.6 ? 2 : 1;
						dot(c, y === h - 1 ? (left ? (white ? snow : stone)[4] : stone[1]) : (white ? snow : stone)[tone], x, hz - y);
					}
				}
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

	private water(c: Ink, base: number, color: string, seed: number) {
		const { W, H, clock } = this;
		dot(c, color, 0, base, W, H - base);
		const [foam, light, dark] = [mix(color, '#ffffff', 0.5), mix(color, '#ffffff', 0.2), mix(color, '#12305a', 0.2)];
		// The edge of a wave goes up and down, with a light line and a dark one under it.
		for (let x = 0; x < W; x++) {
			const up = Math.round((Math.sin(x * 0.07 + clock * 1.1 + seed * 5) + Math.sin(x * 0.17 - clock * 0.7)) * 0.9 * seed);
			dot(c, color, x, base - 2 + up, 1, 4);
			dot(c, foam, x, base - 2 + up);
			dot(c, light, x, base - 1 + up, 1, 2);
		}
		for (let i = 0; i < W / 5; i++) {
			const [x, y, w] = [Math.round((hash(i, seed * 9) * W + Math.sin(clock * 0.8 + i) * 5 + W) % W), base + 4 + Math.round(hash(i, 3 + seed) * 20), Math.floor(4 + hash(i, 5) * 9)];
			dot(c, i % 3 ? dark : light, x, y, w);
			if (!(i % 6)) dot(c, foam, x + 2, y - 1, w >> 1);
		}
	}

	private blades(c: Ink, row: number, base: number, tall: number) {
		const { clock, W } = this;
		const gap = row > 3 ? 3 : 2;
		const color = this.colors.grass[row];
		dot(c, color, 0, base, W, this.H - base);
		const tips: number[] = [];
		const roots: number[] = [];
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
			const luck = hash(i, row + 40);
			if (luck > 0.45) tips.push(x + bend, base - h, s, x + bend * 0.4, base - s * 2, s * 0.6);
			else roots.push(x + 1, base - s * 0.8, s + tall * 0.3);
		}
		// All of one color together, because each change of color costs time.
		c.fillStyle = mix(color, '#12303a', 0.24);
		for (let i = 0; i < roots.length; i += 3) c.fillRect(Math.round(roots[i]), Math.round(roots[i + 1]), 1, Math.ceil(roots[i + 2]));
		c.fillStyle = mix(color, '#fff3a8', this.place === 'Cave' || this.time === 'night' ? 0.09 : this.time === 'dusk' ? 0.16 : 0.26);
		for (let i = 0; i < tips.length; i += 3) c.fillRect(Math.round(tips[i]), Math.round(tips[i + 1]), 1, Math.ceil(tips[i + 2]));
	}
}
