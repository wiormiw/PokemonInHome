import { type Bit, curtains, drawBits, stepBits } from './bits.ts';
import { cornerOf } from './camera.ts';
import { COLORS, TRAINER } from './figures.ts';
import { deepColor, paintGround } from './ground.ts';
import type { Spot } from './land.ts';
import { lit, type Time } from './light.ts';
import { calm, dot, hash, type Ink, mix, pen, sheet } from './pixels.ts';
import { TILE, type Walk } from './walk.ts';

const EYES = '#ffe98a';
/** The lights that show the way to a legend. */
export type Omen = { lights: [number, number][]; i: number; since: number };

/** Draws the map around the trainer. */
export class MapView {
	private readonly c: CanvasRenderingContext2D;
	private readonly dark = sheet(1, 1);
	private pictures!: ReturnType<typeof paintGround>;
	private time: Time = 'day';
	readonly bits: Bit[] = [];
	/** The corner of the map that is at the corner of the screen. */
	corner = { x: 0, y: 0 };
	zoom = 3;
	clock = 0;
	/** The sound that the player bumped into. It moves more. */
	target?: Spot;
	omen?: Omen;

	constructor(
		readonly canvas: HTMLCanvasElement,
		public walk: Walk
	) {
		this.c = pen(canvas);
	}

	show(walk: Walk, time: Time) {
		this.walk = walk;
		this.time = time;
		this.pictures = paintGround(walk.land, time);
	}

	resize(width: number, height: number) {
		this.zoom = width < 700 ? 2.5 : 3;
		this.canvas.width = Math.ceil(width / this.zoom);
		this.canvas.height = Math.ceil(height / this.zoom);
	}

	/** From a point on the screen to a point on the map. */
	pointAt(x: number, y: number): [number, number] {
		return [x / this.zoom + this.corner.x, y / this.zoom + this.corner.y];
	}

	onScreen(x: number, y: number): [number, number] {
		return [(x - this.corner.x) * this.zoom, (y - this.corner.y) * this.zoom];
	}

	near(spot: Spot) {
		const { me } = this.walk;
		return Math.abs(spot.x - me.x) < this.canvas.width / 2 && Math.abs(spot.y - me.y) < this.canvas.height * 0.4;
	}

	step(dt: number) {
		this.clock += dt;
		stepBits(this.bits, dt, 60);
	}

	draw() {
		const { c, clock, walk, omen } = this;
		const { land, me } = walk;
		const { width: w, height: h } = this.canvas;
		const { x: cx, y: cy } = (this.corner = cornerOf(me, { width: land.cols * TILE, height: land.rows * TILE }, this.canvas, this.zoom));

		dot(c, this.light(deepColor(land.region)), 0, 0, w, h);
		this.picture(this.pictures.ground, cx, cy, w, h);
		this.waves(cx, cy, w, h);
		const spots = omen ? [] : land.spots.filter((spot) => Math.abs(spot.x - cx - w / 2) < w && Math.abs(spot.y - cy - h / 2) < h);
		for (const spot of spots) if (spot.y <= me.y) this.spot(spot, spot.x - cx, spot.y - cy);
		this.trainer(me.x - cx, me.y - cy);
		for (const spot of spots) if (spot.y > me.y) this.spot(spot, spot.x - cx, spot.y - cy);
		this.picture(this.pictures.tops, cx, cy, w, h);

		if (land.dark) {
			this.lamp(w, h, me.x - cx, me.y - cy);
			this.daylight(cx, cy);
			for (const spot of spots) if (this.looks(spot)) this.eyes(spot.x - cx, spot.y - cy);
		}
		if (omen) this.lights(omen, cx, cy, w, h);
		const goal = walk.path.at(-1);
		if (goal) {
			const r = 4 + Math.round(Math.sin(clock * 6));
			for (const [a, b] of [[-r, 0], [r, 0], [0, -r], [0, r]]) dot(c, '#ffd23f', goal[0] - cx + a - 1, goal[1] - cy + b - 1, 2, 2);
		}
		drawBits(c, this.bits);
		if (this.target) {
			const [x, y] = [Math.round(me.x - cx), Math.round(me.y - cy) - 31];
			dot(c, '#10261f', x - 5, y, 10, 12);
			dot(c, '#ffd23f', x - 1, y + 2, 2, 5);
			dot(c, '#ffd23f', x - 1, y + 8, 2, 2);
		}
	}

	/** Above and below the map its last row goes on, so the edge of the world is more of the same trees. */
	private picture(from: CanvasImageSource, cx: number, cy: number, w: number, h: number) {
		const end = this.walk.land.rows * TILE;
		this.c.drawImage(from, cx, cy, w, h, 0, 0, w, h);
		for (let y = -TILE; y > cy - TILE; y -= TILE) this.c.drawImage(from, cx, 0, w, TILE, 0, y - cy, w, TILE);
		for (let y = end; y < cy + h; y += TILE) this.c.drawImage(from, cx, end - TILE, w, TILE, 0, y - cy, w, TILE);
	}

	private light(color: string) {
		return lit(color, this.time);
	}

	private waves(cx: number, cy: number, w: number, h: number) {
		const { cols, tiles } = this.walk.land;
		for (let ty = cy >> 4; ty <= (cy + h) >> 4; ty++)
			for (let tx = cx >> 4; tx <= (cx + w) >> 4 && tx < cols; tx++) {
				const kind = tiles[ty * cols + tx]?.kind;
				const k = hash(tx, ty);
				if ((kind !== 'deep' && kind !== 'shallow') || k >= 0.4) continue;
				dot(this.c, this.light(kind === 'deep' ? '#69b0d6' : '#b4e6ee'), tx * TILE - cx + Math.round(Math.sin(this.clock + k * 30) * 3 + k * 20), ty * TILE - cy + Math.floor(k * 30), 5, 1);
			}
	}

	private trainer(cx: number, cy: number) {
		const { c, walk, clock } = this;
		const { facing, stride } = walk;
		const kind = walk.tile.kind;
		const rows = TRAINER[facing === 'left' || facing === 'right' ? 'side' : facing];
		const step = Math.sin(stride * 11);
		const going = stride > 0;
		const bob = going && Math.abs(step) > 0.6 ? 1 : 0;
		const x0 = Math.round(cx - 6);
		const figure = (many: number, top: number) =>
			rows.slice(0, many).forEach((row, y) =>
				[...row].forEach((letter, x) => {
					const ink = COLORS[letter];
					if (ink) dot(c, this.time === 'night' ? mix(ink, '#08182c', 0.25) : ink, x0 + (facing === 'left' ? 11 - x : x), top + y);
				})
			);

		if (kind === 'deep') {
			const up = calm ? 0 : Math.round(Math.sin(clock * 2.2));
			const y = Math.round(cy);
			dot(c, this.light('#bfe6f2'), x0 - 9, y + 4, 30, 1);
			dot(c, this.light('#bfe6f2'), x0 - 5, y + 6, 22, 1);
			figure(10, y + up - 14);
			for (let j = 0; j < 7; j++) {
				const w = 28 - j * 2 - (j > 4 ? 3 : 0);
				dot(c, this.light(j === 0 ? '#e0b277' : j < 4 ? '#a5673a' : '#7c4a29'), x0 + 6 - (w >> 1), y + up - 4 + j, w, 1);
			}
			return;
		}
		const y0 = Math.round(cy - 15) - bob;
		if (kind === 'shallow') {
			figure(10, y0 + 4);
			dot(c, '#e9fbff', x0 - 1, y0 + 14, 14, 1);
			return;
		}
		dot(c, 'rgb(0 0 0 / .22)', x0 + 1, Math.round(cy) - 1, 10, 2);
		dot(c, '#23262e', x0 + 3, y0 + 12, 2, going && step > 0 ? 2 : 3 + bob);
		dot(c, '#23262e', x0 + 7, y0 + 12, 2, going && step < 0 ? 2 : 3 + bob);
		figure(12, y0);
	}

	/** Eyes blink. */
	private looks(spot: Spot) {
		return (this.clock + spot.seed) % 2.6 > 0.2;
	}

	private eyes(x: number, y: number, shake = 0) {
		for (const a of [-3, 2]) dot(this.c, EYES, Math.round(x) + a + shake, Math.round(y) - 4, 2, 2);
	}

	private spot(spot: Spot, X: number, Y: number) {
		const { c, clock } = this;
		const near = spot === this.target ? 2.2 : 1;
		const shake = calm ? 0 : Math.sin(clock * 13 * near + spot.seed) * Math.max(0, Math.sin(clock * 1.9 + spot.seed)) * 2.4 * near;
		const [x, y] = [Math.round(X), Math.round(Y)];

		if (spot.place === 'Shore') {
			for (let i = 0; i < 2; i++) {
				const k = (clock * 0.7 + i * 0.5 + spot.seed) % 1;
				const w = 3 + k * 9;
				c.globalAlpha = 1 - k;
				dot(c, '#ffffff', x - w, y, 3, 1);
				dot(c, '#ffffff', x + w - 3, y, 3, 1);
				dot(c, '#ffffff', x - w * 0.6, y - w * 0.35, w * 1.2, 1);
				dot(c, '#ffffff', x - w * 0.6, y + w * 0.35, w * 1.2, 1);
			}
			c.globalAlpha = 1;
			if (Math.sin(clock * 2 + spot.seed) > 0) dot(c, this.light('#1d5b80'), x - 3, y - 1, 6, 2);
		} else if (spot.place === 'Sea') {
			const sx = x + (calm ? 0 : Math.round(Math.sin(clock * 0.8 + spot.seed) * 5));
			const shadow = this.light('#1c4f74');
			[12, 20, 25, 28, 28, 26, 21, 13].forEach((w, i) => dot(c, shadow, sx - (w >> 1), y + i - 4, w, 1));
			dot(c, shadow, sx + 12, y - 4, 5, 3);
			dot(c, shadow, sx + 12, y + 1, 5, 3);
			if (Math.sin(clock * 1.1 + spot.seed) > -0.2) {
				for (let j = 0; j < 7; j++) dot(c, this.light('#24323f'), sx - 3 + (j >> 1), y - 4 - j + Math.round(shake * 0.3), 7 - j, 1);
				dot(c, this.light('#e3f6fb'), sx - 6, y - 3, 13, 1);
			}
		} else if (spot.place === 'Cave') {
			dot(c, '#0b0a12', x - 7, y - 7, 14, 10);
			dot(c, '#0b0a12', x - 5, y - 9, 10, 13);
			if (this.looks(spot)) this.eyes(x, y, shake);
		} else if (spot.place === 'Mountain') {
			for (const [a, b, w] of [[-6, 0, 5], [1, 1, 6], [-2, -4, 5]]) {
				dot(c, this.light('#6f5f4c'), x + a, y + b, w, 4);
				dot(c, this.light('#9a8871'), x + a + Math.round(shake * 0.6), y + b - 1, w, 3);
			}
		} else {
			const leaves = { Town: ['#4f9a4a', '#2f6f38'], Forest: ['#7cbf5a', '#1f5530'], Meadow: ['#3f8a3c', '#246030'] }[spot.place].map((one) => this.light(one));
			const lean = Math.round(shake);
			for (const [a, b] of [[-9, -2], [-3, -3], [3, -2], [-7, 3], [-1, 4], [4, 3]])
				for (let i = 0; i < 9; i++) {
					const h = 5 + ((i * 5) % 4);
					dot(c, leaves[(i + 1) % 2], x + a + i, y + b - (h >> 1), 1, (h >> 1) + 1);
					dot(c, leaves[(i + 1) % 2], x + a + i + lean, y + b - h, 1, h - (h >> 1));
				}
		}
		if (!calm && Math.random() < 0.02 * near) {
			const color = spot.place === 'Shore' || spot.place === 'Sea' ? '#ffffff' : spot.place === 'Mountain' || spot.place === 'Cave' ? '#c9b48e' : '#bfe08a';
			this.bits.push({ x: x + Math.random() * 8 - 4, y: y - 5, vx: Math.random() * 24 - 12, vy: -24, life: 0.7, size: 1, color });
		}
	}

	/** In the cave there is only the light of a lamp. The eyes in the dark are drawn after it. */
	private lamp(w: number, h: number, x: number, y: number) {
		const c: Ink = this.dark;
		// A new size also clears the canvas.
		c.canvas.width = w;
		c.canvas.height = h;
		dot(c, 'rgb(9 8 14 / .93)', 0, 0, w, h);
		c.globalCompositeOperation = 'destination-out';
		for (const r of [66, 52, 40, 28]) {
			const R = r + (calm ? 0 : Math.sin(this.clock * 5 + r) * 1.2);
			for (let b = -r; b <= r; b += 2) {
				const a = Math.sqrt(Math.max(0, R * R - b * b));
				dot(c, 'rgb(0 0 0 / .42)', Math.round(x - a), Math.round(y - 6 + b), Math.round(a * 2), 2);
			}
		}
		this.c.drawImage(c.canvas, 0, 0);
	}

	/** Daylight falls in at the way out, so it can be seen before the lamp reaches it. */
	private daylight(cx: number, cy: number) {
		const [ex, ey] = this.walk.land.exit!;
		const [X, Y] = [Math.round((ex + 0.5) * TILE - cx), (ey + 1) * TILE - cy];
		const color = this.time === 'night' ? '#9fc0ea' : this.time === 'dusk' ? '#ffb98a' : '#fff3c4';
		for (const [wide, tall, a] of [[62, 92, 0.1], [48, 70, 0.12], [34, 48, 0.16], [24, 24, 0.3]]) {
			this.c.globalAlpha = a * (this.time === 'night' ? 0.5 : 1);
			for (let j = 0; j < tall; j += 2) {
				const w = Math.round(wide * (0.45 + (0.55 * j) / tall));
				dot(this.c, color, X - (w >> 1), Y - j - 2, w, 2);
			}
		}
		this.c.globalAlpha = 1;
	}

	private lights(omen: Omen, cx: number, cy: number, w: number, h: number) {
		const { c, clock } = this;
		c.globalAlpha = 0.4 * (calm ? 1 : Math.min(1, (clock - omen.since) / 1.6));
		dot(c, '#0a2230', 0, 0, w, h);
		c.globalAlpha = 1;
		curtains(c, w, h * 0.45, clock);
		omen.lights.forEach(([x, y], i) => {
			if (i < omen.i || i > omen.i + 1) return;
			const [X, Y] = [Math.round(x - cx), Math.round(y - cy)];
			const next = i === omen.i;
			const r = (next ? 5 : 2) + Math.round(Math.sin(clock * 4 + i));
			if (next) {
				c.globalAlpha = 0.16;
				for (const a of i === omen.lights.length - 1 ? [15, 9, 4] : [6, 3]) dot(c, '#ffe9a8', X - a, 0, a * 2, Y);
				c.globalAlpha = 1;
			}
			dot(c, '#fff6d0', X - r, Y - 1, r * 2, 2);
			dot(c, '#fff6d0', X - 1, Y - r, 2, r * 2);
		});
	}
}
