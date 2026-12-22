import { dot, type Ink } from './pixels.ts';

/** Small things that fly for a moment: seeds, drops, sparks. */
export type Bit = { x: number; y: number; vx: number; vy: number; life: number; size: number; color: string };

export function stepBits(bits: Bit[], dt: number, weight: number, drag = 0) {
	for (let i = bits.length; i--; ) {
		const bit = bits[i];
		bit.life -= dt;
		bit.vy += weight * dt;
		bit.vx *= 1 - drag * dt;
		bit.x += bit.vx * dt;
		bit.y += bit.vy * dt;
		if (bit.life < 0) bits.splice(i, 1);
	}
}

export const drawBits = (c: Ink, bits: Bit[]) => {
	for (const bit of bits) dot(c, bit.color, Math.round(bit.x), Math.round(bit.y), bit.size, bit.size);
};

/** Slow bands of light in the sky, only when a legend is near. */
export function curtains(c: Ink, w: number, h: number, clock: number) {
	c.globalAlpha = 0.11;
	['#9ff0dc', '#ffe39a', '#f4fff2'].forEach((color, band) => {
		for (let x = 0; x < w; x += 2) {
			const y = h * (0.22 + band * 0.2) + Math.sin(x * 0.03 + clock * 0.5 + band * 2) * h * 0.12 + Math.sin(x * 0.011 - clock * 0.3) * h * 0.1;
			dot(c, color, x, Math.round(y), 2, Math.round(h * (0.2 + 0.1 * Math.sin(x * 0.05 + clock + band))));
		}
	});
	c.globalAlpha = 1;
}
