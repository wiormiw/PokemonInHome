import { type Ink, dot } from './pixels.ts';

/** The trainer, one letter for each pixel. */
export const TRAINER = {
	down: ['...yyyyyy...', '..yyyyyyyy..', '..yyyyyyyy..', '.oooooooooo.', '..hssssssh..', '..hskssksh..', '...ssssss...', '..wwwwwwww..', '.swwrwwrwws.', '.swwrwwrwws.', '..wwwwwwww..', '..nnnnnnnn..'],
	up: ['...yyyyyy...', '..yyyyyyyy..', '..yyyyyyyy..', '..yyyyyyyy..', '..hhhhhhhh..', '..hhhhhhhh..', '...hhhhhh...', '..wrrrrrrw..', '.swrrrrrrws.', '.swrrrrrrws.', '..wrrrrrrw..', '..nnnnnnnn..'],
	side: ['...yyyyyy...', '..yyyyyyyy..', '..yyyyyyyy..', '..yyyyooooo.', '..hhhsssss..', '..hhhssks...', '...hsssss...', '..rrwwwww...', '.rrrwswww...', '.rrrwswww...', '..rrwwwww...', '...nnnnnn...']
};
export const COLORS: Record<string, string> = { y: '#ffd23f', o: '#d99a14', h: '#4a2f1f', s: '#f0c39a', k: '#1b1d22', w: '#f4f6f2', r: '#c8503c', n: '#2b4a78' };

/** The head and the shoulders, at the bottom of a small canvas. */
export function drawFace(c: Ink) {
	const left = (c.canvas.width - 12) >> 1;
	TRAINER.down.slice(0, 11).forEach((row, y) => [...row].forEach((letter, x) => COLORS[letter] && dot(c, COLORS[letter], x + left, y + c.canvas.height - 11)));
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
