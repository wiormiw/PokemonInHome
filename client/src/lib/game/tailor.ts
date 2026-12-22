import type { TrainerLook } from '#lib/api.ts';
import { hash, mix } from './pixels.ts';

// Draws a trainer from round shapes in space, with the light from the top left, and gives back plain pixels.
// The body looks to +z, +y is up, and the feet stand at 0. One unit is one pixel of the big figure.

export type Facing = 'up' | 'down' | 'left' | 'right';
/** Float is swimming on the spot. */
export type Move = 'stand' | 'walk' | 'run' | 'swim' | 'float' | 'row';
/** The pictures in one round. */
export const STEPS: Record<Move, number> = { stand: 4, walk: 8, run: 8, swim: 8, float: 8, row: 8 };
export type Size = 'small' | 'big';
export const SIZES = { small: { w: 30, h: 34, scale: 0.5 }, big: { w: 58, h: 72, scale: 1 } };

/** All choices. A new one goes to the end, because the server keeps the number. The counts are the same as TrainerLook on the server. */
export const PARTS = {
	body: ['Slim', 'Broad'],
	skin: ['#ffdcc4', '#f4c09a', '#d99a6c', '#a86f48', '#744a34'],
	eyes: ['#4aa8e0', '#2f55c8', '#3f9f58', '#8a9a2e', '#c07a2a', '#6b4226', '#8a5fd0', '#5a6a7c'],
	hair: ['None', 'Short', 'Side swept', 'Bob', 'Long', 'Ponytail', 'Twin tails', 'Spiky', 'Curly', 'Crew cut', 'Swept back', 'Messy'],
	hairColor: ['#3a3444', '#6e4630', '#a8693a', '#e8b13c', '#f6e2a4', '#c4472c', '#f08038', '#f08cb4', '#9068d8', '#4888e0', '#48b080', '#d4dce8'],
	hat: ['None', 'Cap', 'Beanie', 'Straw hat'],
	shirt: ['T-shirt', 'Jacket', 'Hoodie', 'Stripes', 'Vest', 'Coat'],
	shirtColor: ['#d8443c', '#f08c34', '#f4c83c', '#58a848', '#38a098', '#3c78d0', '#6c58c0', '#e078a8', '#f0ece0', '#48485c'],
	pants: ['Trousers', 'Shorts', 'Skirt', 'Track pants'],
	pantsColor: ['#d8443c', '#f08c34', '#f4c83c', '#58a848', '#38a098', '#3c5fa8', '#6c58c0', '#b08050', '#f0ece0', '#48485c'],
	shoes: ['Sneakers', 'Boots', 'Dark shoes']
} satisfies Record<keyof TrainerLook, string[]>;

type Ramp = [edge: string, dark: string, base: string, light: string, shine: string];
const ramp = (base: string): Ramp => [mix(base, '#1c1430', 0.72), mix(base, '#3a2468', 0.34), base, mix(base, '#fff2b8', 0.3), mix(base, '#fffdf0', 0.62)];
/** Skin gets red in the shadow, not blue. */
const skinRamp = (base: string): Ramp => [mix(base, '#3a1420', 0.72), mix(base, '#a03c3c', 0.36), base, mix(base, '#fff0d8', 0.4), mix(base, '#fffaf0', 0.62)];

const MATERIALS = ['skin', 'hair', 'top', 'inner', 'pants', 'shoe', 'sole', 'hat', 'trim', 'metal', 'stripe', 'flame'] as const;
type Material = (typeof MATERIALS)[number];
/** The color at a point of the body, or nothing where one looks through. */
type Cloth = Material | ((x: number, y: number, z: number) => Material | null);
type Ball = { x: number; y: number; z: number; rx: number; ry: number; rz: number; part: number; cloth: Cloth; rough: number; /** How far the body leans out of its place. The clothes do not see it. */ dx: number; dz: number };

let parts = 0;
/** `lamp` is the arm that holds one: -1, 1, or 0 for nobody. */
function shapes(look: TrainerLook, size: Size, move: Move, step: number, lamp: number): { balls: Ball[]; head: { y: number; r: number; dx: number; dz: number } } {
	const balls: Ball[] = [];
	const broad = look.body === 1;
	// Who sits in the boat is shorter.
	const seat = move === 'row' ? (size === 'big' ? 8 : 6) : 0;
	// The small figure has a bigger head, or one could not see the face.
	const [R, tall, legs] = size === 'big' ? [broad ? 10.6 : 11, broad ? 38 : 36, broad ? 21 : 20] : [broad ? 11.4 : 11.8, 29, 15.5];
	const [chin, hip] = [tall - seat, legs - seat];
	parts = 0;
	const px = 1 / SIZES[size].scale;
	const big = size === 'big' ? 1.15 : 1;
	const goes = move === 'walk' || move === 'run';
	const wet = move === 'swim' || move === 'float';
	const turn = (step / STEPS[move]) * Math.PI * 2;
	const reach = move === 'run' ? 1.45 : move === 'walk' ? 1 : 0;
	// Hair and skirts come a little later than the legs.
	const swing = goes ? Math.cos(turn - 0.8) * reach : wet ? Math.sin(turn) * 0.5 : 0;
	// The body is high when one leg passes the other, and goes over the leg that stands.
	const passing = Math.abs(Math.sin(turn));
	const bob = goes ? Math.round(passing * (move === 'run' ? 2 : 1)) * px : move === 'stand' && step > 1 ? -px : wet ? Math.round(Math.sin(turn) * 0.6) * px : 0;
	const sway = goes ? Math.round(-Math.sin(turn) * 0.6) * px : move === 'swim' ? Math.round(Math.sin(turn) * 0.6) * px : 0;
	const lean = { stand: 0, walk: 1, run: 4.5, swim: 9, float: 0, row: 1.5 + 2.5 * Math.cos(turn) }[move] * big;
	const ball = (x: number, y: number, z: number, rx: number, ry: number, rz: number, cloth: Cloth, part: number, rough = 0) => balls.push({ x, y, z, rx, ry, rz, cloth, part, rough, dx: 0, dz: 0 });
	const part = () => ++parts;
	const line = (a: number[], b: number[], from: number, to: number, cloth: Cloth, id = part(), rough = 0) => {
		const n = Math.ceil(Math.hypot(b[0] - a[0], b[1] - a[1], b[2] - a[2]) / (Math.min(from, to) * 0.3 + from * 0.12 + 0.4)) + 1;
		for (let i = 0; i <= n; i++) {
			const t = i / n;
			const r = from + (to - from) * t;
			ball(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t, r, r, r, cloth, id, rough);
		}
		return id;
	};

	// Legs and shoes. A leg in the air bends a little.
	const [skirt, shorts] = [look.pants === 2, look.pants === 1];
	const wide = (size === 'big' ? 3.7 : 3.9) + (broad ? 0.5 : 0);
	const thick = broad ? 0.45 : 0;
	for (const side of [-1, 1]) {
		const round = turn + (side > 0 ? Math.PI : 0);
		// A foot goes back on the ground and comes forward in the air. In a run it leaves the ground early, behind the body.
		let up = goes ? Math.max(0, -Math.sin(round + (move === 'run' ? 0.5 : 0.15))) * (move === 'run' ? 8 : 4) * big : 0;
		let z = goes ? Math.cos(round) * reach * 5.6 * big : seat ? 9 : 0;
		// Under water the legs go slowly around. In the crawl they lie behind the body, and the feet kick two times for one arm.
		if (move === 'float') [z, up] = [Math.cos(round) * 5, 3 + Math.sin(round) * 3];
		if (move === 'swim') [z, up] = [-19, hip - 2 + Math.sin(turn * 2 + 0.5 + (side > 0 ? Math.PI : 0)) * 5];
		const x = side * wide;
		const leg: Cloth = skirt ? 'skin' : shorts ? (_, y) => (y > hip * 0.52 + up ? 'pants' : y > hip * 0.52 + up - px ? 'trim' : 'skin') : look.pants === 3 ? (a) => (Math.abs(a) > wide + 2 ? 'stripe' : 'pants') : 'pants';
		const knee = move === 'swim' ? [x, (hip + up) / 2 + 1, z * 0.5] : [x, hip * 0.52 + up, z * 0.5 + up * 0.8 + (seat ? 4 : 0.4)];
		const id = line([side * (wide - 0.5), hip - (skirt || look.shirt === 5 ? 4 : 0), 0], knee, (size === 'big' ? 4.5 : 4.2) + thick, 3.7 + thick, leg);
		line(knee, [x, 4.4 + up, z], (skirt || shorts ? 3 : 3.7) + thick, (skirt || shorts ? 2.6 : 3.5) + thick, leg, id);
		const foot = part();
		const boots = look.shoes === 1;
		const shoe: Cloth = (_, y, b) => (y < up + 1.4 ? 'sole' : look.shoes === 0 && b > z + 3.6 && y < up + 3.4 ? 'sole' : 'shoe');
		ball(x, 2.5 + up, z + 1.8, 3.7, 2.8, 5.1, shoe, foot);
		ball(x, 3.4 + up, z - 0.4, 3.5, 3.2, 3.6, shoe, foot);
		if (boots) line([x, 4 + up, z - 0.2], [x, 8.5 + up, z - 0.2], 3.7, 4, (_, y) => (y > up + 10.2 ? 'trim' : 'shoe'), foot);
	}

	const upper = balls.length;
	// The body. A coat and a skirt get wider to the bottom.
	const top = chin + bob - 1;
	// The broad one is wide at the shoulders and not at the hips.
	const [a, b] = size === 'big' ? [broad ? 8.8 : 7.4, broad ? 5.6 : 5] : [broad ? 8.2 : 7, 5.2];
	const waist = broad ? 1.2 : 0;
	const { shirt } = look;
	const shirtOf: Cloth = (x, y, z) => {
		const front = z > 0;
		if (shirt !== 5 && y < hip - 0.2) return null;
		if (shirt === 1 && front && Math.abs(x) < 2.4 + (y - hip) * 0.09) return Math.abs(x) > 1.6 + (y - hip) * 0.09 ? 'trim' : 'inner';
		if (shirt === 4) return front && Math.abs(x) < 2 + (y - hip) * 0.12 ? 'inner' : y < hip + 2.4 ? 'trim' : 'top';
		if (shirt === 5) return y > hip + 2.5 && y < hip + 5 ? (front && Math.abs(x) < 1.6 ? 'metal' : 'trim') : front && Math.abs(x) < 0.7 ? 'trim' : 'top';
		if (shirt === 3) return Math.floor((y - hip) / (size === 'big' ? 2.4 : 2)) % 2 ? 'inner' : 'top';
		if (shirt === 2 && front && y < hip + 5.6 && Math.abs(x) < 4.6 && (y > hip + 4.6 || Math.abs(x) > 3.8)) return 'trim';
		if (shirt === 0 && front && size === 'big' && (x - 3) ** 2 + (y - top + 6) ** 2 < 2.6) return 'inner';
		return 'top';
	};
	const body = part();
	for (let y = hip - 0.5; y < top - 2.5; y += 1.1) {
		const t = (y - hip) / (top - hip);
		ball(0, y, 0, a - 1 - waist + t * (1.6 + waist), 3, b - 0.4 + t * 0.4, shirtOf, body);
	}
	ball(0, top - 3, 0, a + 1, 3.2, b, shirtOf, body);
	if (skirt || shirt === 5) {
		const [hem, cloth]: [number, Cloth] = shirt === 5 ? [hip * 0.42, (x, y, z) => (z > 0 && Math.abs(x) < 0.7 ? 'trim' : y < hip * 0.42 + px ? 'trim' : 'top')] : [hip * 0.52, (_, y) => (y < hip * 0.52 + px * 0.7 ? 'trim' : 'pants')];
		const id = shirt === 5 ? body : part();
		for (let y = hem; y < hip + 1; y += 1) {
			const t = (hip + 1 - y) / (hip + 1 - hem);
			ball(0, y, swing * t * 0.4, a - 0.4 + t * 3, 1.6, b + t * 2.6, cloth, id, 1.2);
		}
	} else ball(0, hip + 0.2, 0, a - 0.4 - waist, 2.6, b, look.pants === 3 ? (x) => (Math.abs(x) > wide + 2.4 ? 'stripe' : 'pants') : 'pants', part());

	// Arms: the sleeve ends at the elbow, or at the hand.
	const long = shirt === 1 || shirt === 2 || shirt === 5 || shirt === 3;
	for (const side of [-1, 1]) {
		const round = turn + (side > 0 ? 0 : Math.PI);
		const z = goes ? Math.cos(round) * reach * 5 * big : 0;
		const shoulder = [side * (a + 1), top - 4, 0];
		const down = top - 4 - (top - hip) * 0.42;
		let elbow = [side * (a + 3.2), down, z * 0.4 - 0.6];
		let hand = [side * (a + 3.4), hip + 0.6 + Math.abs(z) * 0.3 + Math.max(0, z) * 0.3, z + 0.8];
		if (move === 'run') {
			// The elbows stay bent, and the hands go from the hip to the chest.
			elbow = [side * (a + 3.4), down + 0.6, z * 0.75 - 2];
			hand = [side * (a + 2), down + 1 + z * 0.35, z * 0.75 + 5];
		} else if (move === 'swim') {
			// One arm after the other comes over the water, reaches forward and pulls back.
			const [high, far] = [Math.sin(-round), Math.cos(-round)];
			elbow = [side * (a + 7), top - 2 + high * 7, far * 8];
			hand = [side * (a + 9 - Math.max(0, far) * 5), top - 3 + high * 13, far * 17 + 4];
		} else if (move === 'float') {
			const open = Math.cos(turn) * 2.4;
			elbow = [side * (a + 5), top - 5, 1];
			hand = [side * (a + 8.5 + open), top - 4.6, 3 - open];
		} else if (move === 'row') {
			elbow = [side * (a + 4), down + 1, Math.cos(turn) * 2.6 - 1];
			hand = [side * (a + 1.6), hip + 8, 6 + Math.cos(turn) * 4];
		}
		if (side === lamp) {
			// The arm goes forward and stays quiet. Only the lamp swings a little.
			elbow = [side * (a + 3.6), down + 1, 3];
			hand = [side * (a + 4.4), down + 3, 9];
			const [lx, ly, lz] = [hand[0] + Math.sin(turn) * (goes ? 0.8 : 0.3), hand[1] - 8.5, hand[2] + 1.5];
			const id = part();
			ball(lx, ly, lz, 4.2, 4.6, 4.2, (_, y) => (y > ly + 2.6 || y < ly - 2.8 ? 'metal' : 'flame'), id);
		}
		const sleeve: Cloth = shirt === 4 ? 'inner' : shirt === 3 ? (_, y) => (Math.floor((y - hip) / 2.4) % 2 ? 'inner' : 'top') : 'top';
		const id = line(shoulder, elbow, 3.3 + thick * 1.6, 3 + thick, sleeve);
		line(elbow, hand, (long ? 3 : 2.3) + thick, (long ? 2.9 : 2.1) + thick, long ? (shirt === 1 || shirt === 2 ? (_, y) => (y < hand[1] + 2.6 ? 'trim' : 'top') : sleeve) : 'skin', long ? id : part());
		ball(hand[0], hand[1] - 2, hand[2], 2.4, 2.6, 2.4, 'skin', part());
	}

	// Neck, collar and what lies on the shoulders.
	line([0, top - 3, 0], [0, top + 2, 0], broad ? 4.3 : 3.2, broad ? 4.1 : 3.2, 'skin');
	if (shirt === 2) {
		const hood = part();
		for (let i = 0; i <= 12; i++) {
			const w = Math.PI * (i / 12);
			ball(Math.cos(w) * (a - 0.5), top - 1.6, -Math.sin(w) * b * 1.1, 2.4, 2.4, 2.4, 'top', hood);
		}
		ball(0, top - 3.4, -b, 5.4, 4, 2.6, 'top', hood);
		if (size === 'big') for (const side of [-1, 1]) line([side * 2, top - 3, b], [side * 2.2, top - 8, b + 0.4], 0.6, 0.6, 'inner');
	}
	if (shirt === 1 || shirt === 5) for (const side of [-1, 1]) line([side * 1.6, top - 4.4, b - 0.4], [side * 5, top - 0.6, -0.5], 1.5, 2, shirt === 1 ? 'trim' : 'top');

	// The head.
	const y0 = chin + bob + R * 0.86;
	const head = part();
	ball(0, y0, 0, R, R * 0.94, R * 0.94, 'skin', head);
	ball(0, y0 - R * (broad ? 0.46 : 0.42), R * 0.12, R * (broad ? 0.86 : 0.78), R * 0.56, R * 0.76, 'skin', head);
	for (const side of [-1, 1]) ball(side * R * 0.99, y0 - R * 0.16, -R * 0.05, R * 0.17, R * 0.24, R * 0.2, 'skin', part());

	// In parts of the head: 1 is the edge of it.
	const at = (x: number, y: number, z: number, r: number, cloth: Cloth, id: number, rough = 0, tall = 1) => ball(x * R, y0 + y * R, z * R, r * R, r * R * tall, r * R, cloth, id, rough);
	const lock = (p: number[], q: number[], from: number, to: number, id = part()) => line([p[0] * R, y0 + p[1] * R, p[2] * R], [q[0] * R, y0 + q[1] * R, q[2] * R], from * R, to * R, 'hair', id, 1);
	const covered = look.hat > 0;
	const style = look.hair;
	if (style) {
		// All hair on the head, open in the front for the face.
		const low = { 1: -0.3, 2: -0.34, 3: -0.72, 4: -0.7, 5: -0.3, 6: -0.3, 7: -0.36, 8: -0.4, 9: -0.26, 10: -0.34, 11: -0.34 }[style] ?? 0;
		const cap = part();
		const open: Cloth = (x, y, z) => {
			const [u, v, w] = [x / R, (y - y0) / R, z / R];
			const back = w < 0.12 ? low : v > (style === 9 ? 0.52 : style === 10 ? 0.46 : 0.36) ? -9 : 9;
			return v > (w < 0.12 && Math.abs(u) > 0.75 && w > -0.25 ? Math.max(low, style === 3 || style === 4 ? low : -0.42) : back) ? 'hair' : null;
		};
		const near = style === 9 ? 0.07 : 0;
		ball(0, y0 + R * 0.07, -R * 0.05, R * (1.13 - near), R * (1.05 - near / 2), R * (1.1 - near), open, cap, style === 9 ? 0.5 : 1);
		if (style !== 8) {
			// Bangs.
			const fringe = part();
			const bangs: number[][] = {
				1: [[-0.75, 0.12], [-0.42, 0.2], [-0.08, 0.14], [0.28, 0.22], [0.62, 0.16], [0.86, 0]],
				2: [[-0.9, -0.12], [-0.68, 0.02], [-0.36, 0.1], [-0.02, 0.22], [0.34, 0.4], [0.84, 0.06]],
				3: [[-0.78, 0.1], [-0.46, 0.14], [-0.15, 0.12], [0.16, 0.14], [0.47, 0.12], [0.78, 0.1]],
				4: [[-0.86, -0.1], [-0.55, 0.16], [-0.2, 0.34], [0.2, 0.34], [0.55, 0.16], [0.86, -0.1]],
				5: [[-0.84, 0], [-0.5, 0.24], [-0.14, 0.16], [0.22, 0.3], [0.56, 0.24], [0.86, 0]],
				6: [[-0.8, 0.06], [-0.48, 0.18], [-0.16, 0.24], [0.16, 0.24], [0.48, 0.18], [0.8, 0.06]],
				7: [[-0.84, 0.02], [-0.5, 0.06], [-0.2, 0.2], [0.14, 0.04], [0.48, 0.2], [0.84, 0.06]],
				11: [[-0.88, 0.1], [-0.6, 0.32], [-0.24, 0.16], [0.08, 0.36], [0.5, 0.2], [0.88, 0.16]]
			}[style] ?? [];
			const part0 = style === 2 ? 0.5 : style === 1 ? -0.3 : 0;
			for (const [x, y] of bangs) {
				const z = Math.sqrt(Math.max(0, 1 - x * x * 0.92));
				lock([part0 + (x - part0) * 0.55, covered ? 0.3 : 0.66, 0.6 * z + 0.12], [x, y, z * 0.98 + 0.06], 0.3, 0.1, fringe);
			}
		}
		// The hair stands up at the forehead and goes to the back.
		if (style === 10 && !covered) for (const x of [-0.66, -0.34, 0, 0.34, 0.66]) lock([x, 0.62, 0.74 - Math.abs(x) * 0.35], [x * 1.05, 1.1 - Math.abs(x) * 0.3, -0.3], 0.26, 0.2);
		if (style === 11 && !covered) for (const [x, y, z] of [[-0.5, 1.2, 0.3], [0.1, 1.28, 0], [0.62, 1.1, 0.2], [-0.9, 0.8, -0.3], [0.96, 0.7, -0.3], [0, 0.96, -0.8]]) lock([x * 0.6, y * 0.6, z * 0.6], [x, y, z], 0.42, 0.12);
		if (style === 1 || style === 7 || style === 11) for (const x of [-0.6, -0.2, 0.2, 0.6]) lock([x, -0.1, -0.85], [x * 0.9, -0.52, -0.86], 0.3, 0.12, cap);
		if (style === 3 || style === 4) for (const side of [-1, 1]) {
			lock([side * 0.92, 0.3, 0.1], [side * 0.98, -0.62, 0.22], 0.26, 0.2);
			if (style === 4) lock([side * 0.95, -0.4, 0.16], [side * 0.86, -1.3, 0.28], 0.22, 0.1);
		}
		if (style === 3) for (const x of [-0.72, -0.36, 0, 0.36, 0.72]) lock([x, 0.1, -0.72], [x * 1.12, -0.74, -0.74 + Math.abs(x) * 0.3], 0.42, 0.26, cap);
		if (style === 4) for (const x of [-0.62, -0.22, 0.22, 0.62]) lock([x, -0.2, -0.78], [x * 1.12, -2 + Math.abs(x) * 0.4, -0.82 - Math.abs(swing) * 0.1], 0.42, 0.14, cap);
		if (style === 5) {
			at(0, 0.42, -1.12, 0.2, 'trim', part());
			lock([0, 0.42, -1.2], [swing * 0.16, 0.1, -1.74], 0.26, 0.42);
			lock([swing * 0.16, 0.1, -1.74], [swing * 0.3, -1.05, -1.66], 0.42, 0.08, parts);
		}
		if (style === 6) for (const side of [-1, 1]) {
			at(side * 1.06, 0.3, -0.2, 0.2, 'trim', part());
			lock([side * 1.14, 0.3, -0.2], [side * 1.5, -0.1, -0.22], 0.22, 0.36);
			lock([side * 1.5, -0.1, -0.22], [side * 1.42, -1.25, -0.16 - swing * side * 0.12], 0.36, 0.07, parts);
		}
		if (style === 7) {
			const spikes = [[-0.95, 0.62, 0.1], [-0.6, 1.2, 0.2], [-0.05, 1.46, 0.16], [0.52, 1.28, 0.1], [0.98, 0.74, 0.1], [-1.2, 0.14, -0.3], [1.2, 0.2, -0.3], [-0.5, 1.02, -0.6], [0.4, 1.1, -0.7], [0, 0.6, -1.36], [-0.7, 0.3, -1.12], [0.7, 0.2, -1.12]];
			for (const [x, y, z] of spikes) if (!covered || y < 0.4) lock([x * 0.5, y * 0.5, z * 0.5], [x, y, z], 0.44, 0.05);
		}
		if (style === 8) for (let i = 0; i < 46; i++) {
			const v = 1 - (i / 45) * 1.45;
			const w = i * 2.4;
			const flat = Math.sqrt(1 - v * v);
			const [x, z] = [Math.cos(w) * flat, Math.sin(w) * flat];
			if ((z > 0.3 && v < 0.42) || (covered && v > 0.35)) continue;
			at(x * 1.06, v * 1.04, z * 1.06, 0.3, 'hair', part(), 0.5);
		}
	}
	if (covered) {
		const id = part();
		const soft = look.hat === 2;
		const lower = soft ? 0.22 : 0.3;
		const dome: Cloth = (x, y, z) => {
			const v = (y - y0) / R;
			if (v < lower) return null;
			if (soft) return v < lower + 0.3 ? 'trim' : 'hat';
			if (look.hat === 3) return v < lower + 0.26 ? 'trim' : 'hat';
			return z > R * 0.35 && Math.abs(x) < R * 0.62 && v < 1 ? ((x / R) ** 2 + (v - 0.72) ** 2 < 0.05 ? 'hat' : 'inner') : 'hat';
		};
		ball(0, y0 + R * 0.16, -R * 0.03, R * 1.2, R * (soft ? 1.12 : 1.04), R * 1.18, dome, id, soft ? 0.6 : 0);
		if (look.hat === 1) ball(0, y0 + R * 0.36, R * 1.02, R * 0.92, R * 0.13, R * 0.72, 'hat', part());
		if (soft) at(0, 1.36, 0, 0.3, 'inner', part(), 1);
		if (look.hat === 3) ball(0, y0 + R * 0.36, 0, R * 1.75, R * 0.14, R * 1.66, 'hat', part(), 1);
	}
	const leans = (y: number) => lean * Math.max(0, Math.min(1.7, (y - hip) / (chin - hip)));
	for (const one of balls.slice(upper)) [one.dx, one.dz] = [sway, leans(one.y)];
	return { balls, head: { y: y0, r: R, dx: sway, dz: leans(y0) } };
}

const bytes = (hex: string) => ((0xff << 24) | (parseInt(hex.slice(5, 7), 16) << 16) | (parseInt(hex.slice(3, 5), 16) << 8) | parseInt(hex.slice(1, 3), 16)) >>> 0;

/** One frame, as colors in the order of ImageData. */
export function sew(look: TrainerLook, size: Size, facing: Facing, move: Move, step: number, lamp = false): Uint32Array<ArrayBuffer> {
	const { w, h, scale } = SIZES[size];
	const { balls, head } = shapes(look, size, move, step, !lamp ? 0 : facing === 'right' ? -1 : 1);
	const top = PARTS.shirtColor[look.shirtColor];
	const ramps: Record<Material, Ramp> = {
		skin: skinRamp(PARTS.skin[look.skin]),
		hair: ramp(PARTS.hairColor[look.hairColor]),
		top: ramp(top),
		inner: ramp(look.shirtColor === 8 ? '#e06050' : '#f4f0e6'),
		pants: ramp(PARTS.pantsColor[look.pantsColor]),
		shoe: ramp(['#d8443c', '#7a4c2c', '#3c3c50'][look.shoes]),
		sole: ramp(look.shoes === 0 ? '#f4f0e6' : '#c8b8a0'),
		hat: ramp(look.hat === 3 ? '#e8c878' : top),
		trim: ramp(mix(top, '#1c1840', 0.42)),
		metal: ramp('#f0c040'),
		stripe: ramp('#f4f0e6'),
		flame: ['#8a5a1c', '#ffc94a', '#ffe27a', '#fff3b8', '#ffffff']
	};
	const inks = MATERIALS.map((name) => ramps[name].map(bytes));
	// Who swims away lies flat on the water, so the feet are lower in the picture than the head.
	const flat = move === 'swim' && facing === 'up' ? 0.55 : 0.16;
	const [depth, part, stuff, tone] = [new Float32Array(w * h).fill(-1e9), new Int16Array(w * h), new Int8Array(w * h).fill(-1), new Int8Array(w * h)];
	const ground = h - (size === 'big' ? 4 : 2);
	const turned = facing === 'left' || facing === 'right';
	const sign = facing === 'down' || facing === 'right' ? 1 : -1;

	for (const one of balls) {
		// Where it is for the eye: sideways, and how near.
		const [side, near] = turned ? [(one.z + one.dz) * sign, -(one.x + one.dx) * sign] : [(one.x + one.dx) * sign, (one.z + one.dz) * sign];
		const [rs, rn] = turned ? [one.rz, one.rx] : [one.rx, one.rz];
		const [cx, cy] = [w / 2 + side * scale, ground - (one.y - near * flat) * scale];
		const [ax, ay] = [rs * scale, one.ry * scale];
		for (let y = Math.max(0, Math.floor(cy - ay)); y <= Math.min(h - 1, cy + ay); y++)
			for (let x = Math.max(0, Math.floor(cx - ax)); x <= Math.min(w - 1, cx + ax); x++) {
				const [u, v] = [(x + 0.5 - cx) / ax, (y + 0.5 - cy) / ay];
				const rest = 1 - u * u - v * v;
				if (rest < 0) continue;
				const d = near + rn * Math.sqrt(rest);
				const i = y * w + x;
				if (d <= depth[i]) continue;
				const [s, n] = [side + u * rs, d];
				const [bx, bz] = turned ? [-n * sign, s * sign] : [s * sign, n * sign];
				const cloth = typeof one.cloth === 'string' ? one.cloth : one.cloth(bx - one.dx, one.y - v * one.ry, bz - one.dz);
				if (!cloth) continue;
				depth[i] = d;
				part[i] = one.part;
				stuff[i] = MATERIALS.indexOf(cloth);
				const [nx, ny, nz] = [u / rs, v / one.ry, Math.sqrt(rest) / rn];
				let shine = (-nx * 0.5 - ny * 0.72 + nz * 0.48) / Math.hypot(nx, ny, nz);
				if (one.rough) shine += (hash(Math.round((bx + bz * 0.7) * 0.8), one.part) - 0.5) * 0.36 * one.rough;
				tone[i] = shine > 0.9 ? 4 : shine > 0.62 ? 3 : shine > 0.12 ? 2 : 1;
			}
	}

	const out = new Uint32Array(w * h);
	for (let y = 0; y < h; y++)
		for (let x = 0; x < w; x++) {
			const i = y * w + x;
			if (stuff[i] < 0) continue;
			const beside = [x ? i - 1 : -1, x < w - 1 ? i + 1 : -1, y ? i - w : -1, y < h - 1 ? i + w : -1];
			let t = tone[i];
			// Something in front throws a line on what is behind it.
			if (beside.some((j) => j >= 0 && stuff[j] >= 0 && part[j] !== part[i] && depth[j] > depth[i] + 1.2)) t = size === 'big' || stuff[i] !== 0 ? 0 : 1;
			else if (size === 'big' && y > 1 && stuff[i - w * 2] >= 0 && part[i - w * 2] !== part[i] && depth[i - w * 2] > depth[i] + 1.2) t = 1;
			if (beside.some((j) => j < 0 || stuff[j] < 0)) t = 0;
			out[i] = inks[stuff[i]][t];
		}
	const [side, near] = turned ? [head.dz * sign, -head.dx * sign] : [head.dx * sign, head.dz * sign];
	if (facing !== 'up') face(out, stuff, look, size, facing, w / 2 + Math.round(side * scale), ground - (head.y - near * 0.16) * scale, head.r * scale, inks);
	return out;
}

/** Eyes, brows and mouth are drawn by hand: round shapes are too coarse for them. Hair lies over them. */
function face(out: Uint32Array, stuff: Int8Array, look: TrainerLook, size: Size, facing: Facing, half: number, y0: number, r: number, inks: number[][]) {
	const { w } = SIZES[size];
	const iris = ramp(PARTS.eyes[look.eyes]).map(bytes);
	const skin = inks[0];
	const colors: Record<string, number> = { l: bytes('#2a1a28'), w: bytes('#ffffff'), i: iris[2], d: iris[1], s: iris[4], b: bytes(mix(PARTS.hairColor[look.hairColor], '#2a1a28', 0.5)), m: skin[0], r: bytes(mix(PARTS.skin[look.skin], '#e85a4a', 0.38)), n: skin[1] };
	const cy = Math.round(y0 + r * 0.02);
	const stamp = (x: number, y: number, rows: string[], flip = false) =>
		rows.forEach((row, j) => [...row].forEach((one, k) => {
			const i = (y + j) * w + x + (flip ? row.length - 1 - k : k);
			if (colors[one] !== undefined && stuff[i] === 0) out[i] = colors[one];
		}));
	if (size === 'big') {
		// The broad face has strong brows and narrow eyes without lashes.
		const broad = look.body === 1;
		const eye = broad ? ['bbbb.', 'bbbbb', '.....', '.lll.', '.wil.', '.wdi.', '..i..'] : ['.bbb.', '.....', '.lll.', 'llill', 'lwdi.', '.wid.', '.wsi.', '..ss.'];
		const side = broad ? ['.bbb', 'bbbb', '....', 'lll.', 'liw.', 'idw.', '.i..'] : ['.bb.', '....', 'lll.', 'lill', 'idw.', 'diw.', 'isw.', 's...'];
		if (facing === 'down') {
			stamp(half - 8, cy - 3, eye);
			stamp(half + 3, cy - 3, eye, true);
			if (!broad) {
				stamp(half - 9, cy + 5, ['rrr']);
				stamp(half + 6, cy + 5, ['rrr']);
			}
			stamp(half - 1, cy + 4, ['n']);
			stamp(half - 2, cy + 7, ['nmmn']);
		} else {
			const left = facing === 'left';
			stamp(left ? half - 9 : half + 5, cy - 3, side, !left);
			if (!broad) stamp(left ? half - 6 : half + 3, cy + 5, ['rrr']);
			stamp(left ? half - 9 : half + 7, cy + 7, ['mm']);
		}
	} else if (facing === 'down') {
		if (look.body === 1) {
			stamp(half - 5, cy - 1, ['bbb', '.ll', '.wd']);
			stamp(half + 2, cy - 1, ['bbb', 'll.', 'dw.']);
		} else {
			stamp(half - 4, cy, ['ll', 'wi', 'wd']);
			stamp(half + 2, cy, ['ll', 'iw', 'dw']);
			stamp(half - 5, cy + 3, ['r']);
			stamp(half + 4, cy + 3, ['r']);
		}
		stamp(half - 1, cy + 4, ['nn']);
	} else {
		const left = facing === 'left';
		stamp(left ? half - 5 : half + 3, look.body === 1 ? cy - 1 : cy, look.body === 1 ? ['bb', 'll', 'dw'] : ['ll', 'iw', 'dw'], !left);
		if (look.body !== 1) stamp(left ? half - 3 : half + 2, cy + 3, ['r']);
	}
}
