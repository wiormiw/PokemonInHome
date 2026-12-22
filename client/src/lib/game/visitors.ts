import { pick } from './pixels.ts';

const KNOWN = [25, 133, 175, 104, 39];
/** Dunsparce, Wooper, Spinda, Wynaut, Teddiursa, Azurill, Plusle, Minun, Sentret, Ledyba: the ones that nobody puts on a poster. */
const FORGOTTEN = [206, 194, 327, 360, 216, 298, 311, 312, 161, 165];
/** Mew, Celebi, Jirachi. */
const RARE = [151, 251, 385];

const HOP = 0.42;

/** A wild one that passes by on the start screen. It only knows where it is, and draws nothing. */
export class Visitor {
	/** From 0 on the left to 1 on the right. */
	x: number;
	/** Pixels of the scene over the ground. */
	up = 0;
	/** 1 looks to the right. */
	way: 1 | -1;
	/** From -1, flat after a hop, to 1, long in the air. */
	stretch = 0;
	private hops = 0;
	private high = 9;
	private clock = 0;
	private rest: number;

	constructor(
		readonly id: number,
		readonly flies: boolean,
		x = Math.random() * 0.7 + 0.15
	) {
		this.x = x;
		this.way = x < 0.5 ? 1 : -1;
		this.rest = 0.6 + Math.random() * 2;
	}

	/** `wide` is the width of the scene in its own pixels. */
	step(dt: number, wide: number) {
		this.clock += dt;
		if (this.flies) {
			this.x += (this.way * dt * (11 + Math.sin(this.clock * 0.7) * 6)) / wide;
			this.up = Math.sin(this.clock * 1.9) * 7 + Math.max(0, this.hops * 14);
			this.hops = Math.max(0, this.hops - dt * 1.4);
		} else if (this.hops > 0) {
			const t = this.clock / HOP;
			this.up = Math.max(0, Math.sin(Math.min(1, t) * Math.PI) * this.high);
			this.stretch = t < 0.85 ? 0.6 : -1;
			if (this.high < 12) this.x += (this.way * dt * 34) / wide;
			if (t >= 1) {
				this.clock = this.up = 0;
				this.high = 9;
				if (!--this.hops) this.rest = 0.8 + Math.random() * 3;
			}
		} else {
			this.up = 0;
			this.stretch = Math.min(0, this.stretch + dt * 7);
			if ((this.rest -= dt) < 0) {
				this.hops = 1 + Math.floor(Math.random() * 5);
				this.clock = 0;
				if (Math.random() < 0.4) this.way = this.way === 1 ? -1 : 1;
			}
		}
		if (this.x < 0.06 || this.x > 0.94) {
			this.way = this.x < 0.5 ? 1 : -1;
			this.x = Math.max(0.06, Math.min(0.94, this.x));
		}
	}

	/** Somebody touched it. */
	jump() {
		this.hops = 1;
		if (this.flies) return;
		this.clock = 0;
		this.high = 22;
	}
}

export const invite = () => [new Visitor(pick(KNOWN), false, 0.12 + Math.random() * 0.26), new Visitor(pick(FORGOTTEN), false, 0.62 + Math.random() * 0.26), new Visitor(pick(RARE), true)];
