import type { TrainerLook } from '#lib/api.ts';
import { hash, type Ink, sheet } from './pixels.ts';
import { type Facing, type Move, PARTS, sew, type Size, SIZES, STEPS } from './tailor.ts';

export type Part = keyof TrainerLook;
const PART_NAMES = Object.keys(PARTS) as Part[];

/** Only for a look that nobody chose. In the wardrobe everybody can wear everything. */
const BROAD: Partial<Record<Part, number[]>> = { hair: [1, 2, 7, 8, 9, 10, 11], pants: [0, 1, 3] };
const SLIM: Partial<Record<Part, number[]>> = { hair: [1, 2, 3, 4, 5, 6, 8, 11] };
function anyLook(luck: (i: number) => number) {
	const usual = luck(0) < 0.5 ? SLIM : BROAD;
	return Object.fromEntries(PART_NAMES.map((part, i) => {
		const from = usual[part] ?? PARTS[part].map((_, at) => at);
		return [part, from[Math.floor(luck(i) * from.length)]];
	})) as TrainerLook;
}
export const randomLook = () => anyLook(Math.random);
/** Who did not choose gets a look from their number, always the same one. */
export const lookOf = (trainer?: { trainerId: number; look?: TrainerLook }): TrainerLook => trainer?.look ?? anyLook((i) => hash((trainer?.trainerId ?? 7) % 9973, i + 1));

const sewn = new Map<string, OffscreenCanvas>();
/** Each frame is drawn one time, when somebody needs it. */
function frame(look: TrainerLook, size: Size, facing: Facing, move: Move, step: number, night: boolean, lamp: boolean) {
	const key = [...PART_NAMES.map((part) => look[part]), size, facing, move, step, night, lamp].join();
	const known = sewn.get(key);
	if (known) return known;
	const { w, h } = SIZES[size];
	const c = sheet(w, h);
	c.putImageData(new ImageData(new Uint8ClampedArray(sew(look, size, facing, move, step, lamp).buffer), w, h), 0, 0);
	if (night) {
		c.globalCompositeOperation = 'source-atop';
		c.fillStyle = 'rgb(8 24 44 / .28)';
		c.fillRect(0, 0, w, h);
	}
	// The wardrobe tries many looks, and only the last ones are needed.
	if (sewn.size > 400) sewn.delete(sewn.keys().next().value!);
	sewn.set(key, c.canvas);
	return c.canvas;
}

export type Pose = { size?: Size; facing?: Facing; move?: Move; /** Seconds for who stands, else rounds of the legs or the arms. */ time?: number; night?: boolean; /** With a lamp in the hand. */ lamp?: boolean; /** Only this much from the top, for somebody in the water. */ rows?: number };

/** A whole trainer with the feet at y. */
export function drawTrainer(c: Ink, look: TrainerLook, x: number, y: number, { size = 'small', facing = 'down', move = 'stand', time = 0, night = false, lamp = false, rows }: Pose = {}) {
	const { w, h } = SIZES[size];
	const step = Math.floor(time * (move === 'stand' ? 2.5 : STEPS[move])) % STEPS[move];
	const tall = rows ?? h;
	c.drawImage(frame(look, size, facing, move, step, night, lamp), 0, 0, w, tall, Math.round(x) - w / 2, Math.round(y) - h + (size === 'big' ? 4 : 2), w, tall);
}

export const FACE = 36;
/** The head and the shoulders, on a canvas of FACE x FACE. */
export function drawFace(c: Ink, look: TrainerLook) {
	c.clearRect(0, 0, FACE, FACE);
	drawTrainer(c, look, FACE / 2, 63, { size: 'big' });
}
