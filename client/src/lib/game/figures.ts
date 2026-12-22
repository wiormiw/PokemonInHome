import { type Ink, dot } from './pixels.ts';

/** The trainer, one letter for each pixel. */
export const TRAINER = {
	down: ['...yyyyyy...', '..yyyyyyyy..', '..yyyyyyyy..', '.oooooooooo.', '..hssssssh..', '..hskssksh..', '...ssssss...', '..wwwwwwww..', '.swwrwwrwws.', '.swwrwwrwws.', '..wwwwwwww..', '..nnnnnnnn..'],
	up: ['...yyyyyy...', '..yyyyyyyy..', '..yyyyyyyy..', '..yyyyyyyy..', '..hhhhhhhh..', '..hhhhhhhh..', '...hhhhhh...', '..wrrrrrrw..', '.swrrrrrrws.', '.swrrrrrrws.', '..wrrrrrrw..', '..nnnnnnnn..'],
	side: ['...yyyyyy...', '..yyyyyyyy..', '..yyyyyyyy..', '..yyyyooooo.', '..hhhsssss..', '..hhhssks...', '...hsssss...', '..rrwwwww...', '.rrrwswww...', '.rrrwswww...', '..rrwwwww...', '...nnnnnn...']
};
export const COLORS: Record<string, string> = { y: '#ffd23f', o: '#d99a14', h: '#4a2f1f', s: '#f0c39a', k: '#1b1d22', w: '#f4f6f2', r: '#c8503c', n: '#2b4a78' };

/** Other colors for some letters. */
export type Look = Record<string, string>;
const HATS: Look[] = [{ y: '#4f8fb8', o: '#2f6688' }, { y: '#7cb85a', o: '#4f8a3a' }, { y: '#d2705c', o: '#9e4636' }, { y: '#d98fb0', o: '#a65c80' }, { y: '#a9b0bd', o: '#6d7280' }];
/** The hat of another trainer, always the same one for the same number. */
export const lookOf = (trainerId: number) => HATS[trainerId % HATS.length];

/** A whole trainer from the side, with the feet at y. */
export function drawTrainer(c: Ink, x: number, y: number, left: boolean, look: Look) {
	const inks = { ...COLORS, ...look };
	TRAINER.side.forEach((row, j) => [...row].forEach((letter, i) => inks[letter] && dot(c, inks[letter], x - 6 + (left ? 11 - i : i), y - 15 + j)));
	for (const leg of [3, 7]) dot(c, '#23262e', x - 6 + leg, y - 3, 2, 3);
}

/** The head and the shoulders, at the bottom of a small canvas. */
export function drawFace(c: Ink, look: Look = {}) {
	const inks = { ...COLORS, ...look };
	const left = (c.canvas.width - 12) >> 1;
	TRAINER.down.slice(0, 11).forEach((row, y) => [...row].forEach((letter, x) => inks[letter] && dot(c, inks[letter], x + left, y + c.canvas.height - 11)));
}

/** A small pixel star, the mark of a shiny one. */
export function drawStar(c: Ink, x: number, y: number, k: number, ink = '#ffd23f') {
	for (const [a, b, w, h] of [[-1, -5, 2, 10], [-5, -1, 10, 2], [-2, -2, 4, 4]]) dot(c, ink, x + a * k, y + b * k, w * k, h * k);
}

export const BALL = 14;
export function drawBall(c: Ink) {
	for (let y = 0; y < BALL; y++)
		for (let x = 0; x < BALL; x++) {
			const far = Math.hypot(x - 6.5, y - 6.5);
			if (far > 7) continue;
			let ink = y < 7 ? (x < 5 && y < 5 ? '#ff7b6b' : '#e2372f') : x > 8 && y > 9 ? '#c3cdd1' : '#f7fafa';
			if (far < 2.6 || y === 6 || y === 7) ink = '#1b1d22';
			if (far < 1.3) ink = '#ffffff';
			if (far > 5.9) ink = '#1b1d22';
			dot(c, ink, x, y);
		}
}

const ICONS = {
	friends: TRAINER.down.map((row) => row.replaceAll('y', 'b').replaceAll('o', 'n')),
	passport: ['.mmmmmmmmmm.', 'dmmmmmmmmmmm', 'dmmmmmmmmmmm', 'dmmmmyymmmmm', 'dmmmymmymmmm', 'dmmymyymymmm', 'dmmymyymymmm', 'dmmmymmymmmm', 'dmmmmyymmmmm', 'dmmmmmmmmmmm', 'dmmyyyyyymmm', 'dmmmmmmmmmmm', 'dmmmmmmmmmmm', '.wwwwwwwwww.'],
	pokedex: ['.eeeeeeeeee.', 'ewbbwemeyefe', 'ebbbbeeeeeee', 'ewbbweeeeeee', 'eeeeeeeeeeee', 'dddddddddddd', 'eeeeeeeeeeee', 'ewwwwwwwwwwe', 'ewllllllllwe', 'ewllllllllwe', 'ewllllllllwe', 'ewwwwwwwwwwe', 'ekkeeeeeyyee', '.eeeeeeeeee.'],
	door: ['....aaaa....', '..aaaaaaaa..', '.aaaccccaaa.', '.aaccccccaa.', 'aacccnncccaa', 'aaccnnnnccaa', 'aacnnnnnncaa', 'aacccnncccaa', 'aacccnncccaa', 'aacccnncccaa', 'aaccccccccaa', 'aaccccccccaa']
};
const ICON_COLORS: Record<string, string> = { ...COLORS, m: '#b8452f', d: '#7c2a20', e: '#e2372f', b: '#58b7e8', f: '#7cbf5a', l: '#a9e28f', a: '#7a7389', c: '#cfeefa' };
export type IconName = keyof typeof ICONS | 'box';

/** A picture of 14 x 14 for the menu. */
export function drawIcon(c: Ink, name: IconName) {
	if (name === 'box') return drawBall(c);
	ICONS[name].forEach((row, y) => [...row].forEach((letter, x) => ICON_COLORS[letter] && dot(c, ICON_COLORS[letter], x + 1, y)));
}

export const COMPASS = 28;
/** The needle points to the nearest sound. The ring is yellow when it is close. */
export function drawCompass(c: Ink, angle: number | undefined, near: boolean) {
	c.clearRect(0, 0, COMPASS, COMPASS);
	const middle = COMPASS / 2 - 0.5;
	for (let y = 0; y < COMPASS; y++)
		for (let x = 0; x < COMPASS; x++) {
			const far = Math.hypot(x - middle, y - middle);
			if (far > 14) continue;
			dot(c, far > 12.8 ? '#10261f' : far > 10.6 ? (near ? '#ffd23f' : '#a9c4b2') : '#1a382d', x, y);
		}
	for (const [x, y] of [[13, 4], [13, 22], [4, 13], [22, 13]]) dot(c, '#a9c4b2', x, y, 2, 2);
	if (angle === undefined) return;
	for (let r = -7; r <= 8; r += 0.5) {
		const wide = r < 0 ? 1 : 1.6 * (1 - r / 10);
		for (let a = -wide; a <= wide; a += 0.5)
			dot(c, r < 0 ? '#eaf4e6' : '#f2604d', Math.round(middle + Math.cos(angle) * r - Math.sin(angle) * a), Math.round(middle + Math.sin(angle) * r + Math.cos(angle) * a));
	}
}
