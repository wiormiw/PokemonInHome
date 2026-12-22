import { type Bit, curtains, drawBits, stepBits } from './bits.ts';
import { drawBoat, drawOars, paintBoat } from './boat.ts';
import { cornerOf } from './camera.ts';
import { deepColor, paintGround } from './ground.ts';
import type { Land, Spot } from './land.ts';
import { lit, type Time } from './light.ts';
import { calm, disc, dot, hash, type Ink, pen, sheet } from './pixels.ts';
import type { Facing } from './tailor.ts';
import { drawTrainer, lookOf, type Pose } from './trainer.ts';
import { TILE, type Walk } from './walk.ts';

const EYES = '#ffe98a';
/** The lights that show the way to a legend. */
export type Omen = { lights: [number, number][]; i: number; since: number };

const WAYS: Record<Facing, [number, number]> = { up: [0, -1], down: [0, 1], left: [-1, 0], right: [1, 0] };

/** Draws the map around the trainer. */
export class MapView {
	private readonly c: CanvasRenderingContext2D;
	private readonly dark = sheet(1, 1);
	private hole?: OffscreenCanvas;
	private pictures!: ReturnType<typeof paintGround>;
	/** The outside and the cave of the region, so the second visit does not paint them again. */
	private readonly painted = new Map<Land, { time: Time; pictures: ReturnType<typeof paintGround> }>();
	private readonly boats = new Map<string, ReturnType<typeof paintBoat>>();
	private strides = 0;
	private time: Time = 'day';
	readonly bits: Bit[] = [];
	/** The corner of the map that is at the corner of the screen. */
	corner = { x: 0, y: 0 };
	zoom = 3;
	clock = 0;
	/** The sound that the player bumped into. It moves more. */
	target?: Spot;
	omen?: Omen;
	look = lookOf();

	constructor(
		readonly canvas: HTMLCanvasElement,
		public walk: Walk
	) {
		this.c = pen(canvas);
	}

	show(walk: Walk, time: Time) {
		this.walk = walk;
		this.time = time;
		this.strides = 0;
		this.pictures = this.paint(walk.land, time);
	}

	/** Paints a map before somebody goes there, or gives back the one that is ready. */
	paint(land: Land, time: Time) {
		const ready = this.painted.get(land);
		if (ready?.time === time) return ready.pictures;
		for (const old of this.painted.keys()) if (old.region !== land.region) this.painted.delete(old);
		const pictures = paintGround(land, time);
		this.painted.set(land, { time, pictures });
		return pictures;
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
		// Something flies up each time that a foot or a hand comes down.
		const strides = Math.floor(this.walk.stride * 2);
		if (strides !== this.strides && strides && !calm) this.kick();
		this.strides = strides;
	}

	private kick() {
		const { me, move, facing, tile } = this.walk;
		if (move !== 'run' && move !== 'swim') return;
		const [a, b] = WAYS[facing];
		const color = this.light(move === 'swim' ? '#f2fdff' : tile.kind === 'tuft' ? '#bfe08a' : tile.place === 'Meadow' || tile.place === 'Forest' || tile.place === 'Town' ? '#cfe0a0' : '#f0e2bc');
		for (let i = 0; i < 4; i++)
			this.bits.push({ x: me.x - a * (move === 'swim' ? 14 : 4) + Math.random() * 8 - 4, y: me.y - b * (move === 'swim' ? 10 : 3), vx: -a * 22 + Math.random() * 20 - 10, vy: -14 - Math.random() * 16, life: 0.42, size: move === 'run' && i < 2 ? 2 : 1, color });
	}

	draw() {
		const { c, clock, walk, omen } = this;
		const { land, me } = walk;
		const { width: w, height: h } = this.canvas;
		const { x: cx, y: cy } = (this.corner = cornerOf(me, { width: land.cols * TILE, height: land.rows * TILE }, this.canvas, this.zoom));

		dot(c, this.light(deepColor(land.region)), 0, 0, w, h);
		this.picture(this.pictures.ground, cx, cy, w, h);
		this.waves(cx, cy, w, h);
		if (land.mouth) this.torches((land.mouth[0] + 0.5) * TILE - cx, (land.mouth[1] - 1) * TILE - cy);
		const spots = omen ? [] : land.spots.filter((spot) => Math.abs(spot.x - cx - w / 2) < w && Math.abs(spot.y - cy - h / 2) < h);
		// A shadow in the deep water is below the boat, also when it is nearer.
		const isBelow = (spot: Spot) => spot.place === 'Sea' || spot.y <= me.y;
		for (const spot of spots) if (isBelow(spot)) this.spot(spot, spot.x - cx, spot.y - cy);
		this.trainer(me.x - cx, me.y - cy);
		for (const spot of spots) if (!isBelow(spot)) this.spot(spot, spot.x - cx, spot.y - cy);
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
			const [x, y] = [Math.round(me.x - cx), Math.round(me.y - cy) - 44];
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
		const { c, walk, clock, look } = this;
		const { facing, stride, move } = walk;
		const { kind } = walk.tile;
		const [x, y] = [Math.round(cx), Math.round(cy)];
		const night = this.time === 'night';
		const { dark, mouth } = walk.land;
		const pose: Pose = { facing, move, lamp: dark, time: stride || (calm || move === 'row' ? 0 : move === 'float' ? clock * 0.5 : clock), night };

		if (kind === 'deep') return this.boat(x, y, pose);
		if (kind === 'shallow') {
			this.wake(x, y, stride > 0, 7, 8);
			const [a, b] = WAYS[facing];
			// The feet kick up foam behind. Who comes nearer hides it with the head.
			const foam = () => {
				if (!stride || calm) return;
				for (let i = 0; i < 4; i++) {
					const beat = Math.sin(stride * Math.PI * 4 + i * 1.6);
					const out = (i - 1.5) * 4;
					dot(c, this.light('#f2fdff'), Math.round(x - a * (12 + i * 2) + b * out), Math.round(y - 1 - b * (b > 0 ? 13 : 9) - Math.max(0, beat) * 4 + a * (i % 2)), 2, 2);
				}
			};
			if (b > 0) foam();
			// The body shows through the water, and only the head, the shoulders and the arms are above it.
			c.globalAlpha = 0.45;
			drawTrainer(c, look, x, y + 9, pose);
			c.globalAlpha = 1;
			drawTrainer(c, look, x, y + 9, { ...pose, rows: 23 });
			if (b <= 0) foam();
			const wide = 9 + (calm ? 0 : Math.round(Math.sin(clock * 3)));
			dot(c, this.light('#e9fbff'), x - wide, y - 1, wide * 2, 1);
			dot(c, this.light('#b4e6ee'), x - wide + 3, y + 1, wide * 2 - 6, 1);
			return;
		}
		// Who goes into the mouth of the cave walks out of the light.
		if (kind === 'door' && mouth) c.globalAlpha = Math.max(0, Math.min(1, 1.15 - ((mouth[1] - 1) * TILE - walk.me.y) / 26));
		// The high grass hides the feet.
		if (kind === 'tuft') return drawTrainer(c, look, x, y + 1, { ...pose, rows: 29 });
		c.fillStyle = 'rgb(0 0 0 / .24)';
		c.fillRect(x - 7, y - 2, 14, 4);
		c.fillRect(x - 5, y - 3, 10, 6);
		drawTrainer(c, look, x, y + 1, pose);
		c.globalAlpha = 1;
	}

	/** The trainer sits in it, and rows when it moves. */
	private boat(x: number, y: number, pose: Pose) {
		const { c, look, clock, walk } = this;
		const facing = walk.facing;
		const light = (color: string) => this.light(color);
		const key = `${facing} ${this.time}`;
		if (!this.boats.has(key)) this.boats.set(key, paintBoat(facing, light, !!pose.night));
		const { behind, front } = this.boats.get(key)!;
		const turned = facing === 'left' || facing === 'right';
		const at = y - 4 + (calm ? 0 : Math.round(Math.sin(clock * 2.2)));
		this.wake(x, y + (turned ? 6 : 4), walk.stride > 0, turned ? 26 : 11, turned ? 22 : 20);
		drawOars(c, x, at, facing, walk.stride, light, true);
		drawBoat(c, behind, x, at);
		drawTrainer(c, look, x, at + (turned ? 7 : 5), pose);
		drawBoat(c, front, x, at);
		drawOars(c, x, at, facing, walk.stride, light, false);
	}

	/** Rings around who is still, and two lines of foam behind who moves. */
	private wake(x: number, y: number, moves: boolean, wide: number, long: number) {
		const { c, clock } = this;
		const [a, b] = WAYS[this.walk.facing];
		const foam = this.light('#e9fbff');
		for (let i = 0; i < 4; i++) {
			const k = calm ? 0.3 : (clock * (moves ? 1.3 : 0.35) + i / 4) % 1;
			c.globalAlpha = (1 - k) * 0.8;
			if (moves) for (const side of [-1, 1]) {
				const [back, out] = [long * 0.7 + k * 26, (a ? 4 : wide * 0.8) + k * 9];
				dot(c, foam, Math.round(x - a * back + b * side * out) - 2, Math.round(y - b * back + a * side * out), a ? 5 : 3, 1);
			} else if (i < 2) {
				const r = wide + 1 + k * 7;
				for (const side of [-1, 1]) {
					dot(c, foam, Math.round(x + side * r) - 2, y, 4, 1);
					dot(c, foam, Math.round(x - r * 0.5), Math.round(y + side * r * 0.3) + 2, Math.round(r), 1);
				}
			}
		}
		c.globalAlpha = 1;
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
			// Only a shadow under the water, because anybody can live there. It changes its form a little, and air comes up from it.
			const sx = x + (calm ? 0 : Math.round(Math.sin(clock * 0.8 + spot.seed) * 5));
			const beat = calm ? 0 : Math.sin(clock * 1.7 * near + spot.seed);
			for (const [ink, more] of [['#2a6a94', 3], ['#1c4f74', 0]] as const) {
				const [w, h] = [12 + beat + more, 8 - beat * 0.6 + more * 0.7];
				for (let j = Math.ceil(-h); j < h; j++) {
					const half = Math.round(Math.sqrt(1 - (j / h) ** 2) * w + Math.sin(j * 0.9 + clock * 2) * 0.8);
					dot(c, this.light(ink), sx - half, y + j, half * 2, 1);
				}
			}
			for (let i = 0; i < 3; i++) {
				const k = calm ? 0.4 : (clock * 0.6 * near + i / 3 + spot.seed) % 1;
				c.globalAlpha = 1 - k;
				const size = k > 0.6 ? 2 : 1;
				dot(c, this.light('#e3f6fb'), sx - 5 + i * 5 + Math.round(Math.sin(k * 9 + i) * 1.5), y - 2 - Math.round(k * 13), size, size);
			}
			c.globalAlpha = 0.55;
			const ring = 15 + Math.round(((clock * 0.5 + spot.seed) % 1) * 6);
			for (const side of [-1, 1]) dot(c, this.light('#9fd4ea'), sx + side * ring - 2, y, 4, 1);
			c.globalAlpha = 1;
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

	/** In the cave there is only the lamp in the hand. The eyes in the dark are drawn after it. */
	private lamp(w: number, h: number, x: number, y: number) {
		const { c, clock } = this;
		const [a, b] = WAYS[this.walk.facing];
		const [X, Y] = [x + (a ? a * 7 : b * 6), y - 9];
		const d: Ink = this.dark;
		if (d.canvas.width !== w || d.canvas.height !== h) [d.canvas.width, d.canvas.height] = [w, h];
		// The hole in the dark is painted one time. Each frame only puts it at the lamp, a little bigger or smaller.
		this.hole ??= (() => {
			const one = sheet(200, 200);
			for (const r of [92, 74, 56, 38]) disc(one, 'rgb(0 0 0 / .44)', 100, 100, r);
			return one.canvas;
		})();
		const R = Math.round(100 + (calm ? 0 : Math.sin(clock * 5) * 1.6 + Math.sin(clock * 13.7) * 1.1));
		d.globalCompositeOperation = 'copy';
		dot(d, 'rgb(9 8 14 / .94)', 0, 0, w, h);
		d.globalCompositeOperation = 'destination-out';
		d.drawImage(this.hole, Math.round(X) - R, Math.round(Y) - R, R * 2, R * 2);
		c.drawImage(d.canvas, 0, 0);
		// A warm light, strong at the lamp, and dust in it.
		c.globalCompositeOperation = 'lighter';
		for (const [r, ink] of [[46, 'rgb(255 170 60 / .04)'], [26, 'rgb(255 180 70 / .05)'], [9, 'rgb(255 210 120 / .14)']] as const) disc(c, ink, Math.round(X), Math.round(Y), r + Math.round(R - 100));
		for (let i = 0; i < 9; i++) {
			const k = calm ? hash(i) : (clock * (0.05 + hash(i, 2) * 0.06) + hash(i)) % 1;
			c.globalAlpha = Math.sin(k * Math.PI) * 0.6;
			dot(c, '#ffd98a', Math.round(X + (hash(i, 3) - 0.5) * 84 + Math.sin(clock * 0.8 + i) * 4), Math.round(Y + 30 - k * 64));
		}
		c.globalAlpha = 1;
		c.globalCompositeOperation = 'source-over';
	}

	/** The fire beside the mouth of the cave. */
	private torches(x: number, y: number) {
		const { c, clock } = this;
		if (x < -80 || x > this.canvas.width + 80 || y < -20 || y > this.canvas.height + 80) return;
		for (const side of [-1, 1]) {
			const X = Math.round(x + side * 41);
			const Y = Math.round(y) - 29;
			const beat = calm ? 0 : Math.sin(clock * 11 + side) + Math.sin(clock * 17.3 + side * 2);
			c.globalCompositeOperation = 'lighter';
			for (const r of [24, 15]) disc(c, 'rgb(255 150 40 / .07)', X, Y - 4, r + Math.round(beat));
			c.globalCompositeOperation = 'source-over';
			for (const [ink, w, h] of [['#e2572f', 4, 11], ['#ff9a2e', 3, 8], ['#ffe27a', 2, 5]] as const)
				for (let j = 0; j < h + Math.round(beat * 0.7); j++) {
					const half = Math.max(1, Math.round(w * (1 - j / (h + 2))));
					dot(c, ink, X - half + Math.round(Math.sin(clock * 9 + j * 0.7 + side) * (j / h)), Y - j, half * 2, 1);
				}
		}
	}

	/** Daylight falls in at the way out, so it can be seen before the lamp reaches it. */
	private daylight(cx: number, cy: number) {
		const [ex, ey] = this.walk.land.exit!;
		const [X, Y] = [Math.round((ex + 0.5) * TILE - cx), (ey + 2) * TILE - cy];
		const color = this.time === 'night' ? '#9fc0ea' : this.time === 'dusk' ? '#ffb98a' : '#fff3c4';
		for (const [wide, tall, a] of [[104, 104, 0.1], [90, 80, 0.12], [78, 54, 0.15], [66, 28, 0.24]]) {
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
