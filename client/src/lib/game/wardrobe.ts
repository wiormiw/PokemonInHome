import type { TrainerLook } from '#lib/api.ts';
import type { Ink } from './pixels.ts';
import { type Facing, PARTS, SIZES } from './tailor.ts';
import { drawFace, drawTrainer, FACE, type Part } from './trainer.ts';

type Row = { part: Part; title: string; names: string[]; /** Only when the choices are colors. */ colors?: string[] };
const clothes = (part: Part, title: string): Row => ({ part, title, names: PARTS[part] });
/** The names are for people who do not see the colors. */
const colors = (part: Part, title: string, names: string[]): Row => ({ part, title, names, colors: PARTS[part] });
const CLOTH = ['Red', 'Orange', 'Yellow', 'Green', 'Teal', 'Blue', 'Purple', 'Pink', 'Cream', 'Black'];
/** What everybody can choose, from top to bottom, in the browser and in the app. */
export const ROWS: Row[] = [
	clothes('body', 'Body'),
	clothes('hair', 'Hair'),
	colors('hairColor', 'Hair color', ['Black', 'Brown', 'Light brown', 'Gold', 'Blond', 'Red', 'Orange', 'Pink', 'Purple', 'Blue', 'Green', 'White']),
	clothes('hat', 'Hat'),
	clothes('shirt', 'Top'),
	colors('shirtColor', 'Color of the top and the hat', CLOTH),
	clothes('pants', 'Trousers and skirts'),
	colors('pantsColor', 'Color of trousers and skirts', CLOTH.with(7, 'Tan')),
	clothes('shoes', 'Shoes'),
	colors('skin', 'Skin', ['Light', 'Fair', 'Tan', 'Brown', 'Dark']),
	colors('eyes', 'Eyes', ['Light blue', 'Blue', 'Green', 'Olive', 'Amber', 'Brown', 'Violet', 'Grey'])
];

export const MIRROR = SIZES.big;
/** The trainer in the mirror walks on the spot, one round of the legs in a second. Without a time it stands. */
export function drawMirror(c: Ink, look: TrainerLook, facing: Facing, time?: number, left = 0) {
	const { w, h } = MIRROR;
	c.clearRect(left, 0, w, h);
	c.fillStyle = 'rgb(0 0 0 / .25)';
	c.fillRect(left + w / 2 - 13, h - 7, 26, 5);
	c.fillRect(left + w / 2 - 10, h - 8, 20, 7);
	drawTrainer(c, look, left + w / 2, h - 3, { size: 'big', facing, move: time === undefined ? 'stand' : 'walk', time });
}

/** How one choice looks on this trainer, on a canvas of FACE x FACE: the head for hair and hats, and the body for clothes. */
export function drawChoice(c: Ink, look: TrainerLook, part: Part, at: number) {
	const one = { ...look, ...(part === 'hair' && { hat: 0 }), [part]: at };
	if (part === 'body' || part === 'hair' || part === 'hat') return drawFace(c, one);
	c.clearRect(0, 0, FACE, FACE);
	drawTrainer(c, one, FACE / 2, FACE - 1, { size: 'big' });
}
