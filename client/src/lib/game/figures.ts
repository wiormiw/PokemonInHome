import { type Ink, dot } from './pixels.ts';

const COLORS: Record<string, string> = { y: '#ffd23f', o: '#d99a14', h: '#4a2f1f', s: '#f0c39a', k: '#1b1d22', w: '#f4f6f2', r: '#c8503c', n: '#2b4a78' };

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

export const GIFT = 26;
/** A red box with a yellow ribbon. */
export function drawGift(c: Ink) {
	const [edge, red, dark, light, sun, gold] = ['#4a1512', '#e2372f', '#b0261f', '#ff7b6b', '#ffd23f', '#d99a14'];
	for (const [ink, x, y, w, h] of [
		[edge, 3, 13, 20, 12], [red, 4, 14, 18, 10], [dark, 17, 14, 5, 10], [dark, 4, 14, 18, 1], [light, 4, 15, 1, 8],
		[edge, 1, 8, 24, 6], [red, 2, 9, 22, 4], [light, 2, 9, 22, 1], [dark, 19, 10, 5, 3],
		[sun, 11, 9, 4, 15], [gold, 14, 9, 1, 15], [gold, 11, 13, 4, 1],
		[edge, 5, 2, 7, 6], [edge, 14, 2, 7, 6], [sun, 6, 3, 5, 4], [sun, 15, 3, 5, 4], [gold, 7, 4, 3, 2], [gold, 16, 4, 3, 2], [edge, 10, 4, 6, 5], [sun, 11, 5, 4, 3]
	] as const) dot(c, ink, x, y, w, h);
}

const ICONS = {
	run: ['............', '....rrr.....', '....rrrr....', 'ww..rrrrr...', '....rrwrrr..', '.www.rrwrrr.', '....rrrrrrrr', 'ww.rrrrrrrrr', '...rrrrrrrrr', '...wwwwwwwww', '....wwwwwwww', '............'],
	friends: ['...bbbbbb...', '..bbbbbbbb..', '..bbbbbbbb..', '.nnnnnnnnnn.', '..hssssssh..', '..hskssksh..', '...ssssss...', '..wwwwwwww..', '.swwrwwrwws.', '.swwrwwrwws.', '..wwwwwwww..', '..nnnnnnnn..'],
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
